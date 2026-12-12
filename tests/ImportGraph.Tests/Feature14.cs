using Rudy.ImportGraph;
public static partial class Tests
{
    public static void ForwarderResolution() { var a = new Fixture(); a.Export("Add", forward: "core.#7"); var b = new Fixture(); b.Export(null, 7); var first = new PackageImage("base.dll", PeImage.Parse(a.Data)); var second = new PackageImage("core.dll", PeImage.Parse(b.Data)); var index = new Dictionary<string, PackageImage> { { "base.dll", first }, { "core.dll", second } }; Check(Analyzer.ResolveSymbol(first, new("Add", null), index).Resolved); a = new Fixture(); a.Export("Add", forward: "base.Add"); first = new("base.dll", PeImage.Parse(a.Data)); index["base.dll"] = first; Equal(Analyzer.ResolveSymbol(first, new("Add", null), index).Error, "forwarder cycle"); }
}