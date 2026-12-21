using System.ComponentModel.DataAnnotations.Schema;

namespace Система.КомпонентнаМодель.АннотаціїДаних.Схема;

public class ТаблицяAttribute : TableAttribute
{
    public ТаблицяAttribute(string імя) : base(імя) { }
    public string Імя => base.Name;
    public string Схема { get => base.Schema; set => base.Schema = value; }
}
