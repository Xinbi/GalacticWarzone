using GalacticWarzone.Contracts;
using GalacticWarzone.Core.Ships;
using GalacticWarzone.Core;

namespace GalacticWarzone.Server.Services;
public sealed class PlayerViewBuilder
{
    private readonly Dictionary<int, Sector> _sectorsByNum;
    private readonly Dictionary<int, PortSummary> _portSummariesBySector;

    public PlayerViewBuilder(Dictionary<int, Sector> sectorsByNum,
        Dictionary<int, PortSummary> portSummariesBySector)
    {
        _sectorsByNum = sectorsByNum ?? throw new ArgumentNullException(nameof(sectorsByNum));
        _portSummariesBySector = portSummariesBySector ?? throw new ArgumentNullException(nameof(portSummariesBySector));
    }

    public PlayerView ToPlayerView(Player player)
    {
        var links = _sectorsByNum[player.Sector].Links.Values.OrderBy(x => x).ToArray();

        EnsureShip(player);

        var summary = ShipMetrics.CreateSummary(player.Ship);

        _portSummariesBySector.TryGetValue(player.Sector, out var port);

        return new PlayerView(
            player.Name,
            player.Sector,
            links,
            player.Credits,
            player.LastSeenUtc,
        summary,
            port
        );
    }

    public PlayerStatusView ToPlayerStatusView(Player player)
    {
        var links = _sectorsByNum[player.Sector].Links.Values.OrderBy(x => x).ToArray();

        EnsureShip(player);

        var summary = ShipMetrics.CreateSummary(player.Ship);
        var loadout = ShipMetrics.GetInstalledModuleNames(player.Ship);

        _portSummariesBySector.TryGetValue(player.Sector, out var port);

        return new PlayerStatusView(
            player.Name,
            player.Sector,
            links,
            player.Credits,
            player.LastSeenUtc,
        loadout,
        summary,
            port
        );
    }

    public void EnsureShip(Player player)
    {
        throw new NotImplementedException();
    }
}
