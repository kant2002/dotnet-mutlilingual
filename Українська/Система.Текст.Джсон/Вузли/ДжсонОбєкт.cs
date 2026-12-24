using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using Система.Текст.Джсон;

namespace Система.Текст.Джсон.Вузли;

public sealed class ДжсонОбєкт : IDictionary<string, JsonNode>, ICollection<KeyValuePair<string, JsonNode>>, IEnumerable<KeyValuePair<string, JsonNode>>, IEnumerable
{
    private readonly JsonObject original;
    private ДжсонОбєкт(JsonObject original) { this.original = original; }
    public ДжсонОбєкт(Nullable<JsonNodeOptions> опції = null) : this(new JsonObject(опції)) { }
    public ДжсонОбєкт(IEnumerable<KeyValuePair<string, JsonNode>> властивості, Nullable<JsonNodeOptions> опції = null) : this(new JsonObject(властивості, опції)) { }
    public static implicit operator ДжсонОбєкт(JsonObject значення) => значення is null ? null : new ДжсонОбєкт(значення);
    public static implicit operator JsonObject(ДжсонОбєкт значення) => значення?.original;
    public JsonNode this[int індекс] { get => this.original[індекс]; set => this.original[індекс] = value; }
    public JsonNode this[string імяВластивості] { get => this.original[імяВластивості]; set => this.original[імяВластивості] = value; }
    public int Кількість => this.original.Count;
    public Nullable<JsonNodeOptions> Опції => this.original.Options;
    public JsonNode Батько => this.original.Parent;
    public JsonNode Корінь => this.original.Root;
    public static ДжсонОбєкт Створити(JsonElement елемент, Nullable<JsonNodeOptions> опції = null) => (ДжсонОбєкт)(System.Text.Json.Nodes.JsonObject.Create(елемент, опції));
    public bool СпробуватиОтриматиЗначенняВластивості(string імяВластивості, out JsonNode джсонВузол) => this.original.TryGetPropertyValue(імяВластивості, out джсонВузол);
    public void НаписатиДо(Utf8ДжсонПисач писач, ДжсонПараметриСеріалізатора опції = null) => this.original.WriteTo((Utf8JsonWriter)(писач), (JsonSerializerOptions)(опції));
    public void Додати(string імяВластивості, JsonNode значення) => this.original.Add(імяВластивості, значення);
    public void Додати(KeyValuePair<string, JsonNode> властивість) => this.original.Add(властивість);
    public void Очистити() => this.original.Clear();
    public bool МіститьКлюч(string імяВластивості) => this.original.ContainsKey(імяВластивості);
    public bool Вилучити(string імяВластивості) => this.original.Remove(імяВластивості);
    public IEnumerator<KeyValuePair<string, JsonNode>> ОтриматиПеречислювач() => this.original.GetEnumerator();
    public ДжсонМасив ЯкМасив() => (ДжсонМасив)(this.original.AsArray());
    public ДжсонОбєкт ЯкОбєкт() => (ДжсонОбєкт)(this.original.AsObject());
    public JsonValue ЯкЗначення() => this.original.AsValue();
    public string ОтриматиШлях() => this.original.GetPath();
    public T ОтриматиЗначення<T>() => this.original.GetValue<T>();
    public JsonNode ГлибокоКлонувати() => this.original.DeepClone();
    public ДжсонВидЗначення ОтриматиВидЗначення() => (ДжсонВидЗначення)(byte)(this.original.GetValueKind());
    public string ОтриматиІмяВластивості() => this.original.GetPropertyName();
    public int ОтриматиІндексЕлемента() => this.original.GetElementIndex();
    public void ЗамінитиНа<T>(T значення)
    {
        if (значення is ДжсонДокумент wrapper1) this.original.ReplaceWith<JsonDocument>((JsonDocument)(wrapper1));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) this.original.ReplaceWith<JsonSerializerOptions>((JsonSerializerOptions)(wrapper2));
        else if (значення is ДжсонМасив wrapper3) this.original.ReplaceWith<JsonArray>((JsonArray)(wrapper3));
        else if (значення is ДжсонОбєкт wrapper4) this.original.ReplaceWith<JsonObject>((JsonObject)(wrapper4));
        else if (значення is Utf8ДжсонПисач wrapper5) this.original.ReplaceWith<Utf8JsonWriter>((Utf8JsonWriter)(wrapper5));
        else this.original.ReplaceWith<T>(значення);
    }
    public string ВДжсонРядок(ДжсонПараметриСеріалізатора опції = null) => this.original.ToJsonString((JsonSerializerOptions)(опції));
    public string ВРядок() => this.ToString();
    public override bool Equals(object обєкт) => this.original.Equals(обєкт is ДжсонОбєкт wrapper ? wrapper.original : обєкт);
    public override int GetHashCode() => this.original.GetHashCode();
    public override string ToString() => this.original.ToString();
    JsonNode IDictionary<string, JsonNode>.this[string key] { get => ((IDictionary<string, JsonNode>)this.original)[key]; set => ((IDictionary<string, JsonNode>)this.original)[key] = value; }
    ICollection<string> IDictionary<string, JsonNode>.Keys { get => ((IDictionary<string, JsonNode>)this.original).Keys; }
    ICollection<JsonNode> IDictionary<string, JsonNode>.Values { get => ((IDictionary<string, JsonNode>)this.original).Values; }
    void IDictionary<string, JsonNode>.Add(string key, JsonNode value) => ((IDictionary<string, JsonNode>)this.original).Add(key, value);
    bool IDictionary<string, JsonNode>.ContainsKey(string key) => ((IDictionary<string, JsonNode>)this.original).ContainsKey(key);
    bool IDictionary<string, JsonNode>.Remove(string key) => ((IDictionary<string, JsonNode>)this.original).Remove(key);
    bool IDictionary<string, JsonNode>.TryGetValue(string key, out JsonNode value) => ((IDictionary<string, JsonNode>)this.original).TryGetValue(key, out value);
    int ICollection<KeyValuePair<string, JsonNode>>.Count { get => ((ICollection<KeyValuePair<string, JsonNode>>)this.original).Count; }
    bool ICollection<KeyValuePair<string, JsonNode>>.IsReadOnly { get => ((ICollection<KeyValuePair<string, JsonNode>>)this.original).IsReadOnly; }
    void ICollection<KeyValuePair<string, JsonNode>>.Add(KeyValuePair<string, JsonNode> item) => ((ICollection<KeyValuePair<string, JsonNode>>)this.original).Add(item);
    void ICollection<KeyValuePair<string, JsonNode>>.Clear() => ((ICollection<KeyValuePair<string, JsonNode>>)this.original).Clear();
    bool ICollection<KeyValuePair<string, JsonNode>>.Contains(KeyValuePair<string, JsonNode> item) => ((ICollection<KeyValuePair<string, JsonNode>>)this.original).Contains(item);
    void ICollection<KeyValuePair<string, JsonNode>>.CopyTo(KeyValuePair<string, JsonNode>[] array, int arrayIndex) => ((ICollection<KeyValuePair<string, JsonNode>>)this.original).CopyTo(array, arrayIndex);
    bool ICollection<KeyValuePair<string, JsonNode>>.Remove(KeyValuePair<string, JsonNode> item) => ((ICollection<KeyValuePair<string, JsonNode>>)this.original).Remove(item);
    IEnumerator<KeyValuePair<string, JsonNode>> IEnumerable<KeyValuePair<string, JsonNode>>.GetEnumerator() => ((IEnumerable<KeyValuePair<string, JsonNode>>)this.original).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)this.original).GetEnumerator();
}
