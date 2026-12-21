using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public static class Валідатор
{
    public static bool СпробуватиВалідувати(object екземпляр, ValidationContext контекстВалідації, ICollection<ValidationResult> результатиВалідації) => System.ComponentModel.DataAnnotations.Validator.TryValidateObject(екземпляр, контекстВалідації, результатиВалідації);
    public static bool СпробуватиВалідувати(object екземпляр, ValidationContext контекстВалідації, ICollection<ValidationResult> результатиВалідації, bool валідуватиВсіВластивості) => System.ComponentModel.DataAnnotations.Validator.TryValidateObject(екземпляр, контекстВалідації, результатиВалідації, валідуватиВсіВластивості);
    public static bool СпробуватиВалідуватиВластивість(object значення, ValidationContext контекстВалідації, ICollection<ValidationResult> результатиВалідації) => System.ComponentModel.DataAnnotations.Validator.TryValidateProperty(значення, контекстВалідації, результатиВалідації);
    public static bool СпробуватиВалідуватиЗначення(object значення, ValidationContext контекстВалідації, ICollection<ValidationResult> результатиВалідації, IEnumerable<ValidationAttribute> атрибутиВалідації) => System.ComponentModel.DataAnnotations.Validator.TryValidateValue(значення, контекстВалідації, результатиВалідації, атрибутиВалідації);
    public static void Валідувати(object екземпляр, ValidationContext контекстВалідації) => System.ComponentModel.DataAnnotations.Validator.ValidateObject(екземпляр, контекстВалідації);
    public static void Валідувати(object екземпляр, ValidationContext контекстВалідації, bool валідуватиВсіВластивості) => System.ComponentModel.DataAnnotations.Validator.ValidateObject(екземпляр, контекстВалідації, валідуватиВсіВластивості);
    public static void ВалідуватиВластивість(object значення, ValidationContext контекстВалідації) => System.ComponentModel.DataAnnotations.Validator.ValidateProperty(значення, контекстВалідації);
    public static void ВалідуватиЗначення(object значення, ValidationContext контекстВалідації, IEnumerable<ValidationAttribute> атрибутиВалідації) => System.ComponentModel.DataAnnotations.Validator.ValidateValue(значення, контекстВалідації, атрибутиВалідації);
}
