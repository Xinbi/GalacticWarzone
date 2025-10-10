namespace GalacticWarzone.Contracts;

public enum Dir
{
    // 6 cardinals
    Left, Right, Forward, Back, Up, Down,

    // 8 face diagonals (two-axis moves)
    ForwardLeft,   // (-1, +1, 0)
    BackLeft,      // (-1, -1, 0)
    ForwardRight,  // (+1, +1, 0)
    BackRight,     // (+1, -1, 0)
    UpLeft,        // (-1,  0, +1)
    DownLeft,      // (-1,  0, -1)
    UpRight,       // (+1,  0, +1)
    DownRight,     // (+1,  0, -1)

    // Dimensional
    In, Out
}