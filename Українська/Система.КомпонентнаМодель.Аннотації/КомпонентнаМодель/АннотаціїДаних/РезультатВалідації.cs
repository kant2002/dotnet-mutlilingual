using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class РезультатВалідації : ValidationResult
{
    public РезультатВалідації(string повідомленняПроПомилку) : base(повідомленняПроПомилку) { }
    public РезультатВалідації(string повідомленняПроПомилку, IEnumerable<string> іменаЧленів) : base(повідомленняПроПомилку, іменаЧленів) { }
    public string ПовідомленняПроПомилку { get => base.ErrorMessage; set => base.ErrorMessage = value; }
    public IEnumerable<string> ІменаЧленів => base.MemberNames;
    public virtual string ВРядок() => base.ToString();
    public override string ToString() => this.ВРядок();
}
