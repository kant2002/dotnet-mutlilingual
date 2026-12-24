// Generates a translated wrapper for a public static or public non-sealed .NET class or a public interface,
// or a translated public enum.
// Usage: dotnet run --project tools/translate -- <assemblyName> <fullTypeName> <language>
// Example: dotnet run --project tools/translate -- System.Console System.Console uk
// The glossary is read from tools/glossary/<language>.xml. Its `folder` attribute names
// the output folder under the repository root.
// A top-level enum is written to its own file. Public enums nested in a class are written
// inside its wrapper, and a request for a nested enum generates its declaring class.
// A non-sealed class is wrapped by a derived class, so its instance members call through `base`.
// Members inherited from parent classes (up to, but not including, System.Object) are translated too.
// An interface is wrapped by a derived interface, which implements the original members with the translated ones.
// A sealed class is wrapped by a class which holds the original instance and converts implicitly to and from it.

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
let untranslatedWords = set [ "windows"; "utc"; "h result"; "utf 8"; "base 64" ]

// Off while only checking whether a type has a translation.
let mutable reportMissingWords = true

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
                if reportMissingWords then eprintfn "warning: no glossary entry for '%s' (in '%s')" words.[i] name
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

// Sealed classes used under the names of their wrappers, keyed by BCL full name.
let translatedWrappers = Dictionary<string, string>()

// Translated enum and wrapper names are used only in by-value positions. Arrays, generics and ref
// parameters keep BCL types because no conversion is generated for them.
// FullName is null for generic parameters and types built from them (e.g. JsonTypeInfo<TValue>).
let fullName (t: Type) = if isNull t.FullName then "" else t.FullName

let rec csTypeAs (wrapper: bool) (t: Type) : string =
    if wrapper && translatedEnums.ContainsKey(fullName t) then translatedEnums.[t.FullName]
    elif wrapper && translatedWrappers.ContainsKey(fullName t) then translatedWrappers.[t.FullName]
    elif t.IsGenericParameter then t.Name
    elif t.IsByRef then csTypeAs false (t.GetElementType())
    elif t.IsArray then csTypeAs false (t.GetElementType()) + "[]"
    elif primitives.ContainsKey(fullName t) then primitives.[t.FullName]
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

// Converts between a BCL enum value and its translated enum through the underlying integer type,
// and between a sealed instance and its wrapper through the conversion operators of the wrapper.
let toWrapper (t: Type) (expr: string) =
    if translatedEnums.ContainsKey(fullName t) then
        sprintf "(%s)(%s)(%s)" translatedEnums.[t.FullName] (bclType (t.GetEnumUnderlyingType())) expr
    elif translatedWrappers.ContainsKey(fullName t) then sprintf "(%s)(%s)" translatedWrappers.[t.FullName] expr
    else expr

let toBcl (t: Type) (expr: string) =
    if translatedEnums.ContainsKey(fullName t) then
        sprintf "(%s)(%s)(%s)" (bclType t) (bclType (t.GetEnumUnderlyingType())) expr
    elif translatedWrappers.ContainsKey(fullName t) then sprintf "(%s)(%s)" (bclType t) expr
    else expr

let modifier (p: ParameterInfo) =
    if p.ParameterType.IsByRef then (if p.IsOut then "out " elif p.IsIn then "in " else "ref ") else ""

let isParams (p: ParameterInfo) =
    p.GetCustomAttributesData() |> Seq.exists (fun a -> a.AttributeType.FullName = "System.ParamArrayAttribute")

// Obsolete members and members hidden from IntelliSense ([EditorBrowsable(Never)], e.g. source
// generator infrastructure) are not translated.
let isHidden (m: MemberInfo) =
    m.GetCustomAttributesData()
    |> Seq.exists (fun a ->
        a.AttributeType.FullName = "System.ObsoleteAttribute"
        || (a.AttributeType.FullName = "System.ComponentModel.EditorBrowsableAttribute"
            && a.ConstructorArguments.Count = 1
            && Convert.ToInt32(a.ConstructorArguments.[0].Value) = 1))

// The C# default value of an optional parameter, e.g. " = null" or " = default".
let defaultValue (p: ParameterInfo) =
    let t = p.ParameterType
    let isNullable = t.IsGenericType && t.GetGenericTypeDefinition().FullName = "System.Nullable`1"
    let inv (v: obj) = Convert.ToString(v, CultureInfo.InvariantCulture)
    let literal =
        if not p.IsOptional then None
        else
            match p.RawDefaultValue with
            | :? DBNull | :? Missing -> None
            | null when isNullable || not t.IsValueType -> Some "null"
            | null -> Some "default"
            | v when t.IsEnum -> Some (sprintf "(%s)(%s)" (csTypeAs true t) (inv v))
            | :? bool as b -> Some (if b then "true" else "false")
            | :? string as s -> Some (sprintf "%A" s)
            | :? char as c -> Some (sprintf "(char)%d" (int c))
            | :? int64 as v -> Some (inv v + "L")
            | :? uint32 as v -> Some (inv v + "U")
            | :? uint64 as v -> Some (inv v + "UL")
            | :? single as v -> Some (inv v + "F")
            | :? double as v -> Some (inv v + "D")
            | :? decimal as v -> Some (inv v + "M")
            | v -> Some (inv v)
    match literal with
    | Some l -> " = " + l
    | None -> ""

let paramName (glossary: Map<string, string>) (p: ParameterInfo) = decapitalize (translateWords glossary p.Name)

let paramDeclAs (typeName: string) (glossary: Map<string, string>) (p: ParameterInfo) =
    let pars = if isParams p then "params " else ""
    sprintf "%s%s%s %s%s" pars (modifier p) typeName (paramName glossary p) (defaultValue p)

let paramDecl (glossary: Map<string, string>) (p: ParameterInfo) = paramDeclAs (csType p.ParameterType) glossary p

let paramCall (glossary: Map<string, string>) (p: ParameterInfo) =
    sprintf "%s%s" (modifier p) (toBcl p.ParameterType (paramName glossary p))

// The declaration of a parameter with its original name and type.
let originalParamDecl (p: ParameterInfo) =
    sprintf "%s%s%s %s" (if isParams p then "params " else "") (modifier p) (bclType p.ParameterType) p.Name

let indent (text: string) =
    text.Split('\n') |> Array.map (fun l -> if l = "" then l else "    " + l) |> String.concat "\n"

let enumDecl (glossary: Map<string, string>) (e: Type) =
    let underlying = e.GetEnumUnderlyingType()
    let baseClause = if underlying.FullName = "System.Int32" then "" else sprintf " : %s" (bclType underlying)
    let flags =
        if e.GetCustomAttributesData() |> Seq.exists (fun a -> a.AttributeType.FullName = "System.FlagsAttribute") then
            usings.Add "System" |> ignore
            "[Flags]\n"
        else ""
    let values =
        e.GetFields(BindingFlags.Public ||| BindingFlags.Static)
        |> Array.filter (fun f -> f.IsLiteral)
        |> Seq.map (fun f -> f.Name, f.GetRawConstantValue())
        |> Seq.sortBy (fun (_, value) -> Convert.ToDecimal(value, CultureInfo.InvariantCulture))
        |> Seq.map (fun (name, value) ->
            sprintf "%s = %s" (translateName glossary name) (Convert.ToString(value, CultureInfo.InvariantCulture)))
        |> Seq.toArray
    sprintf "%spublic enum %s%s\n{\n%s\n}" flags (translateName glossary e.Name) baseClause (indent (String.concat ",\n" values))

// netstandard2.0 reference assemblies from the NETStandard.Library package. Types are read
// from these instead of the running runtime, so only APIs that exist on netstandard2.0 are emitted.
// Assemblies that are not part of the BCL (e.g. System.ComponentModel.Annotations, System.Text.Json) are
// read from the netstandard2.0 folder of their own package (ref, or lib when the package has no ref),
// using the highest cached version. The package's netstandard2.0 dependencies are added the same way,
// so types from them (e.g. Span<T> from System.Memory) resolve in signatures.
let referenceFolders (asmName: string) : string list =
    let packages =
        match Environment.GetEnvironmentVariable "NUGET_PACKAGES" with
        | null | "" -> Path.Combine(Environment.GetFolderPath Environment.SpecialFolder.UserProfile, ".nuget", "packages")
        | p -> p
    let dir = Path.Combine(packages, "netstandard.library", "2.0.3", "build", "netstandard2.0", "ref")
    if not (Directory.Exists dir) then
        failwithf "netstandard2.0 reference assemblies not found at '%s'. Run 'dotnet restore' on the netstandard2.0 project first." dir
    let version (d: string) =
        match Version.TryParse(Path.GetFileName d) with
        | true, v -> v
        | _ -> Version()
    let visited = HashSet<string>(StringComparer.OrdinalIgnoreCase)
    let rec packageFolders (id: string) : string list =
        let packageDir = Path.Combine(packages, id.ToLowerInvariant())
        if not (visited.Add id) || not (Directory.Exists packageDir) then []
        else
            match Directory.GetDirectories packageDir |> Array.sortByDescending version |> Array.tryHead with
            | None -> []
            | Some versionDir ->
                let assemblies =
                    [ "ref"; "lib" ]
                    |> List.map (fun kind -> Path.Combine(versionDir, kind, "netstandard2.0"))
                    |> List.filter (fun d -> Directory.Exists d && Directory.GetFiles(d, "*.dll").Length > 0)
                    |> List.truncate 1
                let dependencies =
                    Directory.GetFiles(versionDir, "*.nuspec")
                    |> Seq.collect (fun nuspec -> XDocument.Load(nuspec).Descendants())
                    |> Seq.filter (fun g ->
                        g.Name.LocalName = "group"
                        && not (isNull (g.Attribute "targetFramework"))
                        && g.Attribute("targetFramework").Value.Equals(".NETStandard2.0", StringComparison.OrdinalIgnoreCase))
                    |> Seq.collect (fun g -> g.Elements())
                    |> Seq.filter (fun d -> d.Name.LocalName = "dependency")
                    |> Seq.map (fun d -> d.Attribute("id").Value)
                    |> List.ofSeq
                assemblies @ (dependencies |> List.collect packageFolders)
    let packageRef = if asmName = "netstandard" then [] else packageFolders asmName
    dir :: packageRef

// Folder and namespace follow the .NET project convention: the assembly name is the default
// namespace of the project root, further namespace segments become folders. When the namespace
// is not under the assembly name, the first segment of the assembly name is the root namespace.
// netstandard is only a facade, so output is named after the assembly that declares the types.
let targetOf (glossary: Glossary) (asmName: string) (t: Type) =
    let outAsm = if asmName = "netstandard" then "System.Runtime" else asmName
    let asmParts = outAsm.Split('.')
    let rootNs = asmParts.[0]
    let nsParts = (if isNull t.Namespace then "" else t.Namespace).Split('.', StringSplitOptions.RemoveEmptyEntries)
    let prefixLength =
        if nsParts.Length >= asmParts.Length && nsParts.[.. asmParts.Length - 1] = asmParts then asmParts.Length
        elif nsParts.Length > 0 && nsParts.[0] = rootNs then 1
        else 0
    let translate = translateName glossary.Entries
    let folderParts = nsParts.[prefixLength..] |> Array.map translate
    let nsSource = if prefixLength = 0 then Array.append [| rootNs |] nsParts else nsParts
    let ns = String.Join(".", nsSource |> Array.map translate)
    let folder = Path.Combine(Array.append [| repoRoot; glossary.Folder; translateAssembly glossary.Entries outAsm |] folderParts)
    folder, ns

let rec isAttribute (t: Type) = not (isNull t) && (t.FullName = "System.Attribute" || isAttribute t.BaseType)

let classNameOf (translate: string -> string) (t: Type) =
    // C# and F# let an attribute be applied without its "Attribute" suffix, which only works
    // when the suffix stays in Latin, so only the part before it is translated.
    if isAttribute t.BaseType && t.Name.EndsWith "Attribute" && t.Name <> "Attribute" then
        translate (t.Name.Substring(0, t.Name.Length - "Attribute".Length)) + "Attribute"
    // The "I" prefix is a glossary word of its own, whatever letters follow it (e.g. IUIService).
    elif t.IsInterface && Regex.IsMatch(t.Name, "^I[A-Z]") then translate "I" + translate (t.Name.Substring 1)
    else translate t.Name

// Types generated by the current run, by BCL full name.
let requestedTypes = HashSet<string>()

// The translated name and namespace of a type, when it is generated by this run or its file already exists.
let findTranslation (glossary: Glossary) (asmName: string) (t: Type) =
    let reported = reportMissingWords
    reportMissingWords <- false
    try
        let folder, ns = targetOf glossary asmName t
        let translated = classNameOf (translateName glossary.Entries) t
        if requestedTypes.Contains t.FullName || File.Exists(Path.Combine(folder, translated + ".cs")) then Some (translated, ns)
        else None
    finally
        reportMissingWords <- reported

let isSealedClass (t: Type) =
    t.IsClass && t.IsSealed && not t.IsAbstract && not t.HasElementType
    && not (isNull t.BaseType) && t.BaseType.FullName <> "System.MulticastDelegate"

// Sealed classes whose instances are exchanged for wrappers in signatures.
let hasWrapper (asm: Assembly) (t: Type) =
    isSealedClass t && t.IsPublic && not t.IsGenericType && not (isAttribute t)
    && not (primitives.ContainsKey(fullName t)) && t.Assembly = asm

// Public enums and sealed classes referenced by a by-value signature are used under their translated
// names only when they are translated. Other types keep their BCL names.
let registerTranslatedTypes (glossary: Glossary) (asmName: string) (wrapperNs: string) (asm: Assembly) (types: Type seq) =
    for t in types do
        let names =
            if t.IsEnum && t.IsPublic && not t.IsNested then Some translatedEnums
            elif hasWrapper asm t then Some translatedWrappers
            else None
        match names |> Option.bind (fun names -> findTranslation glossary asmName t |> Option.map (fun found -> names, found)) with
        | Some (names, (translated, ns)) ->
            names.[t.FullName] <- translated
            if ns <> wrapperNs then usings.Add ns |> ignore
        | None -> ()

let generate (glossary: Glossary) (asmName: string) (typeName: string) =
    usings.Clear()
    translatedEnums.Clear()
    translatedWrappers.Clear()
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
    let isSealed = isSealedClass t
    // A sealed attribute is wrapped by an attribute with the same base class, so it is still found through that class.
    // Any other sealed class is wrapped by a plain class.
    let isSealedAttribute = isSealed && isAttribute t
    let isComposed = isSealed && not isSealedAttribute
    if t.IsEnum && not t.IsPublic then failwithf "'%s' is not a public enum" typeName
    if not t.IsEnum && not (t.IsPublic && (isStatic || t.IsInterface || isSealed || (t.IsClass && not t.IsSealed))) then
        failwithf "'%s' is not a public class, enum or interface" typeName
    if t.IsGenericTypeDefinition then failwithf "'%s' is a generic type, which is not supported" typeName
    if isHidden t then failwithf "'%s' is obsolete or hidden from IntelliSense, so it is not translated" typeName
    if isSealedAttribute then
        let rec hasVirtualMembers (b: Type) =
            b.FullName <> "System.Attribute"
            && (b.GetMethods(BindingFlags.Public ||| BindingFlags.NonPublic ||| BindingFlags.Instance ||| BindingFlags.DeclaredOnly)
                |> Array.exists (fun m -> m.IsVirtual && not m.IsFinal)
                || hasVirtualMembers b.BaseType)
        if not (hasVirtualMembers t.BaseType) then
            failwithf "'%s' is a sealed attribute which is recognized by its exact type, so a wrapper would have no effect" typeName
    if not t.IsEnum && not isStatic && not t.IsInterface && not isSealed then
        let accessible (c: ConstructorInfo) = c.IsPublic || c.IsFamily || c.IsFamilyOrAssembly
        if not (t.GetConstructors(BindingFlags.Public ||| BindingFlags.NonPublic ||| BindingFlags.Instance) |> Array.exists accessible) then
            failwithf "'%s' has no public or protected constructor, so it cannot be derived from" typeName
        match t.GetMethods(BindingFlags.Public ||| BindingFlags.NonPublic ||| BindingFlags.Instance) |> Array.tryFind (fun m -> m.IsAbstract) with
        | Some m -> failwithf "'%s' has abstract member '%s', which is not supported" typeName m.Name
        | None -> ()

    let src = t.FullName.Replace('+', '.')
    let folder, ns = targetOf glossary asmName t
    let className = classNameOf translate t
    let ctors = if isStatic then [||] else t.GetConstructors(BindingFlags.Public ||| BindingFlags.Instance) |> Array.filter (isHidden >> not)
    let members = ResizeArray<string>()
    let nestedEnums = t.GetNestedTypes(BindingFlags.Public) |> Array.filter (fun n -> n.IsEnum)
    for e in nestedEnums do translatedEnums.[e.FullName] <- translate e.Name

    // Members come from the class and its parent classes up to System.Object. A parent member is
    // skipped when a more derived class declares one with the same signature (an override or `new`).
    // Static members are taken only from the class itself. An interface has its parent interfaces instead.
    let hierarchy =
        let rec up (x: Type) = if isNull x || x.FullName = "System.Object" then [] else x :: up x.BaseType
        if t.IsEnum then [] elif isStatic then [ t ] elif t.IsInterface then t :: List.ofArray (t.GetInterfaces()) else up t
    let declared (x: Type) =
        BindingFlags.Public ||| BindingFlags.Instance ||| BindingFlags.DeclaredOnly
        ||| (if obj.ReferenceEquals(x, t) then BindingFlags.Static else BindingFlags.Default)
    let signatureKey (name: string) (arity: int) (ps: ParameterInfo[]) =
        sprintf "%s`%d(%s)" name arity (ps |> Array.map (fun p -> p.ParameterType.ToString()) |> String.concat ",")
    let collect (get: Type -> 'M[]) (key: 'M -> string) =
        let seen = HashSet<string>()
        [| for x in hierarchy do
               for m in get x do
                   if seen.Add(key m) then yield m |]
    let indexers, properties =
        collect (fun x -> x.GetProperties(declared x)) (fun p -> signatureKey p.Name 0 (p.GetIndexParameters()))
        |> Array.filter (isHidden >> not)
        |> Array.partition (fun p -> p.GetIndexParameters().Length > 0)
    // A derived wrapper inherits the indexers.
    if not isComposed then
        for p in indexers do eprintfn "warning: skipped indexer '%s'" p.Name
    let events = collect (fun x -> x.GetEvents(declared x)) (fun e -> e.Name) |> Array.filter (isHidden >> not)
    let methods =
        collect (fun x -> x.GetMethods(declared x)) (fun m -> signatureKey m.Name (m.GetGenericArguments().Length) (m.GetParameters()))
        |> Array.filter (isHidden >> not)
        // Formatter-based serialization (Exception.GetObjectData) is obsolete since .NET 8 (SYSLIB0051).
        |> Array.filter (fun m ->
            m.GetParameters() |> Array.forall (fun p -> p.ParameterType.FullName <> "System.Runtime.Serialization.SerializationInfo"))

    if not t.IsEnum then
        let signature =
            Seq.concat [
                properties |> Seq.map (fun p -> p.PropertyType)
                indexers |> Seq.collect (fun p -> Seq.append [ p.PropertyType ] (p.GetIndexParameters() |> Seq.map (fun i -> i.ParameterType)))
                methods |> Seq.collect (fun m -> Seq.append [ m.ReturnType ] (m.GetParameters() |> Seq.map (fun p -> p.ParameterType)))
                ctors |> Seq.collect (fun c -> c.GetParameters() |> Seq.map (fun p -> p.ParameterType))
            ]
        registerTranslatedTypes glossary asmName ns t.Assembly signature

    // Every translated sealed class of the assembly, for members which accept values of any type.
    let wrappers =
        lazy
            (t.Assembly.GetExportedTypes()
             |> Array.filter (fun w -> hasWrapper t.Assembly w && (findTranslation glossary asmName w).IsSome)
             |> Array.sortBy (fun w -> w.FullName))
    let useWrapper (w: Type) = registerTranslatedTypes glossary asmName ns t.Assembly [ w ]

    let memberPrefix (isStaticMember: bool) = if isStaticMember then "public static" else "public"
    let overridesObject (m: MethodInfo) =
        match m.Name, m.GetParameters() with
        | "Equals", [| p |] -> p.ParameterType.FullName = "System.Object"
        | ("GetHashCode" | "ToString"), [||] -> true
        | _ -> false
    let isDeclaredHere (m: MethodInfo) = m.DeclaringType.FullName = t.FullName
    let isOverridden (m: MethodInfo) = m.IsVirtual && not m.IsFinal && m.DeclaringType.FullName <> "System.Attribute"
    // The object which implements a member. The wrapper of a sealed attribute keeps the writable state of its
    // base class itself, because the BCL reads it there, and leaves the behavior to the original.
    let receiver (m: MethodInfo) (isReadOnly: bool) =
        if m.IsStatic then src
        elif isComposed then (if overridesObject m then "this" else "this.original")
        elif isSealedAttribute && m.DeclaringType.FullName <> "System.Attribute" && (isReadOnly || isDeclaredHere m || isOverridden m) then "this.Original"
        else "base"
    let checkConcrete (m: MethodInfo) =
        if not (isNull m) && m.IsAbstract && not t.IsInterface then
            failwithf "'%s' has abstract member '%s', which is not supported" typeName m.Name
    // An interface wrapper declares the translated members and implements the original ones with them, so a class
    // implements only the translated names and is still recognized by the BCL.
    let bridges = ResizeArray<string>()
    let original (m: MemberInfo) = sprintf "%s.%s" (bclType m.DeclaringType) m.Name
    // A derived wrapper already inherits members whose name stays the same after translation
    // (e.g. HResult); redeclaring them would only hide the inherited member.
    let inheritsUnchanged (m: MethodInfo) (name: string) =
        not isStatic && not m.IsStatic && not isComposed && translate name = name
        && not (isSealedAttribute && (isDeclaredHere m || isOverridden m))
    // Prefix of a member whose name is not translated, but which the wrapper of a sealed attribute still has to forward.
    let unchangedPrefix (m: MethodInfo) (name: string) =
        if isSealedAttribute && isOverridden m && translate name = name then "public override" else memberPrefix m.IsStatic

    let originalType = if not isSealed then "" elif className = t.Name then "global::" + src else bclType t
    let valueName = if isSealed then decapitalize (translate "value") else ""
    if isSealed then
        members.Add(sprintf "private readonly %s original;" originalType)
        if isComposed then members.Add(sprintf "private %s(%s original) { this.original = original; }" className originalType)
        else
            // The base class gets its constructor arguments from the properties of the original with the same name.
            let argument (p: ParameterInfo) =
                properties
                |> Array.tryFind (fun q ->
                    q.Name.Equals(p.Name, StringComparison.OrdinalIgnoreCase) && q.PropertyType = p.ParameterType && not (isNull (q.GetGetMethod())))
                |> Option.map (fun q -> "original." + q.Name)
            let baseArguments =
                t.BaseType.GetConstructors(BindingFlags.Public ||| BindingFlags.NonPublic ||| BindingFlags.Instance)
                |> Array.filter (fun c -> c.IsPublic || c.IsFamily || c.IsFamilyOrAssembly)
                |> Array.sortBy (fun c -> c.GetParameters().Length)
                |> Array.tryPick (fun c ->
                    let arguments = c.GetParameters() |> Array.map argument
                    if arguments |> Array.forall Option.isSome then Some (arguments |> Array.map Option.get) else None)
            match baseArguments with
            | None -> failwithf "'%s' has no base class constructor which can be called with the properties of the original" typeName
            | Some arguments ->
                members.Add(sprintf "private %s(%s original) : base(%s) { this.original = original; }" className originalType (String.concat ", " arguments))
            let state =
                properties
                |> Array.filter (fun p ->
                    let setter = p.GetSetMethod()
                    not (isNull setter) && not setter.IsStatic && not (isNull (p.GetGetMethod())) && not p.PropertyType.IsValueType
                    && not (isDeclaredHere setter) && not (isOverridden setter))
                |> Array.map (fun p ->
                    sprintf "if (base.%s != null && !object.Equals(this.original.%s, base.%s)) this.original.%s = base.%s;" p.Name p.Name p.Name p.Name p.Name)
            let copies = Array.append state [| "return this.original;" |] |> String.concat "\n"
            members.Add(sprintf "private %s Original\n{\n    get\n    {\n%s\n    }\n}" originalType (indent (indent copies)))

    for c in ctors do
        let ps = c.GetParameters()
        let decl = ps |> Array.map (paramDecl entries) |> String.concat ", "
        let call = ps |> Array.map (paramCall entries) |> String.concat ", "
        if isSealed then members.Add(sprintf "public %s(%s) : this(new %s(%s)) { }" className decl originalType call)
        else members.Add(sprintf "public %s(%s) : base(%s) { }" className decl call)

    if isComposed then
        members.Add(
            sprintf "public static implicit operator %s(%s %s) => %s is null ? null : new %s(%s);"
                className originalType valueName valueName className valueName)
    if isSealed then
        members.Add(
            sprintf "public static implicit operator %s(%s %s) => %s?.%s;"
                originalType className valueName valueName (if isComposed then "original" else "Original"))
    if isComposed then
        for p in indexers do
            let ps = p.GetIndexParameters()
            let target = sprintf "this.original[%s]" (ps |> Array.map (paramCall entries) |> String.concat ", ")
            let accessors =
                [ if not (isNull (p.GetGetMethod())) then yield sprintf "get => %s;" (toWrapper p.PropertyType target)
                  if not (isNull (p.GetSetMethod())) then yield sprintf "set => %s = %s;" target (toBcl p.PropertyType "value") ]
            members.Add(
                sprintf "public %s this[%s] { %s }" (csType p.PropertyType)
                    (ps |> Array.map (paramDecl entries) |> String.concat ", ") (String.concat " " accessors))

    let propertyAccessor (p: PropertyInfo) = if isNull (p.GetGetMethod()) then p.GetSetMethod() else p.GetGetMethod()
    for p in properties |> Array.filter (fun p -> not (inheritsUnchanged (propertyAccessor p) p.Name)) do
        let getMethod = p.GetGetMethod()
        let setMethod = p.GetSetMethod()
        checkConcrete getMethod
        checkConcrete setMethod
        let accessor = propertyAccessor p
        let decl = sprintf "%s %s %s" (unchangedPrefix accessor p.Name) (csType p.PropertyType) (translate p.Name)
        let target = sprintf "%s.%s" (receiver accessor (isNull setMethod)) p.Name
        let hasGet = not (isNull getMethod)
        let hasSet = not (isNull setMethod)
        let accessors (getter: string) (setter: string) =
            [ if hasGet then yield getter
              if hasSet then yield setter ]
            |> String.concat " "
        if isSealedAttribute && isOverridden accessor && translate p.Name <> p.Name then
            let translated = "this." + translate p.Name
            members.Add(
                sprintf "public override %s %s { %s }" (bclType p.PropertyType) p.Name
                    (accessors
                        (sprintf "get => %s;" (toBcl p.PropertyType translated))
                        (sprintf "set => %s = %s;" translated (toWrapper p.PropertyType "value"))))
        let getter = toWrapper p.PropertyType target
        let setter = sprintf "%s = %s;" target (toBcl p.PropertyType "value")
        if t.IsInterface then
            let translated = "this." + translate p.Name
            members.Add(sprintf "%s %s { %s }" (csType p.PropertyType) (translate p.Name) (accessors "get;" "set;"))
            bridges.Add(
                sprintf "%s %s { %s }" (bclType p.PropertyType) (original p)
                    (accessors
                        (sprintf "get => %s;" (toBcl p.PropertyType translated))
                        (sprintf "set => %s = %s;" translated (toWrapper p.PropertyType "value"))))
        elif hasGet && hasSet then members.Add(sprintf "%s { get => %s; set => %s }" decl getter setter)
        elif hasGet then members.Add(sprintf "%s => %s;" decl getter)
        elif hasSet then members.Add(sprintf "%s { set => %s }" decl setter)

    let eventAccessor (e: EventInfo) = if isNull e.AddMethod then e.RemoveMethod else e.AddMethod
    for e in events |> Array.filter (fun e -> not (inheritsUnchanged (eventAccessor e) e.Name)) do
        checkConcrete e.AddMethod
        checkConcrete e.RemoveMethod
        let adder = eventAccessor e
        let accessors (target: string) = sprintf "{\n    add { %s += value; }\n    remove { %s -= value; }\n}" target target
        if t.IsInterface then
            members.Add(sprintf "event %s %s;" (csType e.EventHandlerType) (translate e.Name))
            bridges.Add(sprintf "event %s %s\n%s" (bclType e.EventHandlerType) (original e) (accessors ("this." + translate e.Name)))
        else
            members.Add(
                sprintf "%s event %s %s\n%s"
                    (memberPrefix adder.IsStatic) (csType e.EventHandlerType) (translate e.Name)
                    (accessors (sprintf "%s.%s" (receiver adder false) e.Name)))

    // Generic methods keep their type parameter names (TValue, ...) and repeat the constraints;
    // overrides inherit constraints, so they are only written on the translated method.
    let typeParameters (m: MethodInfo) =
        let args = m.GetGenericArguments()
        if args.Length = 0 then "" else "<" + (args |> Array.map (fun a -> a.Name) |> String.concat ", ") + ">"
    let constraints (m: MethodInfo) =
        m.GetGenericArguments()
        |> Array.choose (fun a ->
            let attrs = a.GenericParameterAttributes
            let isStruct = attrs.HasFlag GenericParameterAttributes.NotNullableValueTypeConstraint
            let items =
                [ if attrs.HasFlag GenericParameterAttributes.ReferenceTypeConstraint then "class"
                  if isStruct then "struct"
                  for c in a.GetGenericParameterConstraints() do
                      if c.FullName <> "System.ValueType" then bclType c
                  if attrs.HasFlag GenericParameterAttributes.DefaultConstructorConstraint && not isStruct then "new()" ]
            if items.IsEmpty then None else Some (sprintf " where %s : %s" a.Name (String.concat ", " items)))
        |> String.concat ""
    let isExtension (m: MethodInfo) =
        isStatic && m.GetCustomAttributesData() |> Seq.exists (fun a -> a.AttributeType.FullName = "System.Runtime.CompilerServices.ExtensionAttribute")

    for m in methods |> Array.filter (fun m -> not m.IsSpecialName && not (inheritsUnchanged m m.Name)) do
        checkConcrete m
        let ps = m.GetParameters()
        let ret = csType m.ReturnType
        let generic = typeParameters m
        let invoke (typeArguments: string) (call: string) =
            toWrapper m.ReturnType (sprintf "%s.%s%s(%s)" (receiver m false) m.Name typeArguments call)
        let translated = translate m.Name
        // A virtual method becomes virtual under its translated name, and the original is overridden
        // to call it, so overriding either name in a derived class changes the behavior seen through both.
        let overridable = m.IsVirtual && not m.IsFinal && translated <> m.Name && not isComposed
        let prefix = if overridable && not isSealed then "public virtual" else unchangedPrefix m m.Name
        let add (decl: string) (body: string) =
            members.Add(sprintf "%s %s %s%s(%s)%s%s" prefix ret translated generic decl (constraints m) body)
        let decls = ps |> Array.map (paramDecl entries)
        let calls = ps |> Array.map (paramCall entries)
        let join (items: string seq) = String.concat ", " items
        // A wrapper passed as a value of a type parameter is replaced with its original.
        let anyValue =
            match m.GetGenericArguments(), ps |> Array.filter (fun p -> p.ParameterType.ContainsGenericParameters) with
            | [| a |], [| p |] when p.ParameterType = a && not m.ReturnType.ContainsGenericParameters && not overridable -> Some p
            | _ -> None
        if t.IsInterface then members.Add(sprintf "%s %s%s(%s)%s;" ret translated generic (join decls) (constraints m))
        elif isExtension m then
            // Conversions do not apply to the receiver of an extension method, so wrappers get their own overloads.
            add (join (Seq.append [ "this " + paramDeclAs (bclType ps.[0].ParameterType) entries ps.[0] ] decls.[1..]))
                (sprintf " => %s;" (invoke generic (join (Seq.append [ modifier ps.[0] + paramName entries ps.[0] ] calls.[1..]))))
            for w in wrappers.Value |> Array.filter (fun w -> ps.[0].ParameterType.IsAssignableFrom w) do
                useWrapper w
                add (join (Seq.append [ "this " + paramDeclAs (csType w) entries ps.[0] ] decls.[1..]))
                    (sprintf " => %s;" (invoke generic (join (Seq.append [ toBcl w (paramName entries ps.[0]) ] calls.[1..]))))
        elif anyValue.IsSome && wrappers.Value.Length > 0 then
            let isVoid = m.ReturnType.FullName = "System.Void"
            let statement (expr: string) = (if isVoid then "" else "return ") + expr + ";"
            let cases =
                wrappers.Value
                |> Array.mapi (fun i w ->
                    useWrapper w
                    let name = sprintf "wrapper%d" (i + 1)
                    let call = ps |> Array.mapi (fun j p -> if p.Position = anyValue.Value.Position then toBcl w name else calls.[j]) |> join
                    sprintf "%sif (%s is %s %s) %s" (if i = 0 then "" else "else ") (paramName entries anyValue.Value) (csType w) name
                        (statement (invoke (sprintf "<%s>" (bclType w)) call)))
            let body = Array.append cases [| "else " + statement (invoke generic (join calls)) |] |> String.concat "\n"
            add (join decls) (sprintf "\n{\n%s\n}" (indent body))
        else add (join decls) (sprintf " => %s;" (invoke generic (join calls)))
        if overridable then
            let origCall = ps |> Array.map (fun p -> modifier p + toWrapper p.ParameterType p.Name) |> join
            let forward = sprintf "this.%s%s(%s)" translated generic origCall
            let implementation (name: string) =
                sprintf "%s %s%s(%s) => %s;" (bclType m.ReturnType) name generic (ps |> Array.map originalParamDecl |> join) (toBcl m.ReturnType forward)
            if t.IsInterface then bridges.Add(implementation (original m))
            else members.Add("public override " + implementation m.Name)

    let validationAttribute = "System.ComponentModel.DataAnnotations.ValidationAttribute"
    if isSealedAttribute && hierarchy |> List.exists (fun b -> b.FullName = validationAttribute) then
        // The BCL validates through a protected method, which cannot be called on the original.
        usings.Add "System.ComponentModel.DataAnnotations" |> ignore
        members.Add(
            "protected override ValidationResult IsValid(object value, ValidationContext validationContext) => "
            + "this.Original.GetValidationResult(value, validationContext);")

    let interfaces = if isComposed then t.GetInterfaces() |> Array.filter (fun i -> i.IsPublic) else [||]
    if isComposed then
        let other = decapitalize (translate "obj")
        members.Add(sprintf "public override bool Equals(object %s) => this.original.Equals(%s is %s wrapper ? wrapper.original : %s);" other other className other)
        members.Add "public override int GetHashCode() => this.original.GetHashCode();"
        members.Add "public override string ToString() => this.original.ToString();"
    for i in interfaces do
        let name = bclType i
        let target = sprintf "((%s)this.original)" name
        for p in i.GetProperties() do
            let ps = p.GetIndexParameters()
            let isIndexer = ps.Length > 0
            let arguments = ps |> Array.map (fun a -> a.Name) |> String.concat ", "
            let access = if isIndexer then sprintf "%s[%s]" target arguments else sprintf "%s.%s" target p.Name
            let accessors =
                [ if not (isNull p.GetMethod) then yield sprintf "get => %s;" access
                  if not (isNull p.SetMethod) then yield sprintf "set => %s = value;" access ]
            let memberName = if isIndexer then sprintf "this[%s]" (ps |> Array.map originalParamDecl |> String.concat ", ") else p.Name
            members.Add(sprintf "%s %s.%s { %s }" (bclType p.PropertyType) name memberName (String.concat " " accessors))
        for e in i.GetEvents() do
            members.Add(
                sprintf "event %s %s.%s { add { %s.%s += value; } remove { %s.%s -= value; } }"
                    (bclType e.EventHandlerType) name e.Name target e.Name target e.Name)
        for m in i.GetMethods() |> Array.filter (fun m -> not m.IsSpecialName) do
            let ps = m.GetParameters()
            members.Add(
                sprintf "%s %s.%s%s(%s) => %s.%s%s(%s);" (bclType m.ReturnType) name m.Name (typeParameters m)
                    (ps |> Array.map originalParamDecl |> String.concat ", ") target m.Name (typeParameters m)
                    (ps |> Array.map (fun p -> modifier p + p.Name) |> String.concat ", "))

    for e in nestedEnums do members.Add(enumDecl entries e)

    // A wrapper whose translated name equals the BCL name (e.g. JsonAttribute) would derive from itself.
    let baseClause =
        if t.IsEnum || isStatic then ""
        elif isComposed then
            if interfaces.Length = 0 then "" else " : " + (interfaces |> Array.map bclType |> String.concat ", ")
        elif isSealedAttribute then sprintf " : %s" (bclType t.BaseType)
        elif className = t.Name then sprintf " : global::%s" src
        else sprintf " : %s" (bclType t)

    // The base class may allow other targets than the sealed attribute.
    let attributeUsage =
        match t.GetCustomAttributesData() |> Seq.tryFind (fun a -> a.AttributeType.FullName = "System.AttributeUsageAttribute") with
        | Some usage when isSealedAttribute ->
            usings.Add "System" |> ignore
            let targets = enum<AttributeTargets> (Convert.ToInt32 usage.ConstructorArguments.[0].Value)
            let named = usage.NamedArguments |> Seq.map (fun a -> sprintf ", %s = %s" a.MemberName ((string a.TypedValue.Value).ToLowerInvariant())) |> String.concat ""
            let names = targets.ToString().Split(", ") |> Array.map (fun n -> "AttributeTargets." + n) |> String.concat " | "
            sprintf "[AttributeUsage(%s%s)]\n" names named
        | _ -> ""

    let enumBody = if t.IsEnum then enumDecl entries t else ""
    let usingBlock = usings |> Seq.sort |> Seq.map (sprintf "using %s;") |> String.concat "\n"
    let text =
        if t.IsEnum then
            let header = if usingBlock = "" then "" else usingBlock + "\n\n"
            sprintf "%snamespace %s;\n\n%s\n" header ns enumBody
        else
            let lines (items: string seq) = items |> Seq.map indent |> String.concat "\n"
            let body =
                if bridges.Count = 0 then lines members
                else
                    // netstandard2.0 has no default interface methods, so there a class implements both names.
                    sprintf "%s\n\n#if NETCOREAPP3_0_OR_GREATER\n%s\n#endif" (lines members) (lines bridges)
            let kind =
                if isStatic then "public static class"
                elif t.IsInterface then "public interface"
                elif isSealed then "public sealed class"
                elif t.IsAbstract then "public abstract class" else "public class"
            sprintf "%s\n\nnamespace %s;\n\n%s%s %s%s\n{\n%s\n}\n" usingBlock ns attributeUsage kind className baseClause body

    Directory.CreateDirectory folder |> ignore
    let path = Path.Combine(folder, className + ".cs")
    File.WriteAllText(path, text, UTF8Encoding(false))
    printfn "Generated %s" path

[<EntryPoint>]
let main argv =
    if argv.Length < 3 then
        eprintfn "Usage: dotnet run --project tools/translate -- <assemblyName> <fullTypeName>... <language>"
        1
    else
        let glossary = loadGlossary argv.[argv.Length - 1]
        let typeNames = argv.[1 .. argv.Length - 2]
        for typeName in typeNames do requestedTypes.Add typeName |> ignore
        for typeName in typeNames do generate glossary argv.[0] typeName
        0
