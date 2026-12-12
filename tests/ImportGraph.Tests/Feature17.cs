using Rudy.ImportGraph;
public static partial class Tests
{
    public static void EntryClosure() { var a = new Fixture(); a.Import("base.dll", "Add"); var b = new Fixture(); b.Export(); var orphan = new Fixture(); orphan.Import("missing.dll", "Gone"); var r = Analyzer.Audit(new[] { new PackageImage("app.exe", PeImage.Parse(a.Data)), new PackageImage("base.dll", PeImage.Parse(b.Data)), new PackageImage("orphan.dll", PeImage.Parse(orphan.Data)) }, entry: "APP.EXE"); Equal(r.Modules.Length, 2); Check(!r.Findings.Any(f => f.Code == "missing-module")); Equal(r.Paths["base.dll"].Length, 2); }
}