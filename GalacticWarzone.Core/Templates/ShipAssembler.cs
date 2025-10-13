using System;
using System.Collections.Generic;
using System.Linq;
using GalacticWarzone.Core;

namespace GalacticWarzone.Core.Templates;

public static class ShipAssembler
{
    public static Ship CreateHull(string className, bool applyDefaultLoadout = true)
    {
        if (string.IsNullOrWhiteSpace(className))
            throw new ArgumentException("Class name is required.", nameof(className));

        var hull = HullLoader.Get(className);
        var ship = new Ship
        {
            ClassName = hull.ClassName,
            CargoCapacity = hull.BaseCargoCapacity,
            Reactor = new Reactor(),
            ReactorId = null,
            Hardpoints = hull.Hardpoints.Select(CreateEmptyHardpoint).ToList(),
            Utilities = hull.Utilities.Select(CreateEmptyUtility).ToList(),
            Internals = hull.Internals.Select(CreateEmptyInternal).ToList(),
            InstalledIds = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        };

        ship.InstalledIds["reactor"] = null;
        foreach (var slot in hull.Hardpoints)
            ship.InstalledIds[slot.SlotId] = null;
        foreach (var slot in hull.Utilities)
            ship.InstalledIds[slot.SlotId] = null;
        foreach (var slot in hull.Internals)
            ship.InstalledIds[slot.SlotId] = null;

        if (applyDefaultLoadout && hull.DefaultLoadout.Count > 0)
        {
            foreach (var kvp in hull.DefaultLoadout)
            {
                if (string.IsNullOrWhiteSpace(kvp.Value))
                    continue;

                if (kvp.Key.Equals("reactor", StringComparison.OrdinalIgnoreCase))
                {
                    EquipReactor(ship, kvp.Value!);
                }
                else if (ship.InstalledIds.ContainsKey(kvp.Key))
                {
                    EquipModule(ship, kvp.Key, kvp.Value!);
                }
            }
        }

        ShipMetrics.UpdateDerivedProperties(ship);
        return ship;
    }

    public static Ship RebuildFromInstalled(Ship existing)
    {
        if (existing is null) throw new ArgumentNullException(nameof(existing));
        var installed = existing.InstalledIds ?? new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var hasLoadout = installed.Any(kvp => !string.IsNullOrWhiteSpace(kvp.Value));
        var ship = CreateHull(existing.ClassName, applyDefaultLoadout: !hasLoadout);

        if (!hasLoadout)
        {
            ShipMetrics.UpdateDerivedProperties(ship);
            return ship;
        }

        foreach (var kvp in installed)
        {
            if (string.IsNullOrWhiteSpace(kvp.Value))
                continue;

            try
            {
                if (kvp.Key.Equals("reactor", StringComparison.OrdinalIgnoreCase))
                {
                    EquipReactor(ship, kvp.Value);
                }
                else
                {
                    EquipModule(ship, kvp.Key, kvp.Value);
                }
            }
            catch
            {
                // Ignore missing/invalid modules so that ships remain buildable
            }
        }

        ShipMetrics.UpdateDerivedProperties(ship);
        return ship;
    }

    public static void EquipReactor(Ship ship, string reactorId)
    {
        if (ship is null) throw new ArgumentNullException(nameof(ship));
        if (string.IsNullOrWhiteSpace(reactorId))
            throw new ArgumentException("Reactor id is required.", nameof(reactorId));

        var normalizedId = reactorId.Trim();
        var hull = HullLoader.Get(ship.ClassName);
        if (!ModuleRegistry.TryGetReactor(normalizedId, out var spec))
            throw new KeyNotFoundException($"Reactor '{normalizedId}' was not found.");

        if (spec.Class > hull.MaxReactorClass)
            throw new InvalidOperationException($"Reactor class {spec.Class} exceeds hull max of {hull.MaxReactorClass}.");

        ship.Reactor = new Reactor
        {
            Id = spec.Id,
            Name = spec.Name,
            Class = spec.Class,
            Output = spec.Output
        };
        ship.ReactorId = spec.Id;
        ship.InstalledIds["reactor"] = spec.Id;

        ShipMetrics.UpdateDerivedProperties(ship);
    }

    public static void EquipModule(Ship ship, string slotId, string moduleId)
    {
        if (ship is null) throw new ArgumentNullException(nameof(ship));
        if (string.IsNullOrWhiteSpace(slotId))
            throw new ArgumentException("Slot id is required.", nameof(slotId));
        if (string.IsNullOrWhiteSpace(moduleId))
            throw new ArgumentException("Module id is required.", nameof(moduleId));

        var hull = HullLoader.Get(ship.ClassName);
        var normalizedSlot = slotId.Trim();

        var hardpointIndex = FindSlotIndex(hull.Hardpoints, normalizedSlot);
        if (hardpointIndex >= 0)
        {
            if (!ModuleRegistry.TryGet(moduleId, out var specObj) || specObj is not WeaponSpec weapon)
                throw new InvalidOperationException($"Module '{moduleId}' is not a weapon compatible with slot '{slotId}'.");

            var slot = hull.Hardpoints[hardpointIndex];
            if (weapon.RequiredSize > slot.MaxSize)
                throw new InvalidOperationException($"Weapon '{moduleId}' requires {weapon.RequiredSize} but slot '{slot.SlotId}' supports up to {slot.MaxSize}.");

            ship.Hardpoints[hardpointIndex] = CreateModule(weapon);
            ship.InstalledIds[slot.SlotId] = weapon.Id;
            ShipMetrics.UpdateDerivedProperties(ship);
            return;
        }

        var utilityIndex = FindSlotIndex(hull.Utilities, normalizedSlot);
        if (utilityIndex >= 0)
        {
            if (!ModuleRegistry.TryGet(moduleId, out var specObj) || specObj is not UtilitySpec utility)
                throw new InvalidOperationException($"Module '{moduleId}' is not a utility compatible with slot '{slotId}'.");

            var slot = hull.Utilities[utilityIndex];
            ship.Utilities[utilityIndex] = CreateModule(utility);
            ship.InstalledIds[slot.SlotId] = utility.Id;
            ShipMetrics.UpdateDerivedProperties(ship);
            return;
        }

        var internalIndex = FindSlotIndex(hull.Internals, normalizedSlot);
        if (internalIndex >= 0)
        {
            if (!ModuleRegistry.TryGet(moduleId, out var specObj) || specObj is not InternalSpec internalSpec)
                throw new InvalidOperationException($"Module '{moduleId}' is not an internal compatible with slot '{slotId}'.");

            var slot = hull.Internals[internalIndex];
            if (internalSpec.RequiredClass > slot.MaxClass)
                throw new InvalidOperationException($"Internal module '{moduleId}' requires {internalSpec.RequiredClass} but slot '{slot.SlotId}' supports up to {slot.MaxClass}.");

            ship.Internals[internalIndex] = CreateModule(internalSpec);
            ship.InstalledIds[slot.SlotId] = internalSpec.Id;
            ShipMetrics.UpdateDerivedProperties(ship);
            return;
        }

        throw new InvalidOperationException($"Slot '{slotId}' does not exist on hull '{ship.ClassName}'.");
    }

    public static void UnequipModule(Ship ship, string slotId)
    {
        if (ship is null) throw new ArgumentNullException(nameof(ship));
        if (string.IsNullOrWhiteSpace(slotId))
            throw new ArgumentException("Slot id is required.", nameof(slotId));

        var hull = HullLoader.Get(ship.ClassName);
        var normalizedSlot = slotId.Trim();

        var hardpointIndex = FindSlotIndex(hull.Hardpoints, normalizedSlot);
        if (hardpointIndex >= 0)
        {
            var slot = hull.Hardpoints[hardpointIndex];
            ship.Hardpoints[hardpointIndex] = CreateEmptyHardpoint(slot);
            ship.InstalledIds[slot.SlotId] = null;
            ShipMetrics.UpdateDerivedProperties(ship);
            return;
        }

        var utilityIndex = FindSlotIndex(hull.Utilities, normalizedSlot);
        if (utilityIndex >= 0)
        {
            var slot = hull.Utilities[utilityIndex];
            ship.Utilities[utilityIndex] = CreateEmptyUtility(slot);
            ship.InstalledIds[slot.SlotId] = null;
            ShipMetrics.UpdateDerivedProperties(ship);
            return;
        }

        var internalIndex = FindSlotIndex(hull.Internals, normalizedSlot);
        if (internalIndex >= 0)
        {
            var slot = hull.Internals[internalIndex];
            ship.Internals[internalIndex] = CreateEmptyInternal(slot);
            ship.InstalledIds[slot.SlotId] = null;
            ShipMetrics.UpdateDerivedProperties(ship);
            return;
        }

        throw new InvalidOperationException($"Slot '{slotId}' does not exist on hull '{ship.ClassName}'.");
    }

    public static IEnumerable<string> GetCompatibleModules(Ship ship, string slotId)
    {
        if (ship is null) throw new ArgumentNullException(nameof(ship));
        if (string.IsNullOrWhiteSpace(slotId))
            throw new ArgumentException("Slot id is required.", nameof(slotId));

        var hull = HullLoader.Get(ship.ClassName);
        var normalizedSlot = slotId.Trim();

        var hardpointIndex = FindSlotIndex(hull.Hardpoints, normalizedSlot);
        if (hardpointIndex >= 0)
        {
            var slot = hull.Hardpoints[hardpointIndex];
            return ModuleRegistry.Weapons.Values
                .Where(w => w.RequiredSize <= slot.MaxSize)
                .Select(w => w.Id)
                .OrderBy(id => id)
                .ToArray();
        }

        var utilityIndex = FindSlotIndex(hull.Utilities, normalizedSlot);
        if (utilityIndex >= 0)
        {
            return ModuleRegistry.Utilities.Keys
                .OrderBy(id => id)
                .ToArray();
        }

        var internalIndex = FindSlotIndex(hull.Internals, normalizedSlot);
        if (internalIndex >= 0)
        {
            var slot = hull.Internals[internalIndex];
            return ModuleRegistry.Internals.Values
                .Where(i => i.RequiredClass <= slot.MaxClass)
                .Select(i => i.Id)
                .OrderBy(id => id)
                .ToArray();
        }

        throw new InvalidOperationException($"Slot '{slotId}' does not exist on hull '{ship.ClassName}'.");
    }

    private static Module CreateModule(ModuleSpecBase spec)
    {
        return new Module
        {
            Id = spec.Id,
            Name = spec.Name,
            Type = spec.Type,
            PowerUse = spec.PowerUse,
            CargoBonus = spec.CargoBonus,
            Tier = spec.Tier,
            HardpointSize = spec is WeaponSpec weapon ? weapon.RequiredSize : null,
            InternalClass = spec is InternalSpec internalSpec ? internalSpec.RequiredClass : null
        };
    }

    private static Module CreateEmptyHardpoint(HardpointSlot slot)
    {
        return new Module
        {
            Id = string.Empty,
            Name = string.Empty,
            Type = ModuleType.Weapon,
            HardpointSize = slot.MaxSize,
            PowerUse = 0,
            Tier = 0
        };
    }

    private static Module CreateEmptyUtility(UtilitySlot slot)
    {
        return new Module
        {
            Id = string.Empty,
            Name = string.Empty,
            Type = ModuleType.Utility,
            PowerUse = 0,
            Tier = 0
        };
    }

    private static Module CreateEmptyInternal(InternalSlot slot)
    {
        return new Module
        {
            Id = string.Empty,
            Name = string.Empty,
            Type = ModuleType.Internal,
            InternalClass = slot.MaxClass,
            CargoBonus = 0,
            PowerUse = 0,
            Tier = 0
        };
    }

    private static Module CreateModule(WeaponSpec spec)
    {
        return CreateModule((ModuleSpecBase)spec);
    }

    private static Module CreateModule(UtilitySpec spec)
    {
        return CreateModule((ModuleSpecBase)spec);
    }

    private static Module CreateModule(InternalSpec spec)
    {
        return CreateModule((ModuleSpecBase)spec);
    }

    private static int FindSlotIndex(IEnumerable<HardpointSlot> slots, string slotId)
        => FindSlotIndex(slots.Select((slot, index) => (slot, index)), slotId);

    private static int FindSlotIndex(IEnumerable<UtilitySlot> slots, string slotId)
        => FindSlotIndex(slots.Select((slot, index) => (slot, index)), slotId);

    private static int FindSlotIndex(IEnumerable<InternalSlot> slots, string slotId)
        => FindSlotIndex(slots.Select((slot, index) => (slot, index)), slotId);

    private static int FindSlotIndex<TSlot>(IEnumerable<(TSlot Slot, int Index)> slots, string slotId) where TSlot : class
    {
        foreach (var (slot, index) in slots)
        {
            var slotIdentifier = slot switch
            {
                HardpointSlot hp => hp.SlotId,
                UtilitySlot ut => ut.SlotId,
                InternalSlot it => it.SlotId,
                _ => string.Empty
            };

            if (slotIdentifier.Equals(slotId, StringComparison.OrdinalIgnoreCase))
                return index;
        }

        return -1;
    }
}
