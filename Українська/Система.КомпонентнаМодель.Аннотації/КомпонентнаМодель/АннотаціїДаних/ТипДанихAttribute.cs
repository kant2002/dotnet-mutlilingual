using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ТипДанихAttribute : DataTypeAttribute
{
    public ТипДанихAttribute(ТипДаних типДаних) : base((DataType)(int)(типДаних)) { }
    public ТипДанихAttribute(string власнийТипДаних) : base(власнийТипДаних) { }
    public string ВласнийТипДаних => base.CustomDataType;
    public ТипДаних ТипДаних => (ТипДаних)(int)(base.DataType);
    public DisplayFormatAttribute ФорматВідображення { get => base.DisplayFormat; set => base.DisplayFormat = value; }
    public virtual string ОтриматиІмяТипуДаних() => base.GetDataTypeName();
    public override string GetDataTypeName() => this.ОтриматиІмяТипуДаних();
    public virtual bool ЄВалідним(object значення) => base.IsValid(значення);
    public override bool IsValid(object value) => this.ЄВалідним(value);
}
