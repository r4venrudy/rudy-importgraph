using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Dot() { var a = new Fixture(); a.Import("b.dll", "Add"); var b = new Fixture(); b.Export(); var report = Analyzer.Audit(new[] { new PackageImage("a.exe", PeImage.Parse(a.Data)), new PackageImage("b.dll", PeImage.Parse(b.Data)) }); string text = Renderers.Dot(report); Check(text.Contains("\"a.exe\" -> \"b.dll\"")); Equal(Renderers.Dot(report), text); }
}