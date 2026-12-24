using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public interface ІОбєктЩоВалідується : IValidatableObject
{
    IEnumerable<ValidationResult> Валідувати(КонтекстВалідації контекстВалідації);

#if NETCOREAPP3_0_OR_GREATER
    IEnumerable<ValidationResult> IValidatableObject.Validate(ValidationContext validationContext) => this.Валідувати((КонтекстВалідації)(validationContext));
#endif
}
