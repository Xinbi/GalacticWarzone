using System.Collections.Generic;

namespace GalacticWarzone.Core.Templates;

// Ship hull defines slots and limits only.
public sealed class HullTemplate
{
    public string ClassName { get; set; } = string.Empty;
    public int BaseCargoCapacity { get; set; } = 0;

    // Single reactor slot with a max class the hull can support.
    public int MaxReactorClass { get; set; } = 1;

    // Slots are addressable so a loadout can reference them (e.g., "HP-0")
    public List<HardpointSlot> Hardpoints { get; set; } = new();   // e.g., size limit: Small/Medium/Large
    public List<UtilitySlot> Utilities { get; set; } = new();      // utilities have no size, only Type=Utility
    public List<InternalSlot> Internals { get; set; } = new();     // class limit: C1/C2

    // Optional: default loadout by module IDs
    public Dictionary<string, string?> DefaultLoadout { get; set; } = new();
}

public sealed class HardpointSlot
{
    public string SlotId { get; set; } = string.Empty;        // "HP-0"
    public SlotSize MaxSize { get; set; } = SlotSize.Small;
}

public sealed class UtilitySlot
{
    public string SlotId { get; set; } = string.Empty;        // "UT-0"
}

public sealed class InternalSlot
{
    public string SlotId { get; set; } = string.Empty;        // "IN-0"
    public InternalClass MaxClass { get; set; } = InternalClass.C1;
}
