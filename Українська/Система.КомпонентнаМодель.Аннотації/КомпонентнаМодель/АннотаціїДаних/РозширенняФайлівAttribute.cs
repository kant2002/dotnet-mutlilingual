using System;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class РозширенняФайлівAttribute : DataTypeAttribute
{
    private readonly FileExtensionsAttribute original;
    private РозширенняФайлівAttribute(FileExtensionsAttribute original) : base(original.DataType) { this.original = original; }
    private FileExtensionsAttribute Original
    {
        get
        {
            if (base.ErrorMessage != null && !object.Equals(this.original.ErrorMessage, base.ErrorMessage)) this.original.ErrorMessage = base.ErrorMessage;
            if (base.ErrorMessageResourceName != null && !object.Equals(this.original.ErrorMessageResourceName, base.ErrorMessageResourceName)) this.original.ErrorMessageResourceName = base.ErrorMessageResourceName;
            if (base.ErrorMessageResourceType != null && !object.Equals(this.original.ErrorMessageResourceType, base.ErrorMessageResourceType)) this.original.ErrorMessageResourceType = base.ErrorMessageResourceType;
            return this.original;
        }
    }
    public РозширенняФайлівAttribute() : this(new FileExtensionsAttribute()) { }
    public static implicit operator FileExtensionsAttribute(РозширенняФайлівAttribute значення) => значення?.Original;
    public string Розширення { get => this.Original.Extensions; set => this.Original.Extensions = value; }
    public string ВласнийТипДаних => this.Original.CustomDataType;
    public ТипДаних ТипДаних => (ТипДаних)(int)(this.Original.DataType);
    public DisplayFormatAttribute ФорматВідображення => this.Original.DisplayFormat;
    public string ПовідомленняПроПомилку { get => base.ErrorMessage; set => base.ErrorMessage = value; }
    public string ІмяРесурсуПовідомленняПроПомилку { get => base.ErrorMessageResourceName; set => base.ErrorMessageResourceName = value; }
    public Type ТипРесурсуПовідомленняПроПомилку { get => base.ErrorMessageResourceType; set => base.ErrorMessageResourceType = value; }
    public override bool RequiresValidationContext { get => this.ПотребуєКонтекстуВалідації; }
    public bool ПотребуєКонтекстуВалідації => this.Original.RequiresValidationContext;
    public object ІдТипу => base.TypeId;
    public string ФорматуватиПовідомленняПроПомилку(string імя) => this.Original.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
    public bool ЄВалідним(object значення) => this.Original.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
    public string ОтриматиІмяТипуДаних() => this.Original.GetDataTypeName();
    public override string GetDataTypeName() => this.ОтриматиІмяТипуДаних();
    public ValidationResult ОтриматиРезультатВалідації(object значення, КонтекстВалідації контекстВалідації) => base.GetValidationResult(значення, (ValidationContext)(контекстВалідації));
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
