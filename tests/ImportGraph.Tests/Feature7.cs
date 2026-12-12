using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Exports() { var f = new Fixture(); f.Export("Add", 7); var p = PeImage.Parse(f.Data); Equal(p.Exports.Length, 1); Equal(p.Exports[0].Ordinal, 7u); Equal(p.Exports[0].Names[0], "Add"); f = new Fixture(); f.Export(null, 42); Equal(PeImage.Parse(f.Data).Exports[0].Names.Length, 0); }
}