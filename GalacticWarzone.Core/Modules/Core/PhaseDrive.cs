namespace GalacticWarzone.Core.Modules.Core;

public class PhaseDrive : ModuleSpecBase
{
    public override ModuleType Type => ModuleType.Core;

    // Number of consecutive jumps before cooldown/refuel
    public int JumpRange { get; set; }

    // Fuel consumed per sector jump
    public double FuelUsePerJump { get; set; }

    // Cooldown period (turns or seconds)
    public int Cooldown { get; set; }
}