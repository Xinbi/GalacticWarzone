namespace GalacticWarzone.Core;

public sealed class Module
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ModuleType Type { get; set; }
        = ModuleType.Utility;
    public SlotSize? HardpointSize { get; set; }
        = null;
    public InternalClass? InternalClass { get; set; }
        = null;
    public int PowerUse { get; set; } = 0;
    public int CargoBonus { get; set; } = 0;
    public int Tier { get; set; } = 1;

    public bool IsInstalled => !string.IsNullOrWhiteSpace(Id);
}