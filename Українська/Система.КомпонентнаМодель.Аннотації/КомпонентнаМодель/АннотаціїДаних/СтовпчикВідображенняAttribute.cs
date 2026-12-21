using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class СтовпчикВідображенняAttribute : DisplayColumnAttribute
{
    public СтовпчикВідображенняAttribute(string стовпчикВідображення) : base(стовпчикВідображення) { }
    public СтовпчикВідображенняAttribute(string стовпчикВідображення, string стовпчикСортування) : base(стовпчикВідображення, стовпчикСортування) { }
    public СтовпчикВідображенняAttribute(string стовпчикВідображення, string стовпчикСортування, bool сортуватиЗаСпаданням) : base(стовпчикВідображення, стовпчикСортування, сортуватиЗаСпаданням) { }
    public string СтовпчикВідображення => base.DisplayColumn;
    public string СтовпчикСортування => base.SortColumn;
    public bool СортуватиЗаСпаданням => base.SortDescending;
    public object ІдТипу => base.TypeId;
    public virtual bool Дорівнює(object обєкт) => base.Equals(обєкт);
    public override bool Equals(object obj) => this.Дорівнює(obj);
    public virtual int ОтриматиХешКод() => base.GetHashCode();
    public override int GetHashCode() => this.ОтриматиХешКод();
    public virtual bool ЄАтрибутомЗаЗамовчуванням() => base.IsDefaultAttribute();
    public override bool IsDefaultAttribute() => this.ЄАтрибутомЗаЗамовчуванням();
    public virtual bool Відповідає(object обєкт) => base.Match(обєкт);
    public override bool Match(object obj) => this.Відповідає(obj);
}
