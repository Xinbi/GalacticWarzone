namespace GalacticWarzone.Core.Modules.Core;

public class HullPlating : ModuleSpecBase
{
    public override ModuleType Type => ModuleType.Core;

    public double AbsoluteResistance { get; set; }
    public double ExplosiveResistance { get; set; }
    public double KineticResistance { get; set; }
    public double ThermalResistance { get; set; }
    public double CausticResistance { get; set; }
}