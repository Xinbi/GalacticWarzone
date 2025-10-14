using System;

namespace GalacticWarzone.Contracts;

public record PlayerStatusView(
    string Name,
    int Sector,
    int[] Links,
    int Credits,
    DateTime LastSeenUtc,
    string[] ShipLoadout,
    ShipSummary? Ship = null,
    PortSummary? Port = null);
