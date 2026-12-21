using System;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class ФорматВідображенняAttribute : DisplayFormatAttribute
{
    public ФорматВідображенняAttribute() : base() { }
    public bool ЗастосуватиФорматУРежиміРедагування { get => base.ApplyFormatInEditMode; set => base.ApplyFormatInEditMode = value; }
    public bool ПеретворюватиПорожнійРядокНаНуль { get => base.ConvertEmptyStringToNull; set => base.ConvertEmptyStringToNull = value; }
    public string РядокФорматуДаних { get => base.DataFormatString; set => base.DataFormatString = value; }
    public bool КодуватиГіпертекст { get => base.HtmlEncode; set => base.HtmlEncode = value; }
    public string ТекстВідображенняНуля { get => base.NullDisplayText; set => base.NullDisplayText = value; }
    public Type ТипРесурсуТекстуВідображенняНуля { get => base.NullDisplayTextResourceType; set => base.NullDisplayTextResourceType = value; }
    public string ОтриматиТекстВідображенняНуля() => base.GetNullDisplayText();
}
