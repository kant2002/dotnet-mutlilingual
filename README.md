# dotnet-mutlilingual
Multilingual wrappers for the .NET Base class library

## Regenerate

Regenerate all translated files:

```
dotnet build Mutlilingual.slnx -t:GenerateAllFiles
```

Regenerate the files of one project:

```
dotnet build .\Українська\Система.Текст.Джсон\ -t:GenerateAllFiles
```

The source assembly and the types to translate are set in the `.csproj` of each project.

```xml
<PropertyGroup>
  <TranslationAssemblyName>netstandard</TranslationAssemblyName>
</PropertyGroup>
<ItemGroup>
  <TranslatedType Include="System.Console" />
  <TranslatedType Include="System.Some.UnsupportedType" Ignore="true" />
</ItemGroup>
```

Public types which are not translated are recorded with `Ignore="true"` and skipped during generation.

A sealed class is translated to a wrapper which holds the original instance. The wrapper and the original convert to each other implicitly, so translated methods accept both, and their results can be assigned to both:

```csharp
JsonDocument original = ДжсонСеріалізатор.СеріалізуватиДоДокументу(value);
ДжсонДокумент wrapper = original;
```

The language is `uk` by default, use `-p:TranslationLanguage=<language>` to change it.

Translate a single type:

```
dotnet run --project tools/translate -- netstandard System.Console uk
```

## Validate translation script

```
dotnet fsi tools/validate-glossary.fsx
```

## Public API surface check

Each project which perform public API check should have `<PerformApiCheck>true</PerformApiCheck>` in property group.

## Current process

```mermaid
flowchart TD
    subgraph DET["Детерминированные процессы"]
        D1["Д1. Генерация перевода по словарю"]
        D2["Д2. Валидация словаря"]
        D3["Д3. Фиксация валидированного API статическими инструментами"]
    end

    subgraph NONDET["Недетерминированные процессы"]
        H1["Н1. Пополнение словаря из переведенного кода"]
        H2["Н2. Пополнение словаря новым текстом"]
        H3["Н3. Доработка генератора"]
        H4["Н4. Описание публичного API существующего кода"]
    end

    A1["А1. Словарь переводов группы слов"]
    A2["А2. Сгенерированные файлы"]
    A3["А3. Описание провалидированного API"]
    A4["А4. Ошибки в словаре"]
    A5["А5. Ошибки несоответствия сгенерированного API"]
    A6["А6. Тип из BCL"]
    A7["А7. Генератор перевода"]

    A1 --> D1
    A7 --> D1
    D1 --> A2

    A1 --> D2
    D2 --> A4

    A1 --> D3
    A3 --> D3
    D3 --> A5

    A2 -.-> H1
    H1 -.-> A1

    A6 -.-> H2
    H2 -.-> A2

    A7 -.-> H3
    H3 -.-> A7

    A2 -.-> H4
    H4 -.-> A3
```