using System;
using System.Collections.Generic;

namespace GalacticWarzone.Core;

public sealed class Player
{
    public string Name { get; set; } = string.Empty;
    public int Sector { get; set; } = 1;
    public int Credits { get; set; } = 0;
    public DateTime LastSeenUtc { get; set; } = DateTime.UtcNow;
    public List<string> ShipLoadout { get; set; } = new();
}
