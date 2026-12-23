using System.Text.Json.Serialization;

namespace Система.Текст.Джсон.Серіалізація;

public interface ІДжсонПісляСеріалізації : IJsonOnSerialized
{
    void ПісляСеріалізації();

#if NETCOREAPP3_0_OR_GREATER
    void IJsonOnSerialized.OnSerialized() => this.ПісляСеріалізації();
#endif
}
