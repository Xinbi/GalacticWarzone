namespace GalacticWarzone.Contracts;

public record struct Coord(int X, int Y, int Z, int W)
{
    public static Coord operator +(Coord a, Coord b) =>
        new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
}