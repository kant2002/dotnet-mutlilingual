using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Система.Текст.Джсон;

namespace Система.Текст.Джсон.Серіалізація.Метадані;

public class СтандартнийДжсонРозвязувачІнформаціїПроТип : DefaultJsonTypeInfoResolver
{
    public СтандартнийДжсонРозвязувачІнформаціїПроТип() : base() { }
    public IList<Action<JsonTypeInfo>> Модифікатори => base.Modifiers;
    public virtual JsonTypeInfo ОтриматиІнформаціюПроТип(Type тип, ДжсонПараметриСеріалізатора опції) => base.GetTypeInfo(тип, (JsonSerializerOptions)(опції));
    public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options) => this.ОтриматиІнформаціюПроТип(type, (ДжсонПараметриСеріалізатора)(options));
}
