using System.Text.Json.Serialization;

namespace Система.Текст.Джсон.Серіалізація;

public interface ІДжсонПередСеріалізацією : IJsonOnSerializing
{
    void ПередСеріалізацією();

#if NETCOREAPP3_0_OR_GREATER
    void IJsonOnSerializing.OnSerializing() => this.ПередСеріалізацією();
#endif
}
