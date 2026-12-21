using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class РегулярнийВиразAttribute : RegularExpressionAttribute
{
    public РегулярнийВиразAttribute(string шаблон) : base(шаблон) { }
    public int ТаймаутЗбігуВМілісекундах { get => base.MatchTimeoutInMilliseconds; set => base.MatchTimeoutInMilliseconds = value; }
    public string Шаблон => base.Pattern;
    public virtual string ФорматуватиПовідомленняПроПомилку(string імя) => base.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
    public virtual bool ЄВалідним(object значення) => base.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
}
