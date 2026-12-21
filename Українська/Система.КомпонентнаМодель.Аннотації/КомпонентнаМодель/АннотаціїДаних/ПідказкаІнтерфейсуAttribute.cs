using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ПідказкаІнтерфейсуAttribute : UIHintAttribute
{
    public ПідказкаІнтерфейсуAttribute(string підказкаІнтерфейсу) : base(підказкаІнтерфейсу) { }
    public ПідказкаІнтерфейсуAttribute(string підказкаІнтерфейсу, string рівеньПредставлення) : base(підказкаІнтерфейсу, рівеньПредставлення) { }
    public ПідказкаІнтерфейсуAttribute(string підказкаІнтерфейсу, string рівеньПредставлення, params object[] параметриЕлементаКерування) : base(підказкаІнтерфейсу, рівеньПредставлення, параметриЕлементаКерування) { }
    public IDictionary<string, object> ПараметриЕлементаКерування => base.ControlParameters;
    public string РівеньПредставлення => base.PresentationLayer;
    public string ПідказкаІнтерфейсу => base.UIHint;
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
