using Rudy.ImportGraph;
public static partial class Tests
{
    public static void ModuleGraph() { var f = new Fixture(); f.Import("BASE.DLL", "Add"); var a = new PackageImage("app.exe", PeImage.Parse(f.Data)); var b = new PackageImage("base.dll", PeImage.Parse(new Fixture().Data)); var result = Analyzer.Audit(new[] { a, b }); Equal(result.Edges[0].To, "base.dll"); Equal(Analyzer.Audit(new[] { a }).Findings[0].Code, "missing-module"); Throws<InputException>(() => Analyzer.Audit(new[] { b, b with { Name = "BASE.DLL" } })); Throws<InputException>(() => Analyzer.ModuleKey("../base.dll")); }
}