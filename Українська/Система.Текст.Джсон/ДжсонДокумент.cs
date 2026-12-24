using System;
using System.Buffers;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Система.Текст.Джсон;

public sealed class ДжсонДокумент : IDisposable
{
    private readonly JsonDocument original;
    private ДжсонДокумент(JsonDocument original) { this.original = original; }
    public static implicit operator ДжсонДокумент(JsonDocument значення) => значення is null ? null : new ДжсонДокумент(значення);
    public static implicit operator JsonDocument(ДжсонДокумент значення) => значення?.original;
    public JsonElement КореневийЕлемент => this.original.RootElement;
    public void Звільнити() => this.original.Dispose();
    public void НаписатиДо(Utf8ДжсонПисач писач) => this.original.WriteTo((Utf8JsonWriter)(писач));
    public static ДжсонДокумент Розібрати(ReadOnlyMemory<byte> utf8Джсон, JsonDocumentOptions опції = default) => (ДжсонДокумент)(System.Text.Json.JsonDocument.Parse(utf8Джсон, опції));
    public static ДжсонДокумент Розібрати(ReadOnlySequence<byte> utf8Джсон, JsonDocumentOptions опції = default) => (ДжсонДокумент)(System.Text.Json.JsonDocument.Parse(utf8Джсон, опції));
    public static ДжсонДокумент Розібрати(Stream utf8Джсон, JsonDocumentOptions опції = default) => (ДжсонДокумент)(System.Text.Json.JsonDocument.Parse(utf8Джсон, опції));
    public static Task<JsonDocument> РозібратиАсинхронно(Stream utf8Джсон, JsonDocumentOptions опції = default, CancellationToken токенСкасування = default) => System.Text.Json.JsonDocument.ParseAsync(utf8Джсон, опції, токенСкасування);
    public static ДжсонДокумент Розібрати(ReadOnlyMemory<char> джсон, JsonDocumentOptions опції = default) => (ДжсонДокумент)(System.Text.Json.JsonDocument.Parse(джсон, опції));
    public static ДжсонДокумент Розібрати(string джсон, JsonDocumentOptions опції = default) => (ДжсонДокумент)(System.Text.Json.JsonDocument.Parse(джсон, опції));
    public static bool СпробуватиРозібратиЗначення(ref Utf8JsonReader читач, out JsonDocument документ) => System.Text.Json.JsonDocument.TryParseValue(ref читач, out документ);
    public static ДжсонДокумент РозібратиЗначення(ref Utf8JsonReader читач) => (ДжсонДокумент)(System.Text.Json.JsonDocument.ParseValue(ref читач));
    public override bool Equals(object обєкт) => this.original.Equals(обєкт is ДжсонДокумент wrapper ? wrapper.original : обєкт);
    public override int GetHashCode() => this.original.GetHashCode();
    public override string ToString() => this.original.ToString();
    void IDisposable.Dispose() => ((IDisposable)this.original).Dispose();
}
