using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ДовжинаРядкаAttribute : StringLengthAttribute
{
    public ДовжинаРядкаAttribute(int максимальнаДовжина) : base(максимальнаДовжина) { }
    public int МаксимальнаДовжина => base.MaximumLength;
    public int МінімальнаДовжина { get => base.MinimumLength; set => base.MinimumLength = value; }
    public virtual string ФорматуватиПовідомленняПроПомилку(string імя) => base.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
    public virtual bool ЄВалідним(object значення) => base.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
}
