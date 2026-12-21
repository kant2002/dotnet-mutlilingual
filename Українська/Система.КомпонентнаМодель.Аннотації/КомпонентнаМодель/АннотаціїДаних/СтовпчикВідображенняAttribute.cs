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
}
