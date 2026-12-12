using Rudy.ImportGraph;
public static partial class Tests
{
    public static void NamedImports()
    {
        foreach (bool bits in new[] { true, false }) { var f = new Fixture(bits); f.Import("base.dll", "Add"); var p = PeImage.Parse(f.Data); Equal(p.Imports.Length, 1); Equal(p.Imports[0].Name, "base.dll"); Equal(p.Imports[0].Symbols[0].Name, "Add"); }
        var bad = new Fixture(); uint descriptor = bad.Import("base.dll", "Add"); bad.Directory(1, descriptor, 20); Throws<InputException>(() => PeImage.Parse(bad.Data));
    }
}