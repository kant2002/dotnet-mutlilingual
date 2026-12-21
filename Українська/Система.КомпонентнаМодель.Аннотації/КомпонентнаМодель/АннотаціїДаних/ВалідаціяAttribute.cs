using System;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public abstract class ВалідаціяAttribute : ValidationAttribute
{
    public string ПовідомленняПроПомилку { get => base.ErrorMessage; set => base.ErrorMessage = value; }
    public string ІмяРесурсуПовідомленняПроПомилку { get => base.ErrorMessageResourceName; set => base.ErrorMessageResourceName = value; }
    public Type ТипРесурсуПовідомленняПроПомилку { get => base.ErrorMessageResourceType; set => base.ErrorMessageResourceType = value; }
    public bool ПотребуєКонтекстуВалідації => base.RequiresValidationContext;
    public virtual string ФорматуватиПовідомленняПроПомилку(string імя) => base.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
    public ValidationResult ОтриматиРезультатВалідації(object значення, ValidationContext контекстВалідації) => base.GetValidationResult(значення, контекстВалідації);
    public virtual bool ЄВалідним(object значення) => base.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
    public void Валідувати(object значення, ValidationContext контекстВалідації) => base.Validate(значення, контекстВалідації);
    public void Валідувати(object значення, string імя) => base.Validate(значення, імя);
}
