using System;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Система.Текст.Джсон.Серіалізація;

namespace Система.Текст.Джсон;

public sealed class ДжсонПараметриСеріалізатора
{
    private readonly JsonSerializerOptions original;
    private ДжсонПараметриСеріалізатора(JsonSerializerOptions original) { this.original = original; }
    public ДжсонПараметриСеріалізатора() : this(new JsonSerializerOptions()) { }
    public ДжсонПараметриСеріалізатора(ДжсонПараметриСеріалізатора опції) : this(new JsonSerializerOptions((JsonSerializerOptions)(опції))) { }
    public ДжсонПараметриСеріалізатора(ДжсонСтандартніЗначенняСеріалізатора стандартніЗначення) : this(new JsonSerializerOptions((JsonSerializerDefaults)(int)(стандартніЗначення))) { }
    public static implicit operator ДжсонПараметриСеріалізатора(JsonSerializerOptions значення) => значення is null ? null : new ДжсонПараметриСеріалізатора(значення);
    public static implicit operator JsonSerializerOptions(ДжсонПараметриСеріалізатора значення) => значення?.original;
    public IList<JsonConverter> Конвертери => this.original.Converters;
    public static ДжсонПараметриСеріалізатора Стандартний => (ДжсонПараметриСеріалізатора)(System.Text.Json.JsonSerializerOptions.Default);
    public IJsonTypeInfoResolver РозвязувачІнформаціїПроТип { get => this.original.TypeInfoResolver; set => this.original.TypeInfoResolver = value; }
    public IList<IJsonTypeInfoResolver> ЛанцюжокРозвязувачівІнформаціїПроТип => this.original.TypeInfoResolverChain;
    public bool ДозволитиКінцевіКоми { get => this.original.AllowTrailingCommas; set => this.original.AllowTrailingCommas = value; }
    public int СтандартнийРозмірБуфера { get => this.original.DefaultBufferSize; set => this.original.DefaultBufferSize = value; }
    public JavaScriptEncoder Кодувальник { get => this.original.Encoder; set => this.original.Encoder = value; }
    public JsonNamingPolicy ПолітикаКлючівСловника { get => this.original.DictionaryKeyPolicy; set => this.original.DictionaryKeyPolicy = value; }
    public ДжсонУмоваІгнорування СтандартнаУмоваІгнорування { get => (ДжсонУмоваІгнорування)(int)(this.original.DefaultIgnoreCondition); set => this.original.DefaultIgnoreCondition = (JsonIgnoreCondition)(int)(value); }
    public ДжсонОбробкаЧисел ОбробкаЧисел { get => (ДжсонОбробкаЧисел)(int)(this.original.NumberHandling); set => this.original.NumberHandling = (JsonNumberHandling)(int)(value); }
    public ДжсонОбробкаСтворенняОбєкта БажанаОбробкаСтворенняОбєкта { get => (ДжсонОбробкаСтворенняОбєкта)(int)(this.original.PreferredObjectCreationHandling); set => this.original.PreferredObjectCreationHandling = (JsonObjectCreationHandling)(int)(value); }
    public bool ІгноруватиВластивостіТількиДляЧитання { get => this.original.IgnoreReadOnlyProperties; set => this.original.IgnoreReadOnlyProperties = value; }
    public bool ІгноруватиПоляТількиДляЧитання { get => this.original.IgnoreReadOnlyFields; set => this.original.IgnoreReadOnlyFields = value; }
    public bool ВключатиПоля { get => this.original.IncludeFields; set => this.original.IncludeFields = value; }
    public int МаксимальнаГлибина { get => this.original.MaxDepth; set => this.original.MaxDepth = value; }
    public JsonNamingPolicy ПолітикаІменуванняВластивостей { get => this.original.PropertyNamingPolicy; set => this.original.PropertyNamingPolicy = value; }
    public bool ІмяВластивостіБезУрахуванняРегістру { get => this.original.PropertyNameCaseInsensitive; set => this.original.PropertyNameCaseInsensitive = value; }
    public ДжсонОбробкаКоментарів ОбробкаКоментарівПриЧитанні { get => (ДжсонОбробкаКоментарів)(byte)(this.original.ReadCommentHandling); set => this.original.ReadCommentHandling = (JsonCommentHandling)(byte)(value); }
    public ДжсонОбробкаНевідомогоТипу ОбробкаНевідомогоТипу { get => (ДжсонОбробкаНевідомогоТипу)(int)(this.original.UnknownTypeHandling); set => this.original.UnknownTypeHandling = (JsonUnknownTypeHandling)(int)(value); }
    public ДжсонОбробкаНезіставленихЧленів ОбробкаНезіставленихЧленів { get => (ДжсонОбробкаНезіставленихЧленів)(int)(this.original.UnmappedMemberHandling); set => this.original.UnmappedMemberHandling = (JsonUnmappedMemberHandling)(int)(value); }
    public bool НаписатиЗВідступами { get => this.original.WriteIndented; set => this.original.WriteIndented = value; }
    public ReferenceHandler ОбробникПосилань { get => this.original.ReferenceHandler; set => this.original.ReferenceHandler = value; }
    public bool ТількиДляЧитання => this.original.IsReadOnly;
    public JsonTypeInfo ОтриматиІнформаціюПроТип(Type тип) => this.original.GetTypeInfo(тип);
    public bool СпробуватиОтриматиІнформаціюПроТип(Type тип, out JsonTypeInfo інформаціяПроТип) => this.original.TryGetTypeInfo(тип, out інформаціяПроТип);
    public JsonConverter ОтриматиКонвертер(Type типДляПеретворення) => this.original.GetConverter(типДляПеретворення);
    public void ЗробитиТількиДляЧитання() => this.original.MakeReadOnly();
    public void ЗробитиТількиДляЧитання(bool заповнитиВідсутнійРозвязувач) => this.original.MakeReadOnly(заповнитиВідсутнійРозвязувач);
    public override bool Equals(object обєкт) => this.original.Equals(обєкт is ДжсонПараметриСеріалізатора wrapper ? wrapper.original : обєкт);
    public override int GetHashCode() => this.original.GetHashCode();
    public override string ToString() => this.original.ToString();
}
