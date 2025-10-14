namespace GalacticWarzone.Contracts
{
    public record ScanView(int Sector, int[] Links, string[] Here, Dictionary<int, string[]> Adjacent, PortSummary? Port);
}
