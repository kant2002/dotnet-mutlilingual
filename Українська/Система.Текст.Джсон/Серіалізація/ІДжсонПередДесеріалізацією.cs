using System.Text.Json.Serialization;

namespace Система.Текст.Джсон.Серіалізація;

public interface ІДжсонПередДесеріалізацією : IJsonOnDeserializing
{
    void ПередДесеріалізацією();

#if NETCOREAPP3_0_OR_GREATER
    void IJsonOnDeserializing.OnDeserializing() => this.ПередДесеріалізацією();
#endif
}
