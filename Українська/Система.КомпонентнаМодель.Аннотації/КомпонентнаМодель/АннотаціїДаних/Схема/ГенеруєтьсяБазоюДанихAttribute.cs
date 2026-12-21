using System.ComponentModel.DataAnnotations.Schema;

namespace Система.КомпонентнаМодель.АннотаціїДаних.Схема;

public class ГенеруєтьсяБазоюДанихAttribute : DatabaseGeneratedAttribute
{
    public ГенеруєтьсяБазоюДанихAttribute(ОпціяГенераціїБазоюДаних опціяГенераціїБазоюДаних) : base((DatabaseGeneratedOption)(int)(опціяГенераціїБазоюДаних)) { }
    public ОпціяГенераціїБазоюДаних ОпціяГенераціїБазоюДаних => (ОпціяГенераціїБазоюДаних)(int)(base.DatabaseGeneratedOption);
}
