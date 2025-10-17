using GalacticWarzone.Core.Ships;

namespace GalacticWarzone.Core;

/// <summary>
/// Represents a player’s persistent state in Galactic Warzone.
/// This is a plain POCO used for serialization and server logic.
/// </summary>
public sealed class Player
{
    /// <summary>
    /// Unique player identifier (GUID).
    /// </summary>
    public string PlayerId { get; set; } = Guid.NewGuid().ToString("N");
    /// <summary>
    /// Unique player name (dictionary key in server memory).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Player email address (used for login)
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Current sector number where the player is located.
    /// </summary>
    public int Sector { get; set; }

    /// <summary>
    /// Player credits (game currency).
    /// </summary>
    public int Credits { get; set; }

    /// <summary>
    /// Last time the player was seen by the server (UTC).
    /// </summary>
    public DateTime LastSeenUtc { get; set; }

    /// <summary>
    /// Whether the player is currently docked at a port.
    /// </summary>
    public bool IsDocked { get; set; }

    /// <summary>
    /// The player’s current ship and installed modules.
    /// May be null for brand-new players until a starter hull is assigned.
    /// </summary>
    public Ship? Ship { get; set; }
}