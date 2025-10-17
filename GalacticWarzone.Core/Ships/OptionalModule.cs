namespace GalacticWarzone.Core.Ships;

public sealed class OptionalModule
{
    public int Class { get; set; }                        // compartment class (1,3,4,5,6,8...)
    public string ModuleId { get; set; } = string.Empty;  // e.g. "utility.shieldgen.2e" or "internal.cargorack.c2"
}