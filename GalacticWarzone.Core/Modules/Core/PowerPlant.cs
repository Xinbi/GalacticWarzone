namespace GalacticWarzone.Core.Modules.Core;

public class PowerPlant : ModuleSpecBase
{
    public override ModuleType Type => ModuleType.Core;

    public double PowerGeneration { get; set; }   // MW produced
    public double Efficiency { get; set; }        // heat / fuel / output efficiency
    public double HeatEfficiency { get; set; }    // lower = runs cooler
    public double FuelConsumption { get; set; }   // per turn or per jump
}