# dotnet-mutlilingual
Multilingual wrappers for the .NET Base class library

## Regenerate

```
dotnet run --project tools/translate -- netstandard System.Environment uk
dotnet run --project tools/translate -- netstandard System.Console uk
dotnet run --project tools/translate -- netstandard System.Environment uk
dotnet run --project tools/translate -- netstandard System.IO.File uk
dotnet build .\Українська\Система.СередаВиконування\
```

## Validate translation script

```
dotnet fsi tools/validate-glossary.fsx
```

## Public API surface check

