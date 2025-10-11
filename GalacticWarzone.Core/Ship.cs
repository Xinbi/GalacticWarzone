namespace GalacticWarzone.Core;

public sealed class Ship
{
    public string ClassName { get; set; } = string.Empty;
    public Reactor Reactor { get; set; } = new();
    public List<Module> Hardpoints { get; set; } = new();
    public List<Module> Utilities { get; set; } = new();
    public List<Module> Internals { get; set; } = new();
    /// <summary>
    /// Base cargo capacity provided by the hull before internal modules add bonuses.
    /// </summary>
    public int CargoCapacity { get; set; } = 0;
    public int CargoUsed { get; set; } = 0;
    public int PowerUsed { get; set; } = 0;
    public int PowerCap { get; set; } = 0;
    public Dictionary<string, string?> InstalledIds { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public string? ReactorId { get; set; }
        = null;
}