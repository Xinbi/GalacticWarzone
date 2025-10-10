using GalacticWarzone.Contracts;
using GalacticWarzone.Core;

namespace GalacticWarzone;

public sealed class Sector
{
    public int SectorNumber { get; set; }
    public Coord Pos { get; set; }
    // Neighbor links by direction → neighbor sector number
    public Dictionary<Dir, int> Links { get; set; } = new();
}