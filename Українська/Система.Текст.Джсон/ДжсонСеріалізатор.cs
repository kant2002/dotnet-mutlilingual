using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using Система.Текст.Джсон.Вузли;

namespace Система.Текст.Джсон;

public static class ДжсонСеріалізатор
{
    public static bool РефлексіяУвімкненаЗаЗамовчуванням => System.Text.Json.JsonSerializer.IsReflectionEnabledByDefault;
    public static TValue Десеріалізувати<TValue>(this JsonDocument документ, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>(документ, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(this ДжсонДокумент документ, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>((JsonDocument)(документ), (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(this JsonDocument документ, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize(документ, типРезультату, (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(this ДжсонДокумент документ, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize((JsonDocument)(документ), типРезультату, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(this JsonDocument документ, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>(документ, інформаціяПроТипДжсон);
    public static TValue Десеріалізувати<TValue>(this ДжсонДокумент документ, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>((JsonDocument)(документ), інформаціяПроТипДжсон);
    public static object Десеріалізувати(this JsonDocument документ, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize(документ, інформаціяПроТипДжсон);
    public static object Десеріалізувати(this ДжсонДокумент документ, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize((JsonDocument)(документ), інформаціяПроТипДжсон);
    public static object Десеріалізувати(this JsonDocument документ, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize(документ, типРезультату, контекст);
    public static object Десеріалізувати(this ДжсонДокумент документ, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize((JsonDocument)(документ), типРезультату, контекст);
    public static TValue Десеріалізувати<TValue>(this JsonElement елемент, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>(елемент, (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(this JsonElement елемент, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize(елемент, типРезультату, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(this JsonElement елемент, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>(елемент, інформаціяПроТипДжсон);
    public static object Десеріалізувати(this JsonElement елемент, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize(елемент, інформаціяПроТипДжсон);
    public static object Десеріалізувати(this JsonElement елемент, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize(елемент, типРезультату, контекст);
    public static TValue Десеріалізувати<TValue>(this JsonNode вузол, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>(вузол, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(this ДжсонМасив вузол, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>((JsonArray)(вузол), (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(this ДжсонОбєкт вузол, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>((JsonObject)(вузол), (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(this JsonNode вузол, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize(вузол, типРезультату, (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(this ДжсонМасив вузол, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize((JsonArray)(вузол), типРезультату, (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(this ДжсонОбєкт вузол, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize((JsonObject)(вузол), типРезультату, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(this JsonNode вузол, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>(вузол, інформаціяПроТипДжсон);
    public static TValue Десеріалізувати<TValue>(this ДжсонМасив вузол, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>((JsonArray)(вузол), інформаціяПроТипДжсон);
    public static TValue Десеріалізувати<TValue>(this ДжсонОбєкт вузол, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>((JsonObject)(вузол), інформаціяПроТипДжсон);
    public static object Десеріалізувати(this JsonNode вузол, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize(вузол, інформаціяПроТипДжсон);
    public static object Десеріалізувати(this ДжсонМасив вузол, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize((JsonArray)(вузол), інформаціяПроТипДжсон);
    public static object Десеріалізувати(this ДжсонОбєкт вузол, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize((JsonObject)(вузол), інформаціяПроТипДжсон);
    public static object Десеріалізувати(this JsonNode вузол, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize(вузол, типРезультату, контекст);
    public static object Десеріалізувати(this ДжсонМасив вузол, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize((JsonArray)(вузол), типРезультату, контекст);
    public static object Десеріалізувати(this ДжсонОбєкт вузол, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize((JsonObject)(вузол), типРезультату, контекст);
    public static ДжсонДокумент СеріалізуватиДоДокументу<TValue>(TValue значення, ДжсонПараметриСеріалізатора опції = null)
    {
        if (значення is ДжсонДокумент wrapper1) return (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument<JsonDocument>((JsonDocument)(wrapper1), (JsonSerializerOptions)(опції)));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) return (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument<JsonSerializerOptions>((JsonSerializerOptions)(wrapper2), (JsonSerializerOptions)(опції)));
        else if (значення is ДжсонМасив wrapper3) return (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument<JsonArray>((JsonArray)(wrapper3), (JsonSerializerOptions)(опції)));
        else if (значення is ДжсонОбєкт wrapper4) return (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument<JsonObject>((JsonObject)(wrapper4), (JsonSerializerOptions)(опції)));
        else if (значення is Utf8ДжсонПисач wrapper5) return (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument<Utf8JsonWriter>((Utf8JsonWriter)(wrapper5), (JsonSerializerOptions)(опції)));
        else return (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument<TValue>(значення, (JsonSerializerOptions)(опції)));
    }
    public static ДжсонДокумент СеріалізуватиДоДокументу(object значення, Type вхідТип, ДжсонПараметриСеріалізатора опції = null) => (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument(значення, вхідТип, (JsonSerializerOptions)(опції)));
    public static ДжсонДокумент СеріалізуватиДоДокументу<TValue>(TValue значення, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument<TValue>(значення, інформаціяПроТипДжсон));
    public static ДжсонДокумент СеріалізуватиДоДокументу(object значення, JsonTypeInfo інформаціяПроТипДжсон) => (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument(значення, інформаціяПроТипДжсон));
    public static ДжсонДокумент СеріалізуватиДоДокументу(object значення, Type вхідТип, JsonSerializerContext контекст) => (ДжсонДокумент)(System.Text.Json.JsonSerializer.SerializeToDocument(значення, вхідТип, контекст));
    public static JsonElement СеріалізуватиДоЕлементу<TValue>(TValue значення, ДжсонПараметриСеріалізатора опції = null)
    {
        if (значення is ДжсонДокумент wrapper1) return System.Text.Json.JsonSerializer.SerializeToElement<JsonDocument>((JsonDocument)(wrapper1), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) return System.Text.Json.JsonSerializer.SerializeToElement<JsonSerializerOptions>((JsonSerializerOptions)(wrapper2), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонМасив wrapper3) return System.Text.Json.JsonSerializer.SerializeToElement<JsonArray>((JsonArray)(wrapper3), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонОбєкт wrapper4) return System.Text.Json.JsonSerializer.SerializeToElement<JsonObject>((JsonObject)(wrapper4), (JsonSerializerOptions)(опції));
        else if (значення is Utf8ДжсонПисач wrapper5) return System.Text.Json.JsonSerializer.SerializeToElement<Utf8JsonWriter>((Utf8JsonWriter)(wrapper5), (JsonSerializerOptions)(опції));
        else return System.Text.Json.JsonSerializer.SerializeToElement<TValue>(значення, (JsonSerializerOptions)(опції));
    }
    public static JsonElement СеріалізуватиДоЕлементу(object значення, Type вхідТип, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.SerializeToElement(значення, вхідТип, (JsonSerializerOptions)(опції));
    public static JsonElement СеріалізуватиДоЕлементу<TValue>(TValue значення, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.SerializeToElement<TValue>(значення, інформаціяПроТипДжсон);
    public static JsonElement СеріалізуватиДоЕлементу(object значення, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.SerializeToElement(значення, інформаціяПроТипДжсон);
    public static JsonElement СеріалізуватиДоЕлементу(object значення, Type вхідТип, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.SerializeToElement(значення, вхідТип, контекст);
    public static JsonNode СеріалізуватиДоВузла<TValue>(TValue значення, ДжсонПараметриСеріалізатора опції = null)
    {
        if (значення is ДжсонДокумент wrapper1) return System.Text.Json.JsonSerializer.SerializeToNode<JsonDocument>((JsonDocument)(wrapper1), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) return System.Text.Json.JsonSerializer.SerializeToNode<JsonSerializerOptions>((JsonSerializerOptions)(wrapper2), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонМасив wrapper3) return System.Text.Json.JsonSerializer.SerializeToNode<JsonArray>((JsonArray)(wrapper3), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонОбєкт wrapper4) return System.Text.Json.JsonSerializer.SerializeToNode<JsonObject>((JsonObject)(wrapper4), (JsonSerializerOptions)(опції));
        else if (значення is Utf8ДжсонПисач wrapper5) return System.Text.Json.JsonSerializer.SerializeToNode<Utf8JsonWriter>((Utf8JsonWriter)(wrapper5), (JsonSerializerOptions)(опції));
        else return System.Text.Json.JsonSerializer.SerializeToNode<TValue>(значення, (JsonSerializerOptions)(опції));
    }
    public static JsonNode СеріалізуватиДоВузла(object значення, Type вхідТип, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.SerializeToNode(значення, вхідТип, (JsonSerializerOptions)(опції));
    public static JsonNode СеріалізуватиДоВузла<TValue>(TValue значення, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.SerializeToNode<TValue>(значення, інформаціяПроТипДжсон);
    public static JsonNode СеріалізуватиДоВузла(object значення, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.SerializeToNode(значення, інформаціяПроТипДжсон);
    public static JsonNode СеріалізуватиДоВузла(object значення, Type вхідТип, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.SerializeToNode(значення, вхідТип, контекст);
    public static TValue Десеріалізувати<TValue>(ReadOnlySpan<byte> utf8Джсон, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>(utf8Джсон, (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(ReadOnlySpan<byte> utf8Джсон, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize(utf8Джсон, типРезультату, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(ReadOnlySpan<byte> utf8Джсон, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>(utf8Джсон, інформаціяПроТипДжсон);
    public static object Десеріалізувати(ReadOnlySpan<byte> utf8Джсон, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize(utf8Джсон, інформаціяПроТипДжсон);
    public static object Десеріалізувати(ReadOnlySpan<byte> utf8Джсон, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize(utf8Джсон, типРезультату, контекст);
    public static ValueTask<TValue> ДесеріалізуватиАсинхронно<TValue>(Stream utf8Джсон, ДжсонПараметриСеріалізатора опції = null, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.DeserializeAsync<TValue>(utf8Джсон, (JsonSerializerOptions)(опції), токенСкасування);
    public static TValue Десеріалізувати<TValue>(Stream utf8Джсон, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>(utf8Джсон, (JsonSerializerOptions)(опції));
    public static ValueTask<object> ДесеріалізуватиАсинхронно(Stream utf8Джсон, Type типРезультату, ДжсонПараметриСеріалізатора опції = null, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.DeserializeAsync(utf8Джсон, типРезультату, (JsonSerializerOptions)(опції), токенСкасування);
    public static object Десеріалізувати(Stream utf8Джсон, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize(utf8Джсон, типРезультату, (JsonSerializerOptions)(опції));
    public static ValueTask<TValue> ДесеріалізуватиАсинхронно<TValue>(Stream utf8Джсон, JsonTypeInfo<TValue> інформаціяПроТипДжсон, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.DeserializeAsync<TValue>(utf8Джсон, інформаціяПроТипДжсон, токенСкасування);
    public static ValueTask<object> ДесеріалізуватиАсинхронно(Stream utf8Джсон, JsonTypeInfo інформаціяПроТипДжсон, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.DeserializeAsync(utf8Джсон, інформаціяПроТипДжсон, токенСкасування);
    public static TValue Десеріалізувати<TValue>(Stream utf8Джсон, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>(utf8Джсон, інформаціяПроТипДжсон);
    public static object Десеріалізувати(Stream utf8Джсон, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize(utf8Джсон, інформаціяПроТипДжсон);
    public static ValueTask<object> ДесеріалізуватиАсинхронно(Stream utf8Джсон, Type типРезультату, JsonSerializerContext контекст, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.DeserializeAsync(utf8Джсон, типРезультату, контекст, токенСкасування);
    public static object Десеріалізувати(Stream utf8Джсон, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize(utf8Джсон, типРезультату, контекст);
    public static IAsyncEnumerable<TValue> ДесеріалізуватиАсинхроннуПослідовність<TValue>(Stream utf8Джсон, ДжсонПараметриСеріалізатора опції = null, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.DeserializeAsyncEnumerable<TValue>(utf8Джсон, (JsonSerializerOptions)(опції), токенСкасування);
    public static IAsyncEnumerable<TValue> ДесеріалізуватиАсинхроннуПослідовність<TValue>(Stream utf8Джсон, JsonTypeInfo<TValue> інформаціяПроТипДжсон, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.DeserializeAsyncEnumerable<TValue>(utf8Джсон, інформаціяПроТипДжсон, токенСкасування);
    public static TValue Десеріалізувати<TValue>(string джсон, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>(джсон, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(ReadOnlySpan<char> джсон, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>(джсон, (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(string джсон, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize(джсон, типРезультату, (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(ReadOnlySpan<char> джсон, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize(джсон, типРезультату, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(string джсон, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>(джсон, інформаціяПроТипДжсон);
    public static TValue Десеріалізувати<TValue>(ReadOnlySpan<char> джсон, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>(джсон, інформаціяПроТипДжсон);
    public static object Десеріалізувати(string джсон, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize(джсон, інформаціяПроТипДжсон);
    public static object Десеріалізувати(ReadOnlySpan<char> джсон, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize(джсон, інформаціяПроТипДжсон);
    public static object Десеріалізувати(string джсон, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize(джсон, типРезультату, контекст);
    public static object Десеріалізувати(ReadOnlySpan<char> джсон, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize(джсон, типРезультату, контекст);
    public static TValue Десеріалізувати<TValue>(ref Utf8JsonReader читач, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize<TValue>(ref читач, (JsonSerializerOptions)(опції));
    public static object Десеріалізувати(ref Utf8JsonReader читач, Type типРезультату, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Deserialize(ref читач, типРезультату, (JsonSerializerOptions)(опції));
    public static TValue Десеріалізувати<TValue>(ref Utf8JsonReader читач, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize<TValue>(ref читач, інформаціяПроТипДжсон);
    public static object Десеріалізувати(ref Utf8JsonReader читач, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Deserialize(ref читач, інформаціяПроТипДжсон);
    public static object Десеріалізувати(ref Utf8JsonReader читач, Type типРезультату, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Deserialize(ref читач, типРезультату, контекст);
    public static byte[] СеріалізуватиДоUtf8Байтів<TValue>(TValue значення, ДжсонПараметриСеріалізатора опції = null)
    {
        if (значення is ДжсонДокумент wrapper1) return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<JsonDocument>((JsonDocument)(wrapper1), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<JsonSerializerOptions>((JsonSerializerOptions)(wrapper2), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонМасив wrapper3) return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<JsonArray>((JsonArray)(wrapper3), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонОбєкт wrapper4) return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<JsonObject>((JsonObject)(wrapper4), (JsonSerializerOptions)(опції));
        else if (значення is Utf8ДжсонПисач wrapper5) return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<Utf8JsonWriter>((Utf8JsonWriter)(wrapper5), (JsonSerializerOptions)(опції));
        else return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<TValue>(значення, (JsonSerializerOptions)(опції));
    }
    public static byte[] СеріалізуватиДоUtf8Байтів(object значення, Type вхідТип, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(значення, вхідТип, (JsonSerializerOptions)(опції));
    public static byte[] СеріалізуватиДоUtf8Байтів<TValue>(TValue значення, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.SerializeToUtf8Bytes<TValue>(значення, інформаціяПроТипДжсон);
    public static byte[] СеріалізуватиДоUtf8Байтів(object значення, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(значення, інформаціяПроТипДжсон);
    public static byte[] СеріалізуватиДоUtf8Байтів(object значення, Type вхідТип, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(значення, вхідТип, контекст);
    public static Task СеріалізуватиАсинхронно<TValue>(Stream utf8Джсон, TValue значення, ДжсонПараметриСеріалізатора опції = null, CancellationToken токенСкасування = default)
    {
        if (значення is ДжсонДокумент wrapper1) return System.Text.Json.JsonSerializer.SerializeAsync<JsonDocument>(utf8Джсон, (JsonDocument)(wrapper1), (JsonSerializerOptions)(опції), токенСкасування);
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) return System.Text.Json.JsonSerializer.SerializeAsync<JsonSerializerOptions>(utf8Джсон, (JsonSerializerOptions)(wrapper2), (JsonSerializerOptions)(опції), токенСкасування);
        else if (значення is ДжсонМасив wrapper3) return System.Text.Json.JsonSerializer.SerializeAsync<JsonArray>(utf8Джсон, (JsonArray)(wrapper3), (JsonSerializerOptions)(опції), токенСкасування);
        else if (значення is ДжсонОбєкт wrapper4) return System.Text.Json.JsonSerializer.SerializeAsync<JsonObject>(utf8Джсон, (JsonObject)(wrapper4), (JsonSerializerOptions)(опції), токенСкасування);
        else if (значення is Utf8ДжсонПисач wrapper5) return System.Text.Json.JsonSerializer.SerializeAsync<Utf8JsonWriter>(utf8Джсон, (Utf8JsonWriter)(wrapper5), (JsonSerializerOptions)(опції), токенСкасування);
        else return System.Text.Json.JsonSerializer.SerializeAsync<TValue>(utf8Джсон, значення, (JsonSerializerOptions)(опції), токенСкасування);
    }
    public static void Серіалізувати<TValue>(Stream utf8Джсон, TValue значення, ДжсонПараметриСеріалізатора опції = null)
    {
        if (значення is ДжсонДокумент wrapper1) System.Text.Json.JsonSerializer.Serialize<JsonDocument>(utf8Джсон, (JsonDocument)(wrapper1), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) System.Text.Json.JsonSerializer.Serialize<JsonSerializerOptions>(utf8Джсон, (JsonSerializerOptions)(wrapper2), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонМасив wrapper3) System.Text.Json.JsonSerializer.Serialize<JsonArray>(utf8Джсон, (JsonArray)(wrapper3), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонОбєкт wrapper4) System.Text.Json.JsonSerializer.Serialize<JsonObject>(utf8Джсон, (JsonObject)(wrapper4), (JsonSerializerOptions)(опції));
        else if (значення is Utf8ДжсонПисач wrapper5) System.Text.Json.JsonSerializer.Serialize<Utf8JsonWriter>(utf8Джсон, (Utf8JsonWriter)(wrapper5), (JsonSerializerOptions)(опції));
        else System.Text.Json.JsonSerializer.Serialize<TValue>(utf8Джсон, значення, (JsonSerializerOptions)(опції));
    }
    public static Task СеріалізуватиАсинхронно(Stream utf8Джсон, object значення, Type вхідТип, ДжсонПараметриСеріалізатора опції = null, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.SerializeAsync(utf8Джсон, значення, вхідТип, (JsonSerializerOptions)(опції), токенСкасування);
    public static void Серіалізувати(Stream utf8Джсон, object значення, Type вхідТип, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Serialize(utf8Джсон, значення, вхідТип, (JsonSerializerOptions)(опції));
    public static Task СеріалізуватиАсинхронно<TValue>(Stream utf8Джсон, TValue значення, JsonTypeInfo<TValue> інформаціяПроТипДжсон, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.SerializeAsync<TValue>(utf8Джсон, значення, інформаціяПроТипДжсон, токенСкасування);
    public static void Серіалізувати<TValue>(Stream utf8Джсон, TValue значення, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Serialize<TValue>(utf8Джсон, значення, інформаціяПроТипДжсон);
    public static Task СеріалізуватиАсинхронно(Stream utf8Джсон, object значення, JsonTypeInfo інформаціяПроТипДжсон, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.SerializeAsync(utf8Джсон, значення, інформаціяПроТипДжсон, токенСкасування);
    public static void Серіалізувати(Stream utf8Джсон, object значення, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Serialize(utf8Джсон, значення, інформаціяПроТипДжсон);
    public static Task СеріалізуватиАсинхронно(Stream utf8Джсон, object значення, Type вхідТип, JsonSerializerContext контекст, CancellationToken токенСкасування = default) => System.Text.Json.JsonSerializer.SerializeAsync(utf8Джсон, значення, вхідТип, контекст, токенСкасування);
    public static void Серіалізувати(Stream utf8Джсон, object значення, Type вхідТип, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Serialize(utf8Джсон, значення, вхідТип, контекст);
    public static string Серіалізувати<TValue>(TValue значення, ДжсонПараметриСеріалізатора опції = null)
    {
        if (значення is ДжсонДокумент wrapper1) return System.Text.Json.JsonSerializer.Serialize<JsonDocument>((JsonDocument)(wrapper1), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) return System.Text.Json.JsonSerializer.Serialize<JsonSerializerOptions>((JsonSerializerOptions)(wrapper2), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонМасив wrapper3) return System.Text.Json.JsonSerializer.Serialize<JsonArray>((JsonArray)(wrapper3), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонОбєкт wrapper4) return System.Text.Json.JsonSerializer.Serialize<JsonObject>((JsonObject)(wrapper4), (JsonSerializerOptions)(опції));
        else if (значення is Utf8ДжсонПисач wrapper5) return System.Text.Json.JsonSerializer.Serialize<Utf8JsonWriter>((Utf8JsonWriter)(wrapper5), (JsonSerializerOptions)(опції));
        else return System.Text.Json.JsonSerializer.Serialize<TValue>(значення, (JsonSerializerOptions)(опції));
    }
    public static string Серіалізувати(object значення, Type вхідТип, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Serialize(значення, вхідТип, (JsonSerializerOptions)(опції));
    public static string Серіалізувати<TValue>(TValue значення, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Serialize<TValue>(значення, інформаціяПроТипДжсон);
    public static string Серіалізувати(object значення, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Serialize(значення, інформаціяПроТипДжсон);
    public static string Серіалізувати(object значення, Type вхідТип, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Serialize(значення, вхідТип, контекст);
    public static void Серіалізувати<TValue>(Utf8ДжсонПисач писач, TValue значення, ДжсонПараметриСеріалізатора опції = null)
    {
        if (значення is ДжсонДокумент wrapper1) System.Text.Json.JsonSerializer.Serialize<JsonDocument>((Utf8JsonWriter)(писач), (JsonDocument)(wrapper1), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) System.Text.Json.JsonSerializer.Serialize<JsonSerializerOptions>((Utf8JsonWriter)(писач), (JsonSerializerOptions)(wrapper2), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонМасив wrapper3) System.Text.Json.JsonSerializer.Serialize<JsonArray>((Utf8JsonWriter)(писач), (JsonArray)(wrapper3), (JsonSerializerOptions)(опції));
        else if (значення is ДжсонОбєкт wrapper4) System.Text.Json.JsonSerializer.Serialize<JsonObject>((Utf8JsonWriter)(писач), (JsonObject)(wrapper4), (JsonSerializerOptions)(опції));
        else if (значення is Utf8ДжсонПисач wrapper5) System.Text.Json.JsonSerializer.Serialize<Utf8JsonWriter>((Utf8JsonWriter)(писач), (Utf8JsonWriter)(wrapper5), (JsonSerializerOptions)(опції));
        else System.Text.Json.JsonSerializer.Serialize<TValue>((Utf8JsonWriter)(писач), значення, (JsonSerializerOptions)(опції));
    }
    public static void Серіалізувати(Utf8ДжсонПисач писач, object значення, Type вхідТип, ДжсонПараметриСеріалізатора опції = null) => System.Text.Json.JsonSerializer.Serialize((Utf8JsonWriter)(писач), значення, вхідТип, (JsonSerializerOptions)(опції));
    public static void Серіалізувати<TValue>(Utf8ДжсонПисач писач, TValue значення, JsonTypeInfo<TValue> інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Serialize<TValue>((Utf8JsonWriter)(писач), значення, інформаціяПроТипДжсон);
    public static void Серіалізувати(Utf8ДжсонПисач писач, object значення, JsonTypeInfo інформаціяПроТипДжсон) => System.Text.Json.JsonSerializer.Serialize((Utf8JsonWriter)(писач), значення, інформаціяПроТипДжсон);
    public static void Серіалізувати(Utf8ДжсонПисач писач, object значення, Type вхідТип, JsonSerializerContext контекст) => System.Text.Json.JsonSerializer.Serialize((Utf8JsonWriter)(писач), значення, вхідТип, контекст);
}
