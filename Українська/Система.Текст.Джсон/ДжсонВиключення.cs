using System;
using System.Collections;
using System.Reflection;
using System.Text.Json;

namespace Система.Текст.Джсон;

public class ДжсонВиключення : JsonException
{
    public ДжсонВиключення(string повідомлення, string шлях, Nullable<long> номерРядка, Nullable<long> позиціяБайтаВРядку, Exception внутрішнєВиключення) : base(повідомлення, шлях, номерРядка, позиціяБайтаВРядку, внутрішнєВиключення) { }
    public ДжсонВиключення(string повідомлення, string шлях, Nullable<long> номерРядка, Nullable<long> позиціяБайтаВРядку) : base(повідомлення, шлях, номерРядка, позиціяБайтаВРядку) { }
    public ДжсонВиключення(string повідомлення, Exception внутрішнєВиключення) : base(повідомлення, внутрішнєВиключення) { }
    public ДжсонВиключення(string повідомлення) : base(повідомлення) { }
    public ДжсонВиключення() : base() { }
    public Nullable<long> НомерРядка => base.LineNumber;
    public Nullable<long> ПозиціяБайтаВРядку => base.BytePositionInLine;
    public string Шлях => base.Path;
    public string Повідомлення => base.Message;
    public IDictionary Дані => base.Data;
    public string ПосиланняНаДовідку { get => base.HelpLink; set => base.HelpLink = value; }
    public Exception ВнутрішнєВиключення => base.InnerException;
    public string Джерело { get => base.Source; set => base.Source = value; }
    public string ТрасіровкаСтека => base.StackTrace;
    public MethodBase ЦільовийМетод => base.TargetSite;
    public virtual Exception ОтриматиБазовеВиключення() => base.GetBaseException();
    public override Exception GetBaseException() => this.ОтриматиБазовеВиключення();
    public Type ОтриматиТип() => base.GetType();
    public virtual string ВРядок() => base.ToString();
    public override string ToString() => this.ВРядок();
}
