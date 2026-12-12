using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Identities() { var f = new Fixture(); var p = PeImage.Parse(f.Data); string digest = p.Sha256; Equal(digest.Length, 64); f.Data[0] = 0; Equal(p.Sha256, digest); Equal(p.FileSize, 0x2200); var r = Analyzer.Audit(new[] { new PackageImage("a.dll", p) }); Equal(r.Modules[0].Sha256, digest); }
}