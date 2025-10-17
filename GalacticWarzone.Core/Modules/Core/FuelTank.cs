namespace GalacticWarzone.Core.Modules.Core;

public class FuelTank : ModuleSpecBase
{
    public override ModuleType Type => ModuleType.Core;
    public double Capacity { get; set; }           // total fuel units
    public double MaxRefuelPerTurn { get; set; }   // optional cap
}