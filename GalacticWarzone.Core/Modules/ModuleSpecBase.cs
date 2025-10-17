using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GalacticWarzone.Core.Modules;

public abstract class ModuleSpecBase
{
    public string Id { get; set; } = string.Empty;        // e.g., "core.reactor.2e"
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Class { get; set; }
    public char Rating { get; set; }
    public string Manufacturer { get; set; } = string.Empty;
    public abstract ModuleType Type { get; }
    public int PowerUse { get; set; } = 0;
    public int Mass { get; set; } = 0;        // in tons
    public int Cost { get; set; } = 0;        // in credits
    public int Integrity { get; set; } = 0;    // in hit points
}
