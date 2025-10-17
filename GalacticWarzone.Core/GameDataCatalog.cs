using System.Text.Json;
using GalacticWarzone.Core.Modules;
using GalacticWarzone.Core.Ships;

namespace GalacticWarzone.Core;

public sealed class GameDataCatalog : IGameDataCatalog
{
    private readonly Dictionary<string, ShipSpec> _ships = new();
    private readonly Dictionary<string, ModuleSpecBase> _modules = new();

    public GameDataCatalog()
    {
        // ensure defaults are registered once
        ModuleTypeRegistry.RegisterDefaults();
        ShipTypeRegistry.RegisterDefaults();

        LoadShips(Path.Combine(GameDataLocator.GetPath(), "Ships"));
        LoadModules(Path.Combine(GameDataLocator.GetPath(), "Modules"));
    }

    public bool TryGetShipSpec(string id, out ShipSpec spec) =>
        _ships.TryGetValue(id, out spec!);

    public bool TryGetModule(string id, out ModuleSpecBase module) =>
        _modules.TryGetValue(id, out module!);

    private void LoadShips(string dir)
    {
        if (!Directory.Exists(dir)) return;

        foreach (var file in Directory.EnumerateFiles(dir, "*.json", SearchOption.AllDirectories))
        {
            try
            {
                using var stream = File.OpenRead(file);
                using var doc = JsonDocument.Parse(stream);
                var id = doc.RootElement.GetProperty("Id").GetString() ?? "";
                var json = doc.RootElement.GetRawText();

                var shipType = ShipTypeRegistry.Resolve(id) ?? typeof(ShipSpec);
                if (JsonSerializer.Deserialize(json, shipType, GameDataLocator.JsonOptions) is ShipSpec spec
                    && !string.IsNullOrWhiteSpace(spec.Id))
                {
                    _ships[spec.Id] = spec;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARN] Failed to load ship '{file}': {ex.Message}");
            }
        }
    }

    private void LoadModules(string dir)
    {
        if (!Directory.Exists(dir)) return;

        foreach (var file in Directory.EnumerateFiles(dir, "*.json", SearchOption.AllDirectories))
        {
            try
            {
                using var stream = File.OpenRead(file);
                using var doc = JsonDocument.Parse(stream);
                var id = doc.RootElement.GetProperty("Id").GetString() ?? "";
                var json = doc.RootElement.GetRawText();

                var moduleType = ModuleTypeRegistry.Resolve(id);
                if (moduleType is null)
                {
                    Console.WriteLine($"[WARN] No registered module type for id '{id}' (file '{file}').");
                    continue;
                }

                if (JsonSerializer.Deserialize(json, moduleType, GameDataLocator.JsonOptions) is ModuleSpecBase m
                    && !string.IsNullOrWhiteSpace(m.Id))
                {
                    _modules[m.Id] = m;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARN] Failed to load module '{file}': {ex.Message}");
            }
        }
    }
}