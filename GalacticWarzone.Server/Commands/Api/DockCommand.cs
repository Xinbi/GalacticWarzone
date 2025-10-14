using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone.Contracts;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Economy;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class DockCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly Dictionary<int, PortSummary> _portSummariesBySector;
    private readonly IPortRepository _portRepository;
    private readonly TradeService _tradeService;
    private readonly ICommodityCatalog _commodityCatalog;
    private readonly string _playersFile;

    public DockCommand(
        Dictionary<string, Player> players,
        Dictionary<int, PortSummary> portSummariesBySector,
        IPortRepository portRepository,
        TradeService tradeService,
        ICommodityCatalog commodityCatalog,
        string playersFile)
    {
        _players = players;
        _portSummariesBySector = portSummariesBySector;
        _portRepository = portRepository;
        _tradeService = tradeService;
        _commodityCatalog = commodityCatalog;
        _playersFile = playersFile;
    }

    public IResult Handle(string name)
    {
        if (!_players.TryGetValue(name, out var player))
        {
            return Results.NotFound();
        }

        if (!_portSummariesBySector.TryGetValue(player.Sector, out var summary))
        {
            return Results.BadRequest(new { error = "There is no port in this sector." });
        }

        PortDef port;
        try
        {
            port = _portRepository.Get(summary.Id);
        }
        catch (Exception ex)
        {
            return Results.Problem($"Unable to load port '{summary.Id}': {ex.Message}");
        }

        var market = _tradeService
            .ListMarket(port, _commodityCatalog)
            .Select(line =>
            {
                var commodity = _commodityCatalog.Get(line.itemId);
                return new MarketLineView(commodity.Id, commodity.DisplayName, commodity.Unit, line.price, line.stock);
            })
            .ToArray();

        player.LastSeenUtc = DateTime.UtcNow;
        PlayerStorage.Save(_playersFile, _players);

        var landing = new PortLandingView(summary, market);
        return Results.Ok(landing);
    }
}
