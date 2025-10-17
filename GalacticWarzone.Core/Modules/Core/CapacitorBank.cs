namespace GalacticWarzone.Core.Modules.Core;

public class CapacitorBank : ModuleSpecBase
{
    public override ModuleType Type => ModuleType.Core;
    public int EnergyPool { get; set; }         // total buffer
    public int RechargePerTurn { get; set; }    // per turn
    public double OverdrawPenalty { get; set; } // fraction of damage or heat per unit overdraw
}