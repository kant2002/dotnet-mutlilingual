using System;
using System.Text.Json.Serialization.Metadata;

namespace Система.Текст.Джсон.Серіалізація.Метадані;

public static class ДжсонРозвязувачІнформаціїПроТип
{
    public static IJsonTypeInfoResolver Обєднати(params IJsonTypeInfoResolver[] розвязувачі) => System.Text.Json.Serialization.Metadata.JsonTypeInfoResolver.Combine(розвязувачі);
    public static IJsonTypeInfoResolver ЗДоданимМодифікатором(this IJsonTypeInfoResolver розвязувач, Action<JsonTypeInfo> модифікатор) => System.Text.Json.Serialization.Metadata.JsonTypeInfoResolver.WithAddedModifier(розвязувач, модифікатор);
}
