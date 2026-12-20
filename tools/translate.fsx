// Generates a translated wrapper for a public static .NET class.
// Usage: dotnet fsi tools/translate.fsx <assemblyName> <fullTypeName> <language>
// Example: dotnet fsi tools/translate.fsx System.Console System.Console uk
// The glossary is read from tools/glossary/<language>.xml. Its `folder` attribute names
// the output folder under the repository root.

#r "nuget: System.Reflection.MetadataLoadContext, 10.0.8"

open System
open System.Collections.Generic
open System.IO
open System.Reflection
open System.Text
open System.Text.RegularExpressions
open System.Xml.Linq

type Glossary = { Folder: string; Entries: Map<string, string> }

// Keys are lowercase words or space-separated phrases (longest match wins).
// An empty translation drops the word (like "is" in IsInputRedirected).
let loadGlossary (language: string) : Glossary =
    let path = Path.Combine(__SOURCE_DIRECTORY__, "glossary", language + ".xml")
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
let splitWords (name: string) =
    [| for m in Regex.Matches(name, @"[A-Z]+(?![a-z])|[A-Z]?[a-z0-9]+") -> m.Value |]

let translateWords (glossary: Map<string, string>) (name: string) =
    let words = splitWords name
    let rec go i acc =
        if i >= words.Length then List.rev acc
        else
            let phrase n = String.Join(" ", words.[i .. i + n - 1]).ToLowerInvariant()
            let found =
                [ words.Length - i .. -1 .. 1 ]
                |> List.tryPick (fun n -> Map.tryFind (phrase n) glossary |> Option.map (fun t -> n, t))
            match found with
            | Some (n, t) -> go (i + n) (t :: acc)
            | None ->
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

let rec csType (t: Type) : string =
    if t.IsByRef then csType (t.GetElementType())
    elif t.IsArray then csType (t.GetElementType()) + "[]"
    elif primitives.ContainsKey t.FullName then primitives.[t.FullName]
    elif t.IsNested then csType t.DeclaringType + "." + t.Name
    elif t.IsGenericType then
        addUsing t
        let baseName = t.Name.Substring(0, t.Name.IndexOf('`'))
        let args = t.GetGenericArguments() |> Array.map csType |> String.concat ", "
        sprintf "%s<%s>" baseName args
    else
        addUsing t
        t.Name

let modifier (p: ParameterInfo) =
    if p.ParameterType.IsByRef then (if p.IsOut then "out " else "ref ") else ""

let paramDecl (glossary: Map<string, string>) (p: ParameterInfo) =
    let isParams = p.GetCustomAttributesData() |> Seq.exists (fun a -> a.AttributeType.FullName = "System.ParamArrayAttribute")
    let pars = if isParams then "params " else ""
    sprintf "%s%s%s %s" pars (modifier p) (csType p.ParameterType) (decapitalize (translateWords glossary p.Name))

let paramCall (glossary: Map<string, string>) (p: ParameterInfo) =
    sprintf "%s%s" (modifier p) (decapitalize (translateWords glossary p.Name))

let indent (text: string) =
    text.Split('\n') |> Array.map (fun l -> if l = "" then l else "    " + l) |> String.concat "\n"


// netstandard2.0 reference assemblies from the NETStandard.Library package. Types are read
// from these instead of the running runtime, so only APIs that exist on netstandard2.0 are emitted.
let referenceFolder () =
    let packages =
        match Environment.GetEnvironmentVariable "NUGET_PACKAGES" with
        | null | "" -> Path.Combine(Environment.GetFolderPath Environment.SpecialFolder.UserProfile, ".nuget", "packages")
        | p -> p
    let dir = Path.Combine(packages, "netstandard.library", "2.0.3", "build", "netstandard2.0", "ref")
    if not (Directory.Exists dir) then
        failwithf "netstandard2.0 reference assemblies not found at '%s'. Run 'dotnet restore' on the netstandard2.0 project first." dir
    dir

let generate (glossary: Glossary) (asmName: string) (typeName: string) =
    let entries = glossary.Entries
    let translate = translateName entries
    let resolver = PathAssemblyResolver(Directory.GetFiles(referenceFolder (), "*.dll"))
    use ctx = new MetadataLoadContext(resolver, "netstandard")
    let t = ctx.LoadFromAssemblyName(AssemblyName(asmName)).GetType(typeName, true)
    if not (t.IsPublic && t.IsAbstract && t.IsSealed) then
        failwithf "'%s' is not a public static class" typeName

    let flags = BindingFlags.Public ||| BindingFlags.Static ||| BindingFlags.DeclaredOnly
    let src = t.FullName.Replace('+', '.')
    let members = ResizeArray<string>()

    for p in t.GetProperties(flags) do
        let decl = sprintf "public static %s %s" (csType p.PropertyType) (translate p.Name)
        let target = sprintf "%s.%s" src p.Name
        let hasGet = not (isNull p.GetMethod)
        let hasSet = not (isNull p.SetMethod)
        if hasGet && hasSet then members.Add(sprintf "%s { get => %s; set => %s = value; }" decl target target)
        elif hasGet then members.Add(sprintf "%s => %s;" decl target)
        elif hasSet then members.Add(sprintf "%s { set => %s = value; }" decl target)

    for e in t.GetEvents(flags) do
        members.Add(
            sprintf "public static event %s %s\n{\n    add { %s.%s += value; }\n    remove { %s.%s -= value; }\n}"
                (csType e.EventHandlerType) (translate e.Name) src e.Name src e.Name)

    for m in t.GetMethods(flags) do
        if not m.IsSpecialName then
            if m.IsGenericMethodDefinition then
                eprintfn "warning: skipped generic method '%s'" m.Name
            else
                let ps = m.GetParameters()
                let decl = ps |> Array.map (paramDecl entries) |> String.concat ", "
                let call = ps |> Array.map (paramCall entries) |> String.concat ", "
                let ret = csType m.ReturnType
                members.Add(sprintf "public static %s %s(%s) => %s.%s(%s);" ret (translate m.Name) decl src m.Name call)

    // Folder and namespace follow the .NET project convention: the first segment of the
    // assembly name is the root namespace, further namespace segments become folders.
    // netstandard is only a facade, so output is named after the assembly that declares the types.
    let outAsm = if asmName = "netstandard" then "System.Runtime" else asmName
    let rootNs = outAsm.Split('.').[0]
    let nsParts = (if isNull t.Namespace then "" else t.Namespace).Split('.', StringSplitOptions.RemoveEmptyEntries)
    let nested = if nsParts.Length > 0 && nsParts.[0] = rootNs then nsParts.[1..] else nsParts
    let translatedNested = nested |> Array.map translate
    let ns = String.Join(".", Array.append [| translate rootNs |] translatedNested)
    let repoRoot = Path.GetFullPath(Path.Combine(__SOURCE_DIRECTORY__, ".."))
    let folder = Path.Combine(Array.append [| repoRoot; glossary.Folder; translateAssembly entries outAsm |] translatedNested)
    let className = translate t.Name

    let usingBlock = usings |> Seq.sort |> Seq.map (sprintf "using %s;") |> String.concat "\n"
    let body = members |> Seq.map indent |> String.concat "\n"
    let text = sprintf "%s\n\nnamespace %s;\n\npublic static class %s\n{\n%s\n}\n" usingBlock ns className body

    Directory.CreateDirectory folder |> ignore
    let path = Path.Combine(folder, className + ".cs")
    File.WriteAllText(path, text, UTF8Encoding(false))
    printfn "Generated %s" path

match fsi.CommandLineArgs |> Array.skip 1 with
| [| asmName; typeName; language |] -> generate (loadGlossary language) asmName typeName
| _ -> eprintfn "Usage: dotnet fsi translate.fsx <assemblyName> <fullTypeName> <language>"
