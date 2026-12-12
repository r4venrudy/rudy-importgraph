using Rudy.ImportGraph;
public static partial class Tests
{
    public static void SymbolBinding() { var f = new Fixture(); f.Export("Add", 7); var p = PeImage.Parse(f.Data); Check(p.FindExport(new("Add", null)) != null); Check(p.FindExport(new("add", null)) == null); Check(p.FindExport(new(null, 7)) != null); Check(p.FindExport(new(null, 8)) == null); Throws<InputException>(() => p.FindExport(new(null, null))); }
}