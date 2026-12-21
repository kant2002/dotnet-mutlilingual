using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class МаксимальнаДовжинаAttribute : MaxLengthAttribute
{
    public МаксимальнаДовжинаAttribute() : base() { }
    public МаксимальнаДовжинаAttribute(int довжина) : base(довжина) { }
    public int Довжина => base.Length;
    public virtual string ФорматуватиПовідомленняПроПомилку(string імя) => base.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
    public virtual bool ЄВалідним(object значення) => base.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
}
