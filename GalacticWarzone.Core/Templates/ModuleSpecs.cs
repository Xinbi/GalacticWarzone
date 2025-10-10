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

public sealed class ReactorSpec
{
    public string Id { get; set; } = string.Empty;     // "reactor.mki"
    public string Name { get; set; } = string.Empty;
    public int Class { get; set; } = 1;      // must be <= hull.MaxReactorClass
    public int Output { get; set; } = 12;    // contributes PowerCap
}

public sealed class WeaponSpec : ModuleSpecBase
{
    public SlotSize RequiredSize { get; set; } = SlotSize.Small;
}

public sealed class UtilitySpec : ModuleSpecBase { /* no extra fields for now */ }

public sealed class InternalSpec : ModuleSpecBase
{
    public InternalClass RequiredClass { get; set; } = InternalClass.C1;
}
