using System.Collections.Generic;
using System.Text.Json.Serialization;
using GalacticWarzone.Contracts;

namespace GalacticWarzone.Core.Templates;

public sealed class ShipTemplate
{
    public string ClassName { get; set; } = string.Empty;
    public ReactorSpec Reactor { get; set; } = new();
    public int CargoCapacity { get; set; } = 0;
    public List<ModuleSpec> Hardpoints { get; set; } = new();
    public List<ModuleSpec> Utilities { get; set; } = new();
    public List<ModuleSpec> Internals { get; set; } = new();
}