using System.Text.Json.Serialization;

namespace Система.Текст.Джсон.Серіалізація;

public interface ІДжсонПісляДесеріалізації : IJsonOnDeserialized
{
    void ПісляДесеріалізації();

#if NETCOREAPP3_0_OR_GREATER
    void IJsonOnDeserialized.OnDeserialized() => this.ПісляДесеріалізації();
#endif
}
