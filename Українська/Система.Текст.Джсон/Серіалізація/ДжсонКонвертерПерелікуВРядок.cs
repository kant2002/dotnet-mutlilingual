using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Система.Текст.Джсон.Серіалізація;

public class ДжсонКонвертерПерелікуВРядок : JsonStringEnumConverter
{
    public ДжсонКонвертерПерелікуВРядок() : base() { }
    public ДжсонКонвертерПерелікуВРядок(JsonNamingPolicy політикаІменування = null, bool дозволитиЦілочисельніЗначення = true) : base(політикаІменування, дозволитиЦілочисельніЗначення) { }
    public Type Тип => base.Type;
    public bool МожеПеретворити(Type типДляПеретворення) => base.CanConvert(типДляПеретворення);
    public JsonConverter СтворитиКонвертер(Type типДляПеретворення, JsonSerializerOptions опції) => base.CreateConverter(типДляПеретворення, опції);
}
