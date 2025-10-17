namespace GalacticWarzone.Core.Modules.Core;

public class LifeSupport : ModuleSpecBase
{
    public override ModuleType Type => ModuleType.Core;
    public int CrewCapacity { get; set; }    // nominal supported crew
    public int BufferMinutes { get; set; }   // minutes of breathable air if unpowered
}