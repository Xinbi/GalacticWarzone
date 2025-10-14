using System;

namespace GalacticWarzone.Contracts;

public record PlayerView(
    string Name,
    int Sector,
    int[] Links,
    int Credits,
    DateTime LastSeenUtc,
    ShipSummary? Ship = null,
    PortSummary? Port = null);
