using Rudy.ImportGraph;
public static partial class Tests
{
    public static void OrdinalImports()
    {
        foreach (bool bits in new[] { true, false }) { var f = new Fixture(bits); uint descriptor = f.Import("base.dll", ordinal: 7); var p = PeImage.Parse(f.Data); Equal(p.Imports[0].Symbols[0].Ordinal, (ushort?)7); f.U32(f.Offset(descriptor), 0); Equal(PeImage.Parse(f.Data).Imports[0].Symbols[0].Ordinal, (ushort?)7); f.U32(f.Offset(descriptor) + 4, 1); Throws<InputException>(() => PeImage.Parse(f.Data)); }
    }
}