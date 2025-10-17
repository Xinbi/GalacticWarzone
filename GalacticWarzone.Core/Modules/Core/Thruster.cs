namespace GalacticWarzone.Core.Modules.Core;

public class Thruster : ModuleSpecBase
{
    public override ModuleType Type => ModuleType.Core;
    public int MaxMass { get; set; }          // tons
    public int OptimalMass { get; set; }      // tons
    public int MinMass { get; set; }          // tons
    public double Thrust { get; set; }        // kN
}
