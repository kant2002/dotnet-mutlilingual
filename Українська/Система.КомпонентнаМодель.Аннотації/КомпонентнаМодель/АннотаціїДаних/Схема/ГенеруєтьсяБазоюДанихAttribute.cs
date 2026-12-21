using System.ComponentModel.DataAnnotations.Schema;

namespace Система.КомпонентнаМодель.АннотаціїДаних.Схема;

public class ГенеруєтьсяБазоюДанихAttribute : DatabaseGeneratedAttribute
{
    public ГенеруєтьсяБазоюДанихAttribute(ОпціяГенераціїБазоюДаних опціяГенераціїБазоюДаних) : base((DatabaseGeneratedOption)(int)(опціяГенераціїБазоюДаних)) { }
    public ОпціяГенераціїБазоюДаних ОпціяГенераціїБазоюДаних => (ОпціяГенераціїБазоюДаних)(int)(base.DatabaseGeneratedOption);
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
