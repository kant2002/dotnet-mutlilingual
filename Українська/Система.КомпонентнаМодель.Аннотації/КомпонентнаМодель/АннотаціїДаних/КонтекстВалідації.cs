using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Система.КомпонентнаМодель.АннотаціїДаних;

public sealed class КонтекстВалідації : IServiceProvider
{
    private readonly ValidationContext original;
    private КонтекстВалідації(ValidationContext original) { this.original = original; }
    public КонтекстВалідації(object екземпляр) : this(new ValidationContext(екземпляр)) { }
    public КонтекстВалідації(object екземпляр, IDictionary<object, object> елементи) : this(new ValidationContext(екземпляр, елементи)) { }
    public КонтекстВалідації(object екземпляр, IServiceProvider провайдерСервісів, IDictionary<object, object> елементи) : this(new ValidationContext(екземпляр, провайдерСервісів, елементи)) { }
    public static implicit operator КонтекстВалідації(ValidationContext значення) => значення is null ? null : new КонтекстВалідації(значення);
    public static implicit operator ValidationContext(КонтекстВалідації значення) => значення?.original;
    public string ВідображуванеІмя { get => this.original.DisplayName; set => this.original.DisplayName = value; }
    public IDictionary<object, object> Елементи => this.original.Items;
    public string ІмяЧлена { get => this.original.MemberName; set => this.original.MemberName = value; }
    public object ЕкземплярОбєкта => this.original.ObjectInstance;
    public Type ТипОбєкта => this.original.ObjectType;
    public object ОтриматиСервіс(Type типСервісу) => this.original.GetService(типСервісу);
    public void ІніціалізуватиПровайдерСервісів(Func<Type, object> провайдерСервісів) => this.original.InitializeServiceProvider(провайдерСервісів);
    public override bool Equals(object обєкт) => this.original.Equals(обєкт is КонтекстВалідації wrapper ? wrapper.original : обєкт);
    public override int GetHashCode() => this.original.GetHashCode();
    public override string ToString() => this.original.ToString();
    object IServiceProvider.GetService(Type serviceType) => ((IServiceProvider)this.original).GetService(serviceType);
}
