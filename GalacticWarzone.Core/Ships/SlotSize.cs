using System.Text.Json.Serialization;

namespace GalacticWarzone.Core.Ships;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SlotSize
{
    Small,
    Medium,
    Large
}