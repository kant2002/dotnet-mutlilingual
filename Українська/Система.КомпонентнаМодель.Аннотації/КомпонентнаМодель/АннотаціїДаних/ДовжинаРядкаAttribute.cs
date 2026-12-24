using System;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ДовжинаРядкаAttribute : StringLengthAttribute
{
    public ДовжинаРядкаAttribute(int максимальнаДовжина) : base(максимальнаДовжина) { }
    public int МаксимальнаДовжина => base.MaximumLength;
    public int МінімальнаДовжина { get => base.MinimumLength; set => base.MinimumLength = value; }
    public string ПовідомленняПроПомилку { get => base.ErrorMessage; set => base.ErrorMessage = value; }
    public string ІмяРесурсуПовідомленняПроПомилку { get => base.ErrorMessageResourceName; set => base.ErrorMessageResourceName = value; }
    public Type ТипРесурсуПовідомленняПроПомилку { get => base.ErrorMessageResourceType; set => base.ErrorMessageResourceType = value; }
    public bool ПотребуєКонтекстуВалідації => base.RequiresValidationContext;
    public object ІдТипу => base.TypeId;
    public virtual string ФорматуватиПовідомленняПроПомилку(string імя) => base.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
    public virtual bool ЄВалідним(object значення) => base.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
    public ValidationResult ОтриматиРезультатВалідації(object значення, КонтекстВалідації контекстВалідації) => base.GetValidationResult(значення, (ValidationContext)(контекстВалідації));
    public void Валідувати(object значення, КонтекстВалідації контекстВалідації) => base.Validate(значення, (ValidationContext)(контекстВалідації));
    public void Валідувати(object значення, string імя) => base.Validate(значення, імя);
    public virtual bool Дорівнює(object обєкт) => base.Equals(обєкт);
    public override bool Equals(object obj) => this.Дорівнює(obj);
    public virtual int ОтриматиХешКод() => base.GetHashCode();
    public override int GetHashCode() => this.ОтриматиХешКод();
    public virtual bool ЄАтрибутомЗаЗамовчуванням() => base.IsDefaultAttribute();
    public override bool IsDefaultAttribute() => this.ЄАтрибутомЗаЗамовчуванням();
    public virtual bool Відповідає(object обєкт) => base.Match(обєкт);
    public override bool Match(object obj) => this.Відповідає(obj);
}
