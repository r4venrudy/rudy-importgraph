using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Mapping()
    {
        var f = new Fixture(); var p = PeImage.Parse(f.Data); Equal(p.Map(0x1100), 0x300); Equal(p.Map(0x1ff0, 16), 0x11f0); Throws<InputException>(() => p.Map(uint.MaxValue));
        f.U32(f.SectionTable + 8, 0x3000); Throws<InputException>(() => PeImage.Parse(f.Data));
        f = new Fixture(); f.U16(0x86, 2); Array.Copy(f.Data, f.SectionTable, f.Data, f.SectionTable + 40, 40); Throws<InputException>(() => PeImage.Parse(f.Data));
    }
}