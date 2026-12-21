using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ОбовязковийAttribute : RequiredAttribute
{
    public ОбовязковийAttribute() : base() { }
    public bool ДозволитиПорожніРядки { get => base.AllowEmptyStrings; set => base.AllowEmptyStrings = value; }
    public virtual bool ЄВалідним(object значення) => base.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
}
