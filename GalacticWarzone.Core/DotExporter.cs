using GalacticWarzone.Contracts;

namespace GalacticWarzone.Core
{
    public static class DotExporter
    {
        public static string Build(GalaxyData galaxy, bool includeDimensionalEdges = true)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("graph Galaxy {");
            sb.AppendLine("  graph [overlap=false, splines=true];");
            sb.AppendLine("  node  [shape=circle, fontsize=10, width=0.3, style=filled, fillcolor=\"#f5f5f5\"];");
            sb.AppendLine();

            // Edge colors by group
            const string CardinalStyle = "[color=\"#e74c3c\"]";      // red
            const string DiagonalStyle = "[color=\"#27ae60\"]";      // green
            const string DimensionalStyle = "[color=\"#3498db\",style=dashed]"; // blue dashed

            var cardinals = new HashSet<Dir> { Dir.Left, Dir.Right, Dir.Forward, Dir.Back, Dir.Up, Dir.Down };
            var diagonals = new HashSet<Dir>
            {
                Dir.ForwardLeft, Dir.ForwardRight, Dir.BackLeft, Dir.BackRight,
                Dir.UpLeft, Dir.UpRight, Dir.DownLeft, Dir.DownRight
            };

            var sectors = galaxy.Sectors.ToDictionary(s => s.SectorNumber);
            foreach (var s in sectors.Values)
            {
                sb.AppendLine($"  {s.SectorNumber};");
                foreach (var kv in s.Links)
                {
                    var dir = kv.Key;
                    var to = kv.Value;
                    if (s.SectorNumber >= to) continue; // avoid duplicates

                    string style;
                    if (cardinals.Contains(dir)) style = CardinalStyle;
                    else if (diagonals.Contains(dir)) style = DiagonalStyle;
                    else style = DimensionalStyle;

                    bool isDim = (dir == Dir.In || dir == Dir.Out);
                    if (isDim && !includeDimensionalEdges) continue;

                    sb.AppendLine($"  {s.SectorNumber} -- {to} {style};");
                }
            }

            sb.AppendLine("}");
            return sb.ToString();
        }
    }


}
