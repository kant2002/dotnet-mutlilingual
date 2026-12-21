using System.ComponentModel.DataAnnotations.Schema;

namespace Система.КомпонентнаМодель.АннотаціїДаних.Схема;

public class ІнвертованаВластивістьAttribute : InversePropertyAttribute
{
    public ІнвертованаВластивістьAttribute(string властивість) : base(властивість) { }
    public string Властивість => base.Property;
}
