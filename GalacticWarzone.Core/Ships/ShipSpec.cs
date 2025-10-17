
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GalacticWarzone.Core.Ships
{
    public class ShipSpec
    {
        // Identity
        public string Id { get; set; } = string.Empty;     // e.g., "ship.sidewinder"
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Core performance
        public double Speed { get; set; }                  // m/s
        public double ShieldStrength { get; set; }         // mJ
        public int Integrity { get; set; }                 // hull HP

        // Capacity / mass
        public double Cargo { get; set; }                  // tonnes
        public int PassengerCapacity { get; set; }         // seats
        public double Fuel { get; set; }                   // tonnes (initial tank size or baseline)
        public double HullMass { get; set; }               // tonnes
        public int HullHardness { get; set; }              // arbitrary hardness scale
        public CoreModuleSet CoreModules { get; set; } = new();

        // Mounts & internals
        public List<HardpointSlot> HardpointSlots { get; set; } = new();
        public List<OptionalModuleSlot> OptionalModuleSlots { get; set; } = new();
    }

    public sealed class HardpointSlot
    {
        public HardpointSize Size { get; set; }
        public int Count { get; set; }
    }
    public enum HardpointSize
    {
        Small,
        Medium,
        Large,
        Huge,
        Utility
    }

    public sealed class OptionalModuleSlot
    {
        // Class size for the compartment (1,3,4,5,6,8 etc.)
        public int Class { get; set; }
        public int Count { get; set; }
    }
}
