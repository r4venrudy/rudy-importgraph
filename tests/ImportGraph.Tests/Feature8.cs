using Rudy.ImportGraph;
public static partial class Tests
{
    public static void ForwardedExports() { var f = new Fixture(); f.Export("Add", forward: "core.Add"); Equal(PeImage.Parse(f.Data).Exports[0].Forwarder, "core.Add"); f = new Fixture(); f.Export("Add", forward: "core.#7"); Equal(PeImage.Parse(f.Data).Exports[0].Forwarder, "core.#7"); }
}