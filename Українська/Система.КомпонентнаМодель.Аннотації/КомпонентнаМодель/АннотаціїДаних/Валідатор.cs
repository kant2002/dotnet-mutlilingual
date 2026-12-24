using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public static class Валідатор
{
    public static bool СпробуватиВалідувати(object екземпляр, КонтекстВалідації контекстВалідації, ICollection<ValidationResult> результатиВалідації) => System.ComponentModel.DataAnnotations.Validator.TryValidateObject(екземпляр, (ValidationContext)(контекстВалідації), результатиВалідації);
    public static bool СпробуватиВалідувати(object екземпляр, КонтекстВалідації контекстВалідації, ICollection<ValidationResult> результатиВалідації, bool валідуватиВсіВластивості) => System.ComponentModel.DataAnnotations.Validator.TryValidateObject(екземпляр, (ValidationContext)(контекстВалідації), результатиВалідації, валідуватиВсіВластивості);
    public static bool СпробуватиВалідуватиВластивість(object значення, КонтекстВалідації контекстВалідації, ICollection<ValidationResult> результатиВалідації) => System.ComponentModel.DataAnnotations.Validator.TryValidateProperty(значення, (ValidationContext)(контекстВалідації), результатиВалідації);
    public static bool СпробуватиВалідуватиЗначення(object значення, КонтекстВалідації контекстВалідації, ICollection<ValidationResult> результатиВалідації, IEnumerable<ValidationAttribute> атрибутиВалідації) => System.ComponentModel.DataAnnotations.Validator.TryValidateValue(значення, (ValidationContext)(контекстВалідації), результатиВалідації, атрибутиВалідації);
    public static void Валідувати(object екземпляр, КонтекстВалідації контекстВалідації) => System.ComponentModel.DataAnnotations.Validator.ValidateObject(екземпляр, (ValidationContext)(контекстВалідації));
    public static void Валідувати(object екземпляр, КонтекстВалідації контекстВалідації, bool валідуватиВсіВластивості) => System.ComponentModel.DataAnnotations.Validator.ValidateObject(екземпляр, (ValidationContext)(контекстВалідації), валідуватиВсіВластивості);
    public static void ВалідуватиВластивість(object значення, КонтекстВалідації контекстВалідації) => System.ComponentModel.DataAnnotations.Validator.ValidateProperty(значення, (ValidationContext)(контекстВалідації));
    public static void ВалідуватиЗначення(object значення, КонтекстВалідації контекстВалідації, IEnumerable<ValidationAttribute> атрибутиВалідації) => System.ComponentModel.DataAnnotations.Validator.ValidateValue(значення, (ValidationContext)(контекстВалідації), атрибутиВалідації);
}
