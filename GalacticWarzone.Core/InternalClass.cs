using System.Text.Json.Serialization;

namespace GalacticWarzone.Core;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InternalClass
{
    C1,
    C2
}