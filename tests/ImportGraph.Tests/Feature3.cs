using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Headers()
    {
        foreach (bool is64 in new[] { true, false }) { var f = new Fixture(is64); var p = PeImage.Parse(f.Data); Equal(p.Is64, is64); Equal(p.Architecture, is64 ? "x64" : "x86"); Equal(p.Sections.Length, 1); Equal(p.Sections[0].Name, ".rdata"); }
        var bad = new Fixture(); bad.U32(60, uint.MaxValue); Throws<InputException>(() => PeImage.Parse(bad.Data));
        bad = new Fixture(); bad.U16(0x86, 97); Throws<InputException>(() => PeImage.Parse(bad.Data));
        bad = new Fixture(); bad.U32(bad.DirectoryStart - 4, 17); Throws<InputException>(() => PeImage.Parse(bad.Data));
        Throws<InputException>(() => PeImage.Parse(new byte[10]));
    }
}