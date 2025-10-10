namespace GalacticWarzone.Contracts;

public record ShipSummary(
    string ClassName,
    int PowerUsed,
    int PowerCap,
    int CargoUsed,
    int CargoCapacity,
    int Hardpoints,
    int Utilities,
    int InternalsC1,
    int InternalsC2);
