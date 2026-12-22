# dotnet-mutlilingual
Multilingual wrappers for the .NET Base class library

## Regenerate

```
dotnet run --project tools/translate -- netstandard System.Environment uk
dotnet run --project tools/translate -- netstandard System.Console uk
dotnet run --project tools/translate -- netstandard System.Environment uk
dotnet run --project tools/translate -- netstandard System.IO.File uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.DataType uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Validator uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.CompareAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.DataTypeAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.DisplayColumnAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.DisplayFormatAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.MaxLengthAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.MinLengthAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.RangeAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.RegularExpressionAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.RequiredAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.ScaffoldColumnAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.StringLengthAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.UIHintAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.ValidationAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.ValidationException uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.ValidationResult uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Schema.ColumnAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Schema.ComplexTypeAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Schema.ForeignKeyAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Schema.InversePropertyAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute uk
dotnet run --project tools/translate -- System.ComponentModel.Annotations System.ComponentModel.DataAnnotations.Schema.TableAttribute uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.JsonCommentHandling uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.JsonSerializerDefaults uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.JsonTokenType uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.JsonValueKind uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonIgnoreCondition uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonKnownNamingPolicy uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonNumberHandling uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonObjectCreationHandling uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonSourceGenerationMode uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonUnknownDerivedTypeHandling uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonUnknownTypeHandling uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonUnmappedMemberHandling uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.Metadata.JsonTypeInfoKind uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.JsonSerializer uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.JsonException uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonAttribute uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonConverterAttribute uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonDerivedTypeAttribute uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonStringEnumConverter uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.JsonUnmappedMemberHandlingAttribute uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.Metadata.JsonPolymorphismOptions uk
dotnet run --project tools/translate -- System.Text.Json System.Text.Json.Serialization.Metadata.JsonTypeInfoResolver uk
dotnet build .\Українська\Система.СередаВиконування\
dotnet build .\Українська\Система.КомпонентнаМодель.Аннотації\
dotnet build .\Українська\Система.Текст.Джсон\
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