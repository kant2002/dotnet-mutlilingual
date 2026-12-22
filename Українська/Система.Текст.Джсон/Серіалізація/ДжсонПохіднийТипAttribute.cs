using System;
using System.Text.Json.Serialization;

namespace Система.Текст.Джсон.Серіалізація;

public class ДжсонПохіднийТипAttribute : JsonDerivedTypeAttribute
{
    public ДжсонПохіднийТипAttribute(Type похіднийТип) : base(похіднийТип) { }
    public ДжсонПохіднийТипAttribute(Type похіднийТип, string дискримінаторТипу) : base(похіднийТип, дискримінаторТипу) { }
    public ДжсонПохіднийТипAttribute(Type похіднийТип, int дискримінаторТипу) : base(похіднийТип, дискримінаторТипу) { }
    public Type ПохіднийТип => base.DerivedType;
    public object ДискримінаторТипу => base.TypeDiscriminator;
    public object ІдТипу => base.TypeId;
    public virtual bool Дорівнює(object обєкт) => base.Equals(обєкт);
    public override bool Equals(object obj) => this.Дорівнює(obj);
    public virtual int ОтриматиХешКод() => base.GetHashCode();
    public override int GetHashCode() => this.ОтриматиХешКод();
    public virtual bool ЄАтрибутомЗаЗамовчуванням() => base.IsDefaultAttribute();
    public override bool IsDefaultAttribute() => this.ЄАтрибутомЗаЗамовчуванням();
    public virtual bool Відповідає(object обєкт) => base.Match(обєкт);
    public override bool Match(object obj) => this.Відповідає(obj);
}
