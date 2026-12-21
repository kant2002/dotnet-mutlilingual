using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ВиключенняВалідації : ValidationException
{
    public ВиключенняВалідації() : base() { }
    public ВиключенняВалідації(ValidationResult результатВалідації, ValidationAttribute атрибутЩоВалідує, object значення) : base(результатВалідації, атрибутЩоВалідує, значення) { }
    public ВиключенняВалідації(string повідомлення) : base(повідомлення) { }
    public ВиключенняВалідації(string повідомленняПроПомилку, ValidationAttribute атрибутЩоВалідує, object значення) : base(повідомленняПроПомилку, атрибутЩоВалідує, значення) { }
    public ВиключенняВалідації(string повідомлення, Exception внутрішнєВиключення) : base(повідомлення, внутрішнєВиключення) { }
    public ValidationAttribute АтрибутВалідації => base.ValidationAttribute;
    public ValidationResult РезультатВалідації => base.ValidationResult;
    public object Значення => base.Value;
    public IDictionary Дані => base.Data;
    public string ПосиланняНаДовідку { get => base.HelpLink; set => base.HelpLink = value; }
    public Exception ВнутрішнєВиключення => base.InnerException;
    public string Повідомлення => base.Message;
    public string Джерело { get => base.Source; set => base.Source = value; }
    public string ТрасіровкаСтека => base.StackTrace;
    public MethodBase ЦільовийМетод => base.TargetSite;
    public virtual Exception ОтриматиБазовеВиключення() => base.GetBaseException();
    public override Exception GetBaseException() => this.ОтриматиБазовеВиключення();
    public Type ОтриматиТип() => base.GetType();
    public virtual string ВРядок() => base.ToString();
    public override string ToString() => this.ВРядок();
}
