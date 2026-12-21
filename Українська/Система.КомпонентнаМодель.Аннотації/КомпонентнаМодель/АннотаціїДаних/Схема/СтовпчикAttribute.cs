using System.ComponentModel.DataAnnotations.Schema;

namespace Система.КомпонентнаМодель.АннотаціїДаних.Схема;

public class СтовпчикAttribute : ColumnAttribute
{
    public СтовпчикAttribute() : base() { }
    public СтовпчикAttribute(string імя) : base(імя) { }
    public string Імя => base.Name;
    public int Послідовність { get => base.Order; set => base.Order = value; }
    public string НазваТипу { get => base.TypeName; set => base.TypeName = value; }
}
