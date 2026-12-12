using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Architectures() { var a = new Fixture(); a.Import("base.dll", "Add"); var b = new Fixture(false); b.Export(); var result = Analyzer.Audit(new[] { new PackageImage("app.exe", PeImage.Parse(a.Data)), new PackageImage("base.dll", PeImage.Parse(b.Data)) }); Check(result.Findings.Any(f => f.Code == "architecture-mismatch")); var c = new Fixture(false); uint clr = c.Alloc(72); c.U32(c.Offset(clr), 72); c.U32(c.Offset(clr) + 16, 1); c.Directory(14, clr, 72); Check(PeImage.Parse(c.Data).AnyCpu); }
}