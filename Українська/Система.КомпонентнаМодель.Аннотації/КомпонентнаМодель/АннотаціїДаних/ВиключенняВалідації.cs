using System;
using System.ComponentModel.DataAnnotations;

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
}
