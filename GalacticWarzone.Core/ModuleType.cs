using System.Text.Json.Serialization;

namespace GalacticWarzone.Core;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ModuleType
{
    Weapon,
    Defense,
    Utility,
    Internal
}