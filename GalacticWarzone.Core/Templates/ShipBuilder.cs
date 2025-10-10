using System.Linq;
using GalacticWarzone.Contracts;

namespace GalacticWarzone.Core.Templates;

public static class ShipBuilder
{
    public static Ship Create(string className)
    {
        var tpl = ShipTemplateLoader.Get(className);

        var ship = new Ship
        {
            ClassName = tpl.ClassName,
            Reactor = new Reactor
            {
                Name = tpl.Reactor.Name,
                Class = tpl.Reactor.Class,
                Output = tpl.Reactor.Output
            },
            CargoCapacity = tpl.CargoCapacity
        };

        ship.Hardpoints.AddRange(tpl.Hardpoints.Select(ToModule));
        ship.Utilities.AddRange(tpl.Utilities.Select(ToModule));
        ship.Internals.AddRange(tpl.Internals.Select(ToModule));

        ShipMetrics.UpdateDerivedProperties(ship);
        return ship;
    }

    private static Module ToModule(ModuleSpec s)
        => new()
        {
            Name = s.Name ?? string.Empty,
            Type = s.Type,
            HardpointSize = s.HardpointSize,
            InternalClass = s.InternalClass,
            PowerUse = s.PowerUse,
            CargoBonus = s.CargoBonus,
            Tier = s.Tier
        };
}
