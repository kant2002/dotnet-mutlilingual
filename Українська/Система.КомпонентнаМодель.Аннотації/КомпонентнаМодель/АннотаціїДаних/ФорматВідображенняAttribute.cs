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
    public object ІдТипу => base.TypeId;
    public string ОтриматиТекстВідображенняНуля() => base.GetNullDisplayText();
    public virtual bool Дорівнює(object обєкт) => base.Equals(обєкт);
    public override bool Equals(object obj) => this.Дорівнює(obj);
    public virtual int ОтриматиХешКод() => base.GetHashCode();
    public override int GetHashCode() => this.ОтриматиХешКод();
    public virtual bool ЄАтрибутомЗаЗамовчуванням() => base.IsDefaultAttribute();
    public override bool IsDefaultAttribute() => this.ЄАтрибутомЗаЗамовчуванням();
    public virtual bool Відповідає(object обєкт) => base.Match(обєкт);
    public override bool Match(object obj) => this.Відповідає(obj);
}
