namespace GalacticWarzone.Core.Modules.Core;

public class Sensor : ModuleSpecBase
{
    public override ModuleType Type => ModuleType.Core;

    // Strategic intel
    public int PassiveRangeSectors { get; set; }
    public int ActiveScanRangeSectors { get; set; }
    public int ActiveScanCooldown { get; set; }

    // Tactical bonuses
    public double TargetingAccuracy { get; set; } = 0.0;
    public double StealthDetection { get; set; } = 0.0;
    public double JamResistance { get; set; } = 0.0;
}