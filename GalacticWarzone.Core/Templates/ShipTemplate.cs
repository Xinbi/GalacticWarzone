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

public sealed class ReactorSpec
{
    public string Name { get; set; } = "Power Core Mk I";
    public int Class { get; set; } = 1;
    public int Output { get; set; } = 12;
}

public sealed class ModuleSpec
{
    public string? Name { get; set; }
    public ModuleType Type { get; set; } = ModuleType.Utility;
    public SlotSize? HardpointSize { get; set; }
        = null;
    public InternalClass? InternalClass { get; set; }
        = null;
    public int PowerUse { get; set; } = 0;
    public int CargoBonus { get; set; } = 0;
    public int Tier { get; set; } = 1;
}
