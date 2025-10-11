namespace GalacticWarzone.Core.Templates;

public abstract class ModuleSpecBase
{
    public string Id { get; set; } = string.Empty;     // e.g., "reactor.mki"
    public string Name { get; set; } = string.Empty;
    public ModuleType Type { get; set; }
        = ModuleType.Utility;     // Weapon/Defense/Utility/Internal (Reactor handled separately)
    public int PowerUse { get; set; } = 0;   // reactors ignore this (they produce power)
    public int CargoBonus { get; set; } = 0; // internals may add cargo
    public int Tier { get; set; } = 1;
}