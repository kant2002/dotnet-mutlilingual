using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ПорівнятиAttribute : CompareAttribute
{
    public ПорівнятиAttribute(string іншаВластивість) : base(іншаВластивість) { }
    public string ІншаВластивість => base.OtherProperty;
    public string ВідображуванеІмяІншоїВластивості => base.OtherPropertyDisplayName;
    public bool ПотребуєКонтекстуВалідації => base.RequiresValidationContext;
    public virtual string ФорматуватиПовідомленняПроПомилку(string імя) => base.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
}
