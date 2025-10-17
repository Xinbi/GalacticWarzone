namespace GalacticWarzone.Core.Ships
{
    public sealed class Ship
    {
        public string InstanceId { get; set; } = Guid.NewGuid().ToString("N");
        public string ShipSpecId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public CoreModuleSet CoreModules { get; set; } = new();
        public List<Hardpoint> Hardpoints { get; set; } = new();
        public List<OptionalModule> OptionalModules { get; set; } = new();
        public string CurrentSectorId { get; set; } = string.Empty;
        public int Crew { get; set; } = 1;
        public double CurrentFuel { get; set; }
        public int CurrentHull { get; set; }
        public int CurrentShield { get; set; }
        public int CurrentCapacitor { get; set; }
        public int PhaseDriveJumpsUsedThisCycle { get; set; }
        public int PhaseDriveCooldown { get; set; }
        public int ActiveScanCooldown { get; set; }
        public int CargoUsed { get; set; }
        public List<CargoItem> Cargo { get; set; } = [];
        public bool IsDisabled { get; set; }
    }
}
