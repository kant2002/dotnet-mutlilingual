using System.ComponentModel.DataAnnotations.Schema;

namespace Система.КомпонентнаМодель.АннотаціїДаних.Схема;

public class ЗовнішнійКлючAttribute : ForeignKeyAttribute
{
    public ЗовнішнійКлючAttribute(string імя) : base(імя) { }
    public string Імя => base.Name;
}
