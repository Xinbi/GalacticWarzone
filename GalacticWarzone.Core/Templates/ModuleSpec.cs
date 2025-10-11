namespace GalacticWarzone.Core.Templates;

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