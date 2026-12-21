using System;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ДіапазонAttribute : RangeAttribute
{
    public ДіапазонAttribute(double мінімум, double максимум) : base(мінімум, максимум) { }
    public ДіапазонAttribute(int мінімум, int максимум) : base(мінімум, максимум) { }
    public ДіапазонAttribute(Type тип, string мінімум, string максимум) : base(тип, мінімум, максимум) { }
    public bool ПеретворюватиЗначенняВІнваріантнійКультурі { get => base.ConvertValueInInvariantCulture; set => base.ConvertValueInInvariantCulture = value; }
    public object Максимум => base.Maximum;
    public object Мінімум => base.Minimum;
    public Type ТипОперанда => base.OperandType;
    public bool РозбиратиМежіВІнваріантнійКультурі { get => base.ParseLimitsInInvariantCulture; set => base.ParseLimitsInInvariantCulture = value; }
    public virtual string ФорматуватиПовідомленняПроПомилку(string імя) => base.FormatErrorMessage(імя);
    public override string FormatErrorMessage(string name) => this.ФорматуватиПовідомленняПроПомилку(name);
    public virtual bool ЄВалідним(object значення) => base.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
}
