using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Система.Текст.Джсон;

namespace Система.Текст.Джсон.Серіалізація;

public class ДжсонКонвертерПерелікуВРядок : JsonStringEnumConverter
{
    public ДжсонКонвертерПерелікуВРядок() : base() { }
    public ДжсонКонвертерПерелікуВРядок(JsonNamingPolicy політикаІменування = null, bool дозволитиЦілочисельніЗначення = true) : base(політикаІменування, дозволитиЦілочисельніЗначення) { }
    public Type Тип => base.Type;
    public bool МожеПеретворити(Type типДляПеретворення) => base.CanConvert(типДляПеретворення);
    public JsonConverter СтворитиКонвертер(Type типДляПеретворення, ДжсонПараметриСеріалізатора опції) => base.CreateConverter(типДляПеретворення, (JsonSerializerOptions)(опції));
}
