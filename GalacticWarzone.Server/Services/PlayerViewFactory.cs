using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Templates;

namespace GalacticWarzone.Server.Services;

public sealed class PlayerViewFactory
{
    private readonly Dictionary<int, Sector> _sectorsByNum;
    private readonly Dictionary<int, PortSummary> _portSummariesBySector;

    public PlayerViewFactory(
        Dictionary<int, Sector> sectorsByNum,
        Dictionary<int, PortSummary> portSummariesBySector)
    {
        _sectorsByNum = sectorsByNum;
        _portSummariesBySector = portSummariesBySector;
    }

    public PlayerView Create(Player player)
    {
        if (player is null) throw new ArgumentNullException(nameof(player));

        EnsureShip(player);
        var links = _sectorsByNum[player.Sector].Links.Values.OrderBy(x => x).ToArray();
        var summary = ShipMetrics.CreateSummary(player.Ship);
        var port = GetPortSummary(player.Sector);

        return new PlayerView(player.Name, player.Sector, links, player.Credits, player.LastSeenUtc, summary, port);
    }

    public PlayerStatusView CreateStatus(Player player)
    {
        if (player is null) throw new ArgumentNullException(nameof(player));

        EnsureShip(player);
        var links = _sectorsByNum[player.Sector].Links.Values.OrderBy(x => x).ToArray();
        var loadout = ShipMetrics.GetInstalledModuleNames(player.Ship);
        var summary = ShipMetrics.CreateSummary(player.Ship);
        var port = GetPortSummary(player.Sector);

        return new PlayerStatusView(player.Name, player.Sector, links, player.Credits, player.LastSeenUtc, loadout, summary, port);
    }

    private PortSummary? GetPortSummary(int sectorId) =>
        _portSummariesBySector.TryGetValue(sectorId, out var summary) ? summary : null;

    private static void EnsureShip(Player player)
    {
        if (player.Ship is null)
        {
            player.Ship = ShipAssembler.CreateHull("Sidewinder Mk I");
        }
        else
        {
            player.Ship = ShipAssembler.RebuildFromInstalled(player.Ship);
        }

        ShipMetrics.UpdateDerivedProperties(player.Ship);
    }
}
