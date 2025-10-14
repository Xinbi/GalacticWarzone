namespace GalacticWarzone.Core.Economy;

public sealed class PortPlacementOptions
{
    public double PortDensity { get; init; } = 0.20;
    public int MinSectorIdAllowed { get; init; } = 18;
    public int MinGraphDistanceBetweenPorts { get; init; } = 3;
    public int? MaxPorts { get; init; } = null;
    public int RngSeed { get; init; } = 4242;
}
