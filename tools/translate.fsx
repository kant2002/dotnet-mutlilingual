// Generates a translated wrapper for a public static .NET class.
// Usage: dotnet fsi tools/translate.fsx <assemblyName> <fullTypeName> <outputRoot>
// Example: dotnet fsi tools/translate.fsx System.Console System.Console Українська

open System
open System.Collections.Generic
open System.IO
open System.Reflection
open System.Text
open System.Text.RegularExpressions

// Ukrainian glossary. Keys are lowercase words or space-separated phrases (longest match wins).
// An empty value drops the word (like "Is" in IsInputRedirected).
let glossary =
    Map.ofList [
        "system", "Система"
        "runtime", "СередаВиконування"
        "console", "Консоль"
        "background", "Фоновий"
        "back", "Фоновий"
        "foreground", "Передній"
        "fore", "Передній"
        "foreground color", "КолірПередньогоФону"
        "color", "Колір"
        "buffer", "Буфер"
        "height", "Висота"
        "width", "Ширина"
        "caps lock", "БлокЗагол"
        "number lock", "БлокЦифр"
        "cursor", "Курсор"
        "left", "Ліво"
        "top", "Верх"
        "size", "Розмір"
        "visible", "Видимий"
        "error", "Помилка"
        "standard error", "СтандартнуПомилку"
        "new error", "НовуПомилку"
        "set error", "ВстановитиПомилку"
        "in", "Вхід"
        "input", "Вхід"
        "out", "Вихід"
        "output", "Вихід"
        "standard", "Стандартний"
        "open", "Відкрити"
        "encoding", "Кодування"
        "is", ""
        "redirected", "Перенаправлен"
        "title", "Заголовок"
        "treat", "Обробляти"
        "control", "Control"
        "c", "C"
        "as", "Як"
        "available", "Доступна"
        "key", "Кнопка"
        "read key", "ПрочитатиКнопку"
        "cancel key press", "КнопкаВідміниНатиснена"
        "cancel", "Відміни"
        "press", "Натиснена"
        "largest", "Найбільша"
        "window", "Вікно"
        "beep", "Гудок"
        "clear", "Очистити"
        "move", "Перемістити"
        "area", "Область"
        "source", "Джерело"
        "target", "Одержувач"
        "char", "Символ"
        "set buffer size", "ВстановитиРозмірБуфера"
        "set cursor position", "ВстановитиПозиціюКурсора"
        "set", "Встановити"
        "get", "Отримати"
        "handle", "Дескриптор"
        "reset", "Скинути"
        "position", "Позиція"
        "read", "Прочитати"
        "line", "Рядок"
        "write", "Написати"
        "value", "Значення"
        "format", "Формат"
        "arg", "Арг"
        "arg0", "Арг0"
        "arg1", "Арг1"
        "arg2", "Арг2"
        "index", "Індекс"
        "count", "Кількість"
        "new", "Новий"
        "frequency", "Частота"
        "duration", "Тривалість"
        "intercept", "Перехопити"
    ]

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

let translateWords (name: string) =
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
let translateName (name: string) = capitalize (translateWords name)
let translateAssembly (name: string) = name.Split('.') |> Array.map translateName |> String.concat "."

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

let paramDecl (p: ParameterInfo) =
    let pars = if p.IsDefined(typeof<ParamArrayAttribute>, false) then "params " else ""
    sprintf "%s%s%s %s" pars (modifier p) (csType p.ParameterType) (decapitalize (translateWords p.Name))

let paramCall (p: ParameterInfo) =
    sprintf "%s%s" (modifier p) (decapitalize (translateWords p.Name))

let indent (text: string) =
    text.Split('\n') |> Array.map (fun l -> if l = "" then l else "    " + l) |> String.concat "\n"


let generate (asmName: string) (typeName: string) (outRoot: string) =
    let t = (Assembly.Load asmName).GetType(typeName, true)
    if not (t.IsPublic && t.IsAbstract && t.IsSealed) then
        failwithf "'%s' is not a public static class" typeName

    let flags = BindingFlags.Public ||| BindingFlags.Static ||| BindingFlags.DeclaredOnly
    let src = t.FullName.Replace('+', '.')
    let members = ResizeArray<string>()

    for p in t.GetProperties(flags) do
        let decl = sprintf "public static %s %s" (csType p.PropertyType) (translateName p.Name)
        let target = sprintf "%s.%s" src p.Name
        let hasGet = not (isNull p.GetMethod)
        let hasSet = not (isNull p.SetMethod)
        if hasGet && hasSet then members.Add(sprintf "%s { get => %s; set => %s = value; }" decl target target)
        elif hasGet then members.Add(sprintf "%s => %s;" decl target)
        elif hasSet then members.Add(sprintf "%s { set => %s = value; }" decl target)

    for e in t.GetEvents(flags) do
        members.Add(
            sprintf "public static event %s %s\n{\n    add { %s.%s += value; }\n    remove { %s.%s -= value; }\n}"
                (csType e.EventHandlerType) (translateName e.Name) src e.Name src e.Name)

    for m in t.GetMethods(flags) do
        if not m.IsSpecialName then
            if m.IsGenericMethodDefinition then
                eprintfn "warning: skipped generic method '%s'" m.Name
            else
                let ps = m.GetParameters()
                let decl = ps |> Array.map paramDecl |> String.concat ", "
                let call = ps |> Array.map paramCall |> String.concat ", "
                let ret = csType m.ReturnType
                members.Add(sprintf "public static %s %s(%s) => %s.%s(%s);" ret (translateName m.Name) decl src m.Name call)

    // Folder and namespace follow the .NET project convention: the first segment of the
    // assembly name is the root namespace, further namespace segments become folders.
    let rootNs = asmName.Split('.').[0]
    let nsParts = (if isNull t.Namespace then "" else t.Namespace).Split('.', StringSplitOptions.RemoveEmptyEntries)
    let nested = if nsParts.Length > 0 && nsParts.[0] = rootNs then nsParts.[1..] else nsParts
    let translatedNested = nested |> Array.map translateName
    let ns = String.Join(".", Array.append [| translateName rootNs |] translatedNested)
    let folder = Path.Combine(Array.append [| outRoot; translateAssembly asmName |] translatedNested)
    let className = translateName t.Name

    let usingBlock = usings |> Seq.sort |> Seq.map (sprintf "using %s;") |> String.concat "\n"
    let body = members |> Seq.map indent |> String.concat "\n"
    let text = sprintf "%s\n\nnamespace %s;\n\npublic static class %s\n{\n%s\n}\n" usingBlock ns className body

    Directory.CreateDirectory folder |> ignore
    let path = Path.Combine(folder, className + ".cs")
    File.WriteAllText(path, text, UTF8Encoding(false))
    printfn "Generated %s" path

match fsi.CommandLineArgs |> Array.skip 1 with
| [| asmName; typeName; outRoot |] -> generate asmName typeName outRoot
| _ -> eprintfn "Usage: dotnet fsi translate.fsx <assemblyName> <fullTypeName> <outputRoot>"
