# dotnet-mutlilingual
Multilingual wrappers for the .NET Base class library

## Regenerate

```
dotnet fsi tools/translate.fsx netstandard System.Environment uk
dotnet fsi tools/translate.fsx netstandard System.Console uk
dotnet build .\Українська\Система.СередаВиконування\
```

## Validate translation script

```
dotnet fsi tools/validate-glossary.fsx
```