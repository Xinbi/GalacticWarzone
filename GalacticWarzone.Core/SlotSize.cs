using System.Text.Json.Serialization;

namespace GalacticWarzone.Core;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SlotSize
{
    Small,
    Medium,
    Large
}