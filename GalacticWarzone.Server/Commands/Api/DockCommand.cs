using GalacticWarzone.Contracts;
using GalacticWarzone.Core;
using GalacticWarzone.Core.Economy;
using GalacticWarzone.Core.Services;

namespace GalacticWarzone.Server.Commands.Api;

public sealed class DockCommand
{
    private readonly Dictionary<string, Player> _players;
    private readonly Dictionary<int, PortSummary> _portSummariesBySector;
    private readonly IPortRepository _portRepository;
    private readonly ITradeService _tradeService;
    private readonly ICommodityCatalog _commodityCatalog;
    private readonly string _playersFile;

    public DockCommand(Dictionary<string, Player> players,
        Dictionary<int, PortSummary> portSummariesBySector,
        IPortRepository portRepository,
        ITradeService tradeService,
        ICommodityCatalog commodityCatalog,
        string playersFile)
    {
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _portSummariesBySector = portSummariesBySector ?? throw new ArgumentNullException(nameof(portSummariesBySector));
        _portRepository = portRepository ?? throw new ArgumentNullException(nameof(portRepository));
        _tradeService = tradeService ?? throw new ArgumentNullException(nameof(tradeService));
        _commodityCatalog = commodityCatalog ?? throw new ArgumentNullException(nameof(commodityCatalog));
        _playersFile = playersFile ?? throw new ArgumentNullException(nameof(playersFile));
    }

    public IResult Handle(string name)
    {
        if (!_players.TryGetValue(name, out var p))
        {
            return Results.NotFound();
        }

        if (!_portSummariesBySector.TryGetValue(p.Sector, out var summary) || summary is null)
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
                var commodity = _commodityCatalog.Get(line.Id);
                return new MarketLineView(
                    commodity.Id,
                    commodity.DisplayName,
                    commodity.Unit,
                    line.price,
                    line.stock
                );
            })
            .ToArray();

        p.LastSeenUtc = DateTime.UtcNow;
        PlayerStorage.Save(_playersFile, _players);

        var landing = new PortLandingView(summary, market);
        return Results.Ok(landing);
    }
}

