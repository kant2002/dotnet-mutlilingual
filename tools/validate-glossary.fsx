// Validates every glossary file in tools/glossary and exits with code 1 when a rule is violated.
// Usage: dotnet fsi tools/validate-glossary.fsx

open System
open System.IO
open System.Text.RegularExpressions
open System.Xml.Linq

let glossaryDir = Path.Combine(__SOURCE_DIRECTORY__, "glossary")

let errors =
    [ for path in Directory.GetFiles(glossaryDir, "*.xml") do
        for e in XDocument.Load(path).Root.Elements("entry") do
            let src = e.Attribute("src").Value
            let translation = e.Attribute("translation").Value
            if src.ToLowerInvariant() = translation.ToLowerInvariant() then
                yield
                    sprintf
                        "Entry %s have %s which correspond to original value, which is prohibited. Remove entry from glossary file"
                        src translation
            let latinRunTooLong = Regex.Matches(translation, "[A-Za-z]+") |> Seq.exists (fun m -> m.Length > 3)
            let hasOtherCharacters = not (Regex.IsMatch(translation, @"^[\p{IsCyrillic}0-9A-Za-z]*$"))
            if latinRunTooLong || hasOtherCharacters then
                yield
                    sprintf
                        "Entry %s have %s which contains characters other than Cyrillic letters, digits or Latin abbreviations of up to three letters, which is prohibited. Fix translation in glossary file"
                        src translation
            if translation <> "" && not (Char.IsUpper translation.[0]) then
                yield
                    sprintf
                        "Entry %s have %s which does not start with an uppercase letter, which is prohibited. Fix translation in glossary file"
                        src translation ]

for error in errors do eprintfn "%s" error

if errors.IsEmpty then printfn "Glossary validation passed"
else
    eprintfn "Glossary validation failed: %d error(s)" errors.Length
    exit 1
