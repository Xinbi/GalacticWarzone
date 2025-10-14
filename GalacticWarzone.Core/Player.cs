using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using GalacticWarzone.Core.Templates;

namespace GalacticWarzone.Core;

public sealed class Player
{
    public string Name { get; set; } = string.Empty;
    public int Sector { get; set; } = 1;
    public int Credits { get; set; } = 0;
    public DateTime LastSeenUtc { get; set; } = DateTime.UtcNow;
    public Ship Ship { get; set; } = ShipAssembler.CreateHull("Sidewinder Mk I");
    public Dictionary<string, int> Cargo { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    [JsonIgnore]
    public int CargoHold => Ship?.CargoCapacity ?? 0;
}
