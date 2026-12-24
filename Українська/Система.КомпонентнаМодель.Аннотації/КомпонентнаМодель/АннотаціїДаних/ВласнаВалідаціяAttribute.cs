using System;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = true)]
public sealed class ВласнаВалідаціяAttribute : ValidationAttribute
{
    private readonly CustomValidationAttribute original;
    private ВласнаВалідаціяAttribute(CustomValidationAttribute original) : base() { this.original = original; }
    private CustomValidationAttribute Original
    {
        get
        {
            if (base.ErrorMessage != null && !object.Equals(this.original.ErrorMessage, base.ErrorMessage)) this.original.ErrorMessage = base.ErrorMessage;
            if (base.ErrorMessageResourceName != null && !object.Equals(this.original.ErrorMessageResourceName, base.ErrorMessageResourceName)) this.original.ErrorMessageResourceName = base.ErrorMessageResourceName;
            if (base.ErrorMessageResourceType != null && !object.Equals(this.original.ErrorMessageResourceType, base.ErrorMessageResourceType)) this.original.ErrorMessageResourceType = base.ErrorMessageResourceType;
            return this.original;
        }
    }
    public ВласнаВалідаціяAttribute(Type типВалідатора, string метод) : this(new CustomValidationAttribute(типВалідатора, метод)) { }
    public static implicit operator CustomValidationAttribute(ВласнаВалідаціяAttribute значення) => значення?.Original;
    public string Метод => this.Original.Method;
    public Type ТипВалідатора => this.Original.ValidatorType;
    public string ПовідомленняПроПомилку { get => base.ErrorMessage; set => base.ErrorMessage = value; }
    public string ІмяРесурсуПовідомленняПроПомилку { get => base.ErrorMessageResourceName; set => base.ErrorMessageResourceName = value; }
    public Type ТипРесурсуПовідомленняПроПомилку { get => base.ErrorMessageResourceType; set => base.ErrorMessageResourceType = value; }
    public override bool RequiresValidationContext { get => this.ПотребуєКонтекстуВалідації; }
    public bool ПотребуєКонтекстуВалідації => this.Original.RequiresValidationContext;
    public object ІдТипу => base.TypeId;
    public string ФорматуватиПовідомленняПроПомилку(string імя) => this.Original.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
    public ValidationResult ОтриматиРезультатВалідації(object значення, КонтекстВалідації контекстВалідації) => base.GetValidationResult(значення, (ValidationContext)(контекстВалідації));
    public bool ЄВалідним(object значення) => this.Original.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
    public void Валідувати(object значення, КонтекстВалідації контекстВалідації) => base.Validate(значення, (ValidationContext)(контекстВалідації));
    public void Валідувати(object значення, string імя) => base.Validate(значення, імя);
    public bool Дорівнює(object обєкт) => base.Equals(обєкт);
    public override bool Equals(object obj) => this.Дорівнює(obj);
    public int ОтриматиХешКод() => base.GetHashCode();
    public override int GetHashCode() => this.ОтриматиХешКод();
    public bool ЄАтрибутомЗаЗамовчуванням() => base.IsDefaultAttribute();
    public override bool IsDefaultAttribute() => this.ЄАтрибутомЗаЗамовчуванням();
    public bool Відповідає(object обєкт) => base.Match(обєкт);
    public override bool Match(object obj) => this.Відповідає(obj);
    protected override ValidationResult IsValid(object value, ValidationContext validationContext) => this.Original.GetValidationResult(value, validationContext);
}
