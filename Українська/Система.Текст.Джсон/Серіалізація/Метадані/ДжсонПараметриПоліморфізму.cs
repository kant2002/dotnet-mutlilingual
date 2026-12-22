using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Система.Текст.Джсон.Серіалізація;

namespace Система.Текст.Джсон.Серіалізація.Метадані;

public class ДжсонПараметриПоліморфізму : JsonPolymorphismOptions
{
    public ДжсонПараметриПоліморфізму() : base() { }
    public IList<JsonDerivedType> ПохідніТипи => base.DerivedTypes;
    public bool ІгноруватиНерозпізнаніДискримінаториТипу { get => base.IgnoreUnrecognizedTypeDiscriminators; set => base.IgnoreUnrecognizedTypeDiscriminators = value; }
    public ДжсонОбробкаНевідомогоПохідногоТипу ОбробкаНевідомогоПохідногоТипу { get => (ДжсонОбробкаНевідомогоПохідногоТипу)(int)(base.UnknownDerivedTypeHandling); set => base.UnknownDerivedTypeHandling = (JsonUnknownDerivedTypeHandling)(int)(value); }
    public string ІмяВластивостіДискримінатораТипу { get => base.TypeDiscriminatorPropertyName; set => base.TypeDiscriminatorPropertyName = value; }
}
