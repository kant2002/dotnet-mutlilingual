// Generates a translated wrapper for a public static or public non-sealed .NET class, or a translated public enum.
// Usage: dotnet run --project tools/translate -- <assemblyName> <fullTypeName> <language>
// Example: dotnet run --project tools/translate -- System.Console System.Console uk
// The glossary is read from tools/glossary/<language>.xml. Its `folder` attribute names
// the output folder under the repository root.
// A top-level enum is written to its own file. Public enums nested in a class are written
// inside its wrapper, and a request for a nested enum generates its declaring class.
// A non-sealed class is wrapped by a derived class, so its instance members call through `base`.
// Members inherited from parent classes (up to, but not including, System.Object) are translated too.

open System
open System.Collections.Generic
open System.Globalization
open System.IO
open System.Reflection
open System.Text
open System.Text.RegularExpressions
open System.Xml.Linq

type Glossary = { Folder: string; Entries: Map<string, string> }

// The tool sits in tools/translate, so the repository root is the nearest ancestor of the
// build output that contains tools/glossary.
let repoRoot =
    let rec up (dir: DirectoryInfo) =
        if isNull dir then failwith "Repository root containing tools/glossary was not found above the tool output"
        elif Directory.Exists(Path.Combine(dir.FullName, "tools", "glossary")) then dir.FullName
        else up dir.Parent
    up (DirectoryInfo(AppContext.BaseDirectory))

// Keys are lowercase words or space-separated phrases (longest match wins).
// An empty translation drops the word (like "is" in IsInputRedirected).
let loadGlossary (language: string) : Glossary =
    let path = Path.Combine(repoRoot, "tools", "glossary", language + ".xml")
    if not (File.Exists path) then failwithf "Language %s is not supported for translation" language
    let root = XDocument.Load(path).Root
    { Folder = root.Attribute("folder").Value
      Entries =
        root.Elements("entry")
        |> Seq.map (fun e -> e.Attribute("src").Value.ToLowerInvariant(), e.Attribute("translation").Value)
        |> Map.ofSeq }

// C# keyword names for the primitive types the generator may meet in signatures.
let primitives =
    dict [
        "System.Void", "void"
        "System.Boolean", "bool"
        "System.Byte", "byte"
        "System.SByte", "sbyte"
        "System.Char", "char"
        "System.Decimal", "decimal"
        "System.Double", "double"
        "System.Single", "float"
        "System.Int16", "short"
        "System.Int32", "int"
        "System.Int64", "long"
        "System.UInt16", "ushort"
        "System.UInt32", "uint"
        "System.UInt64", "ulong"
        "System.Object", "object"
        "System.String", "string"
    ]

// "OpenStandardError" -> [ "Open"; "Standard"; "Error" ]
// Handles acronyms too: "TreatControlCAsInput" -> [ "Treat"; "Control"; "C"; "As"; "Input" ]
// Digit runs are separate words: "Arg0" -> [ "Arg"; "0" ], "Is64BitProcess" -> [ "Is"; "64"; "Bit"; "Process" ].
let splitWords (name: string) =
    [| for m in Regex.Matches(name, @"[A-Z]+(?![a-z])|[A-Z]?[a-z]+|[0-9]+") -> m.Value |]

let isNumber (word: string) = Regex.IsMatch(word, "^[0-9]+$")

// Words and phrases kept in their source form on purpose (technical terms). They are copied without a
// glossary entry and without a warning. Phrases use the same lowercase space-separated form as glossary keys.
let untranslatedWords = set [ "windows"; "utc"; "h result" ]

// Numbers are never translated: a number is copied as-is, but may be part of a multi-word glossary key.
let translateWords (glossary: Map<string, string>) (name: string) =
    let words = splitWords name
    let rec go i acc =
        if i >= words.Length then List.rev acc
        else
            let phrase n = String.Join(" ", words.[i .. i + n - 1]).ToLowerInvariant()
            let found =
                [ words.Length - i .. -1 .. 1 ]
                |> List.tryPick (fun n ->
                    match Map.tryFind (phrase n) glossary with
                    | Some t -> Some (n, t)
                    | None when untranslatedWords.Contains(phrase n) -> Some (n, String.concat "" words.[i .. i + n - 1])
                    | None -> None)
            match found with
            | Some (n, t) when n > 1 || not (isNumber words.[i]) -> go (i + n) (t :: acc)
            | _ when isNumber words.[i] || untranslatedWords.Contains(words.[i].ToLowerInvariant()) -> go (i + 1) (words.[i] :: acc)
            | _ ->
                eprintfn "warning: no glossary entry for '%s' (in '%s')" words.[i] name
                go (i + 1) (words.[i] :: acc)
    go 0 [] |> String.concat ""

let capitalize (s: string) = if s = "" then s else string (Char.ToUpperInvariant s.[0]) + s.Substring 1
let decapitalize (s: string) = if s = "" then s else string (Char.ToLowerInvariant s.[0]) + s.Substring 1
let translateName (glossary: Map<string, string>) (name: string) = capitalize (translateWords glossary name)
let translateAssembly (glossary: Map<string, string>) (name: string) =
    name.Split('.') |> Array.map (translateName glossary) |> String.concat "."

let usings = HashSet<string>()

let addUsing (t: Type) =
    if not (isNull t.Namespace) then usings.Add t.Namespace |> ignore

// Public enums used under their translated names, keyed by BCL full name, with their translated names.
let translatedEnums = Dictionary<string, string>()

// Translated enum names are used only in by-value positions. Arrays, generics and ref
// parameters keep BCL types because no conversion is generated for them.
let rec csTypeAs (wrapper: bool) (t: Type) : string =
    if wrapper && translatedEnums.ContainsKey t.FullName then translatedEnums.[t.FullName]
    elif t.IsByRef then csTypeAs false (t.GetElementType())
    elif t.IsArray then csTypeAs false (t.GetElementType()) + "[]"
    elif primitives.ContainsKey t.FullName then primitives.[t.FullName]
    elif t.IsNested then csTypeAs false t.DeclaringType + "." + t.Name
    elif t.IsGenericType then
        addUsing t
        let baseName = t.Name.Substring(0, t.Name.IndexOf('`'))
        let args = t.GetGenericArguments() |> Array.map (csTypeAs false) |> String.concat ", "
        sprintf "%s<%s>" baseName args
    else
        addUsing t
        t.Name

let csType = csTypeAs true
let bclType = csTypeAs false

// Converts between a BCL enum value and its translated enum through the underlying integer type.
let toWrapper (t: Type) (expr: string) =
    if translatedEnums.ContainsKey t.FullName then
        sprintf "(%s)(%s)(%s)" translatedEnums.[t.FullName] (bclType (t.GetEnumUnderlyingType())) expr
    else expr

let toBcl (t: Type) (expr: string) =
    if translatedEnums.ContainsKey t.FullName then
        sprintf "(%s)(%s)(%s)" (bclType t) (bclType (t.GetEnumUnderlyingType())) expr
    else expr

let modifier (p: ParameterInfo) =
    if p.ParameterType.IsByRef then (if p.IsOut then "out " else "ref ") else ""

let isParams (p: ParameterInfo) =
    p.GetCustomAttributesData() |> Seq.exists (fun a -> a.AttributeType.FullName = "System.ParamArrayAttribute")

let paramDecl (glossary: Map<string, string>) (p: ParameterInfo) =
    let pars = if isParams p then "params " else ""
    sprintf "%s%s%s %s" pars (modifier p) (csType p.ParameterType) (decapitalize (translateWords glossary p.Name))

let paramCall (glossary: Map<string, string>) (p: ParameterInfo) =
    sprintf "%s%s" (modifier p) (toBcl p.ParameterType (decapitalize (translateWords glossary p.Name)))

let indent (text: string) =
    text.Split('\n') |> Array.map (fun l -> if l = "" then l else "    " + l) |> String.concat "\n"

let enumDecl (glossary: Map<string, string>) (e: Type) =
    let underlying = e.GetEnumUnderlyingType()
    let baseClause = if underlying.FullName = "System.Int32" then "" else sprintf " : %s" (bclType underlying)
    let values =
        e.GetFields(BindingFlags.Public ||| BindingFlags.Static)
        |> Array.filter (fun f -> f.IsLiteral)
        |> Seq.map (fun f -> f.Name, f.GetRawConstantValue())
        |> Seq.sortBy (fun (_, value) -> Convert.ToDecimal(value, CultureInfo.InvariantCulture))
        |> Seq.map (fun (name, value) ->
            sprintf "%s = %s" (translateName glossary name) (Convert.ToString(value, CultureInfo.InvariantCulture)))
        |> Seq.toArray
    sprintf "public enum %s%s\n{\n%s\n}" (translateName glossary e.Name) baseClause (indent (String.concat ",\n" values))

// netstandard2.0 reference assemblies from the NETStandard.Library package. Types are read
// from these instead of the running runtime, so only APIs that exist on netstandard2.0 are emitted.
// Assemblies that are not part of the BCL (e.g. System.ComponentModel.Annotations) are read from
// the netstandard2.0 reference folder of their own package, using the highest cached version.
let referenceFolders (asmName: string) : string list =
    let packages =
        match Environment.GetEnvironmentVariable "NUGET_PACKAGES" with
        | null | "" -> Path.Combine(Environment.GetFolderPath Environment.SpecialFolder.UserProfile, ".nuget", "packages")
        | p -> p
    let dir = Path.Combine(packages, "netstandard.library", "2.0.3", "build", "netstandard2.0", "ref")
    if not (Directory.Exists dir) then
        failwithf "netstandard2.0 reference assemblies not found at '%s'. Run 'dotnet restore' on the netstandard2.0 project first." dir
    let packageDir = Path.Combine(packages, asmName.ToLowerInvariant())
    let packageRef =
        if asmName = "netstandard" || not (Directory.Exists packageDir) then []
        else
            let version (d: string) =
                match Version.TryParse(Path.GetFileName d) with
                | true, v -> v
                | _ -> Version()
            Directory.GetDirectories packageDir
            |> Array.sortByDescending version
            |> Array.map (fun v -> Path.Combine(v, "ref", "netstandard2.0"))
            |> Array.filter Directory.Exists
            |> Array.truncate 1
            |> List.ofArray
    dir :: packageRef

// Folder and namespace follow the .NET project convention: the first segment of the
// assembly name is the root namespace, further namespace segments become folders.
// netstandard is only a facade, so output is named after the assembly that declares the types.
let targetOf (glossary: Glossary) (asmName: string) (t: Type) =
    let outAsm = if asmName = "netstandard" then "System.Runtime" else asmName
    let rootNs = outAsm.Split('.').[0]
    let nsParts = (if isNull t.Namespace then "" else t.Namespace).Split('.', StringSplitOptions.RemoveEmptyEntries)
    let nested = if nsParts.Length > 0 && nsParts.[0] = rootNs then nsParts.[1..] else nsParts
    let translatedNested = nested |> Array.map (translateName glossary.Entries)
    let ns = String.Join(".", Array.append [| translateName glossary.Entries rootNs |] translatedNested)
    let folder = Path.Combine(Array.append [| repoRoot; glossary.Folder; translateAssembly glossary.Entries outAsm |] translatedNested)
    folder, ns

// A public enum referenced by a by-value signature is used under its translated name only when
// its translated file already exists. Enums without a translation keep their BCL names.
let registerGeneratedEnums (glossary: Glossary) (asmName: string) (wrapperNs: string) (types: Type seq) =
    for e in types |> Seq.filter (fun e -> e.IsEnum && e.IsPublic && not e.IsNested) do
        let folder, ns = targetOf glossary asmName e
        let translated = translateName glossary.Entries e.Name
        if File.Exists(Path.Combine(folder, translated + ".cs")) then
            translatedEnums.[e.FullName] <- translated
            if ns <> wrapperNs then usings.Add ns |> ignore

let generate (glossary: Glossary) (asmName: string) (typeName: string) =
    let entries = glossary.Entries
    let translate =
        let cache = Dictionary<string, string>()
        fun (name: string) ->
            match cache.TryGetValue name with
            | true, v -> v
            | _ ->
                let v = translateName entries name
                cache.[name] <- v
                v
    let resolver = PathAssemblyResolver(referenceFolders asmName |> Seq.collect (fun d -> Directory.GetFiles(d, "*.dll")))
    use ctx = new MetadataLoadContext(resolver, "netstandard")
    let requested = ctx.LoadFromAssemblyName(AssemblyName(asmName)).GetType(typeName, true)
    let t =
        if requested.IsEnum && requested.IsNested then
            eprintfn "note: nested enum '%s' is generated inside its declaring class" typeName
            requested.DeclaringType
        else requested
    let isStatic = t.IsAbstract && t.IsSealed
    if t.IsEnum && not t.IsPublic then failwithf "'%s' is not a public enum" typeName
    if not t.IsEnum && not (t.IsPublic && (isStatic || (t.IsClass && not t.IsSealed))) then
        failwithf "'%s' is not a public static class, public enum or public non-sealed class" typeName
    if t.IsGenericTypeDefinition then failwithf "'%s' is a generic type, which is not supported" typeName

    let src = t.FullName.Replace('+', '.')
    let folder, ns = targetOf glossary asmName t
    // C# and F# let an attribute be applied without its "Attribute" suffix, which only works
    // when the suffix stays in Latin, so only the part before it is translated.
    let rec isAttribute (b: Type) = not (isNull b) && (b.FullName = "System.Attribute" || isAttribute b.BaseType)
    let className =
        if isAttribute t.BaseType && t.Name.EndsWith "Attribute" && t.Name <> "Attribute" then
            translate (t.Name.Substring(0, t.Name.Length - "Attribute".Length)) + "Attribute"
        else translate t.Name
    let ctors = if isStatic then [||] else t.GetConstructors(BindingFlags.Public ||| BindingFlags.Instance)
    let members = ResizeArray<string>()
    let nestedEnums = t.GetNestedTypes(BindingFlags.Public) |> Array.filter (fun n -> n.IsEnum)
    for e in nestedEnums do translatedEnums.[e.FullName] <- translate e.Name

    // Members come from the class and its parent classes up to System.Object. A parent member is
    // skipped when a more derived class declares one with the same signature (an override or `new`).
    // Static members are taken only from the class itself.
    let hierarchy =
        let rec up (x: Type) = if isNull x || x.FullName = "System.Object" then [] else x :: up x.BaseType
        if t.IsEnum then [] elif isStatic then [ t ] else up t
    let declared (x: Type) =
        BindingFlags.Public ||| BindingFlags.Instance ||| BindingFlags.DeclaredOnly
        ||| (if obj.ReferenceEquals(x, t) then BindingFlags.Static else BindingFlags.Default)
    let signatureKey (name: string) (ps: ParameterInfo[]) =
        name + "(" + (ps |> Array.map (fun p -> p.ParameterType.FullName) |> String.concat ",") + ")"
    let collect (get: Type -> 'M[]) (key: 'M -> string) =
        let seen = HashSet<string>()
        [| for x in hierarchy do
               for m in get x do
                   if seen.Add(key m) then yield m |]
    let properties =
        collect (fun x -> x.GetProperties(declared x)) (fun p -> signatureKey p.Name (p.GetIndexParameters()))
        |> Array.filter (fun p ->
            if p.GetIndexParameters().Length > 0 then
                eprintfn "warning: skipped indexer '%s'" p.Name
                false
            else true)
    let events = collect (fun x -> x.GetEvents(declared x)) (fun e -> e.Name)
    let methods =
        collect (fun x -> x.GetMethods(declared x)) (fun m -> signatureKey m.Name (m.GetParameters()))
        // Formatter-based serialization (Exception.GetObjectData) is obsolete since .NET 8 (SYSLIB0051).
        |> Array.filter (fun m ->
            m.GetParameters() |> Array.forall (fun p -> p.ParameterType.FullName <> "System.Runtime.Serialization.SerializationInfo"))

    if not t.IsEnum then
        let signature =
            Seq.concat [
                properties |> Seq.map (fun p -> p.PropertyType)
                methods |> Seq.collect (fun m -> Seq.append [ m.ReturnType ] (m.GetParameters() |> Seq.map (fun p -> p.ParameterType)))
                ctors |> Seq.collect (fun c -> c.GetParameters() |> Seq.map (fun p -> p.ParameterType))
            ]
        registerGeneratedEnums glossary asmName ns signature

    let memberPrefix (isStaticMember: bool) = if isStaticMember then "public static" else "public"
    let receiver (isStaticMember: bool) = if isStaticMember then src else "base"
    let checkConcrete (m: MethodInfo) =
        if not (isNull m) && m.IsAbstract then
            failwithf "'%s' has abstract member '%s', which is not supported" typeName m.Name
    // A derived wrapper already inherits members whose name stays the same after translation
    // (e.g. HResult); redeclaring them would only hide the inherited member.
    let inheritsUnchanged (isStaticMember: bool) (name: string) = not isStatic && not isStaticMember && translate name = name

    for c in ctors do
        let ps = c.GetParameters()
        let decl = ps |> Array.map (paramDecl entries) |> String.concat ", "
        let call = ps |> Array.map (paramCall entries) |> String.concat ", "
        members.Add(sprintf "public %s(%s) : base(%s) { }" className decl call)

    for p in properties |> Array.filter (fun p -> not (inheritsUnchanged ((if isNull (p.GetGetMethod()) then p.GetSetMethod() else p.GetGetMethod()).IsStatic) p.Name)) do
        let getMethod = p.GetGetMethod()
        let setMethod = p.GetSetMethod()
        checkConcrete getMethod
        checkConcrete setMethod
        let accessor = if isNull getMethod then setMethod else getMethod
        let decl = sprintf "%s %s %s" (memberPrefix accessor.IsStatic) (csType p.PropertyType) (translate p.Name)
        let target = sprintf "%s.%s" (receiver accessor.IsStatic) p.Name
        let hasGet = not (isNull getMethod)
        let hasSet = not (isNull setMethod)
        let getter = toWrapper p.PropertyType target
        let setter = sprintf "%s = %s;" target (toBcl p.PropertyType "value")
        if hasGet && hasSet then members.Add(sprintf "%s { get => %s; set => %s }" decl getter setter)
        elif hasGet then members.Add(sprintf "%s => %s;" decl getter)
        elif hasSet then members.Add(sprintf "%s { set => %s }" decl setter)

    for e in events |> Array.filter (fun e -> not (inheritsUnchanged ((if isNull e.AddMethod then e.RemoveMethod else e.AddMethod).IsStatic) e.Name)) do
        checkConcrete e.AddMethod
        checkConcrete e.RemoveMethod
        let adder = if isNull e.AddMethod then e.RemoveMethod else e.AddMethod
        members.Add(
            sprintf "%s event %s %s\n{\n    add { %s.%s += value; }\n    remove { %s.%s -= value; }\n}"
                (memberPrefix adder.IsStatic) (csType e.EventHandlerType) (translate e.Name)
                (receiver adder.IsStatic) e.Name (receiver adder.IsStatic) e.Name)

    for m in methods |> Array.filter (fun m -> m.IsSpecialName || not (inheritsUnchanged m.IsStatic m.Name)) do
        if not m.IsSpecialName then
            if m.IsGenericMethodDefinition then
                eprintfn "warning: skipped generic method '%s'" m.Name
            else
                checkConcrete m
                let ps = m.GetParameters()
                let decl = ps |> Array.map (paramDecl entries) |> String.concat ", "
                let call = ps |> Array.map (paramCall entries) |> String.concat ", "
                let ret = csType m.ReturnType
                let invoke = sprintf "%s.%s(%s)" (receiver m.IsStatic) m.Name call
                let translated = translate m.Name
                // A virtual method becomes virtual under its translated name, and the original is overridden
                // to call it, so overriding either name in a derived class changes the behavior seen through both.
                let overridable = m.IsVirtual && not m.IsFinal && translated <> m.Name
                let prefix = if overridable then "public virtual" else memberPrefix m.IsStatic
                members.Add(sprintf "%s %s %s(%s) => %s;" prefix ret translated decl (toWrapper m.ReturnType invoke))
                if overridable then
                    let origDecl =
                        ps
                        |> Array.map (fun p -> sprintf "%s%s%s %s" (if isParams p then "params " else "") (modifier p) (bclType p.ParameterType) p.Name)
                        |> String.concat ", "
                    let origCall = ps |> Array.map (fun p -> modifier p + toWrapper p.ParameterType p.Name) |> String.concat ", "
                    let forward = sprintf "this.%s(%s)" translated origCall
                    members.Add(sprintf "public override %s %s(%s) => %s;" (bclType m.ReturnType) m.Name origDecl (toBcl m.ReturnType forward))

    for e in nestedEnums do members.Add(enumDecl entries e)

    let baseClause = if t.IsEnum || isStatic then "" else sprintf " : %s" (bclType t)

    let usingBlock = usings |> Seq.sort |> Seq.map (sprintf "using %s;") |> String.concat "\n"
    let text =
        if t.IsEnum then
            let header = if usingBlock = "" then "" else usingBlock + "\n\n"
            sprintf "%snamespace %s;\n\n%s\n" header ns (enumDecl entries t)
        else
            let body = members |> Seq.map indent |> String.concat "\n"
            let kind = if isStatic then "public static class" elif t.IsAbstract then "public abstract class" else "public class"
            sprintf "%s\n\nnamespace %s;\n\n%s %s%s\n{\n%s\n}\n" usingBlock ns kind className baseClause body

    Directory.CreateDirectory folder |> ignore
    let path = Path.Combine(folder, className + ".cs")
    File.WriteAllText(path, text, UTF8Encoding(false))
    printfn "Generated %s" path

[<EntryPoint>]
let main argv =
    match argv with
    | [| asmName; typeName; language |] ->
        generate (loadGlossary language) asmName typeName
        0
    | _ ->
        eprintfn "Usage: dotnet run --project tools/translate -- <assemblyName> <fullTypeName> <language>"
        1
