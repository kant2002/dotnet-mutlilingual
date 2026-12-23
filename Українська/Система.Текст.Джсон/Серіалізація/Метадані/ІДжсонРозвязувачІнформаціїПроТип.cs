using System;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Система.Текст.Джсон.Серіалізація.Метадані;

public interface ІДжсонРозвязувачІнформаціїПроТип : IJsonTypeInfoResolver
{
    JsonTypeInfo ОтриматиІнформаціюПроТип(Type тип, JsonSerializerOptions опції);

#if NETCOREAPP3_0_OR_GREATER
    JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) => this.ОтриматиІнформаціюПроТип(type, options);
#endif
}
