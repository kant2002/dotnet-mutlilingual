using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public class КаркаснийСтовпчикAttribute : ScaffoldColumnAttribute
{
    public КаркаснийСтовпчикAttribute(bool каркас) : base(каркас) { }
    public bool Каркас => base.Scaffold;
}
