using GalacticWarzone.Core.Modules;

namespace GalacticWarzone.Core.Ships;

public sealed class Hardpoint : ModuleSpecBase
{
    public HardpointSize Size { get; set; }
    public int SlotIndex { get; set; }                    // if multiple same-size slots
    public string ModuleId { get; set; } = string.Empty;  // e.g. "weapon.laser.pulse.s"

    public override ModuleType Type => ModuleType.Weapon;
}