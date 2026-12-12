using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Hardening() { var f = new Fixture(); f.U16(f.Opt + 70, 0); f.U32(f.SectionTable + 36, 0xe0000040); var p = new PackageImage("unsafe.dll", PeImage.Parse(f.Data)); var findings = Analyzer.Hardening(p); Equal(findings.Length, 3); Check(findings.All(f => f.Severity == Severity.Warning)); }
}