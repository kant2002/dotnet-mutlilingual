using System;
using System.Text.Json.Serialization;

namespace Система.Текст.Джсон.Серіалізація;

public class ДжсонКонвертерAttribute : JsonConverterAttribute
{
    public ДжсонКонвертерAttribute(Type типКонвертера) : base(типКонвертера) { }
    public Type ТипКонвертера => base.ConverterType;
    public object ІдТипу => base.TypeId;
    public virtual JsonConverter СтворитиКонвертер(Type типДляПеретворення) => base.CreateConverter(типДляПеретворення);
    public override JsonConverter CreateConverter(Type typeToConvert) => this.СтворитиКонвертер(typeToConvert);
    public virtual bool Дорівнює(object обєкт) => base.Equals(обєкт);
    public override bool Equals(object obj) => this.Дорівнює(obj);
    public virtual int ОтриматиХешКод() => base.GetHashCode();
    public override int GetHashCode() => this.ОтриматиХешКод();
    public virtual bool ЄАтрибутомЗаЗамовчуванням() => base.IsDefaultAttribute();
    public override bool IsDefaultAttribute() => this.ЄАтрибутомЗаЗамовчуванням();
    public virtual bool Відповідає(object обєкт) => base.Match(обєкт);
    public override bool Match(object obj) => this.Відповідає(obj);
}
