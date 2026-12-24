using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using Система.Текст.Джсон;

namespace Система.Текст.Джсон.Вузли;

public sealed class ДжсонМасив : IList<JsonNode>, ICollection<JsonNode>, IEnumerable<JsonNode>, IEnumerable
{
    private readonly JsonArray original;
    private ДжсонМасив(JsonArray original) { this.original = original; }
    public ДжсонМасив(Nullable<JsonNodeOptions> опції = null) : this(new JsonArray(опції)) { }
    public ДжсонМасив(JsonNodeOptions опції, params JsonNode[] елементи) : this(new JsonArray(опції, елементи)) { }
    public ДжсонМасив(params JsonNode[] елементи) : this(new JsonArray(елементи)) { }
    public static implicit operator ДжсонМасив(JsonArray значення) => значення is null ? null : new ДжсонМасив(значення);
    public static implicit operator JsonArray(ДжсонМасив значення) => значення?.original;
    public JsonNode this[int індекс] { get => this.original[індекс]; set => this.original[індекс] = value; }
    public JsonNode this[string імяВластивості] { get => this.original[імяВластивості]; set => this.original[імяВластивості] = value; }
    public int Кількість => this.original.Count;
    public Nullable<JsonNodeOptions> Опції => this.original.Options;
    public JsonNode Батько => this.original.Parent;
    public JsonNode Корінь => this.original.Root;
    public IEnumerable<T> ОтриматиВсіЗначення<T>() => this.original.GetValues<T>();
    public static ДжсонМасив Створити(JsonElement елемент, Nullable<JsonNodeOptions> опції = null) => (ДжсонМасив)(System.Text.Json.Nodes.JsonArray.Create(елемент, опції));
    public void Додати<T>(T значення)
    {
        if (значення is ДжсонДокумент wrapper1) this.original.Add<JsonDocument>((JsonDocument)(wrapper1));
        else if (значення is ДжсонПараметриСеріалізатора wrapper2) this.original.Add<JsonSerializerOptions>((JsonSerializerOptions)(wrapper2));
        else if (значення is ДжсонМасив wrapper3) this.original.Add<JsonArray>((JsonArray)(wrapper3));
        else if (значення is ДжсонОбєкт wrapper4) this.original.Add<JsonObject>((JsonObject)(wrapper4));
        else if (значення is Utf8ДжсонПисач wrapper5) this.original.Add<Utf8JsonWriter>((Utf8JsonWriter)(wrapper5));
        else this.original.Add<T>(значення);
    }
    public void НаписатиДо(Utf8ДжсонПисач писач, ДжсонПараметриСеріалізатора опції = null) => this.original.WriteTo((Utf8JsonWriter)(писач), (JsonSerializerOptions)(опції));
    public void Додати(JsonNode елемент) => this.original.Add(елемент);
    public void Очистити() => this.original.Clear();
    public bool Містить(JsonNode елемент) => this.original.Contains(елемент);
    public int ЗнайтиІндекс(JsonNode елемент) => this.original.IndexOf(елемент);
    public void Вставити(int індекс, JsonNode елемент) => this.original.Insert(індекс, елемент);
    public bool Вилучити(JsonNode елемент) => this.original.Remove(елемент);
    public void ВилучитиЗаІндексом(int індекс) => this.original.RemoveAt(індекс);
    public IEnumerator<JsonNode> ОтриматиПеречислювач() => this.original.GetEnumerator();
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
    public override bool Equals(object обєкт) => this.original.Equals(обєкт is ДжсонМасив wrapper ? wrapper.original : обєкт);
    public override int GetHashCode() => this.original.GetHashCode();
    public override string ToString() => this.original.ToString();
    JsonNode IList<JsonNode>.this[int index] { get => ((IList<JsonNode>)this.original)[index]; set => ((IList<JsonNode>)this.original)[index] = value; }
    int IList<JsonNode>.IndexOf(JsonNode item) => ((IList<JsonNode>)this.original).IndexOf(item);
    void IList<JsonNode>.Insert(int index, JsonNode item) => ((IList<JsonNode>)this.original).Insert(index, item);
    void IList<JsonNode>.RemoveAt(int index) => ((IList<JsonNode>)this.original).RemoveAt(index);
    int ICollection<JsonNode>.Count { get => ((ICollection<JsonNode>)this.original).Count; }
    bool ICollection<JsonNode>.IsReadOnly { get => ((ICollection<JsonNode>)this.original).IsReadOnly; }
    void ICollection<JsonNode>.Add(JsonNode item) => ((ICollection<JsonNode>)this.original).Add(item);
    void ICollection<JsonNode>.Clear() => ((ICollection<JsonNode>)this.original).Clear();
    bool ICollection<JsonNode>.Contains(JsonNode item) => ((ICollection<JsonNode>)this.original).Contains(item);
    void ICollection<JsonNode>.CopyTo(JsonNode[] array, int arrayIndex) => ((ICollection<JsonNode>)this.original).CopyTo(array, arrayIndex);
    bool ICollection<JsonNode>.Remove(JsonNode item) => ((ICollection<JsonNode>)this.original).Remove(item);
    IEnumerator<JsonNode> IEnumerable<JsonNode>.GetEnumerator() => ((IEnumerable<JsonNode>)this.original).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)this.original).GetEnumerator();
}
