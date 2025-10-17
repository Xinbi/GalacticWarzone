using System.Text.Json.Serialization;

namespace GalacticWarzone.Core.Modules;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ModuleType
{
    Unknown,
    Core,
    Weapon,
    Defense,
    Utility

}