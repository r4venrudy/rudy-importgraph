using Rudy.ImportGraph;
public static partial class Tests
{
    public static void ExternalModules() { var f = new Fixture(); f.Import("kernel32.dll", "Sleep"); var p = new PackageImage("app.exe", PeImage.Parse(f.Data)); var report = Analyzer.Audit(new[] { p }, new[] { "KERNEL32.DLL" }); Equal(report.Edges[0].Status, "external"); Check(!report.Findings.Any(f => f.Severity == Severity.Error)); Check(report.Findings.Any(f => f.Code == "external-dependency")); }
}