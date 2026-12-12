using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Sarif() { var f = new Fixture(); f.Import("absent.dll", "X"); var report = Analyzer.Audit(new[] { new PackageImage("a.dll", PeImage.Parse(f.Data)) }); using var doc = System.Text.Json.JsonDocument.Parse(Renderers.Sarif(report)); Equal(doc.RootElement.GetProperty("version").GetString(), "2.1.0"); Equal(doc.RootElement.GetProperty("runs")[0].GetProperty("results")[0].GetProperty("ruleId").GetString(), "missing-module"); }
}