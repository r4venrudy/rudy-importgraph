using Rudy.ImportGraph;
using System.Reflection.PortableExecutable;
using System.Text.Json;
public static partial class Tests
{
    public static void AdversarialValidation()
    {
        foreach (bool bits in new[] { true, false }) { var f = new Fixture(bits); using var reader = new PEReader(new MemoryStream(f.Data)); var image = PeImage.Parse(f.Data); Equal((ushort)reader.PEHeaders.CoffHeader.Machine, image.Machine); Equal(reader.PEHeaders.SectionHeaders[0].PointerToRawData, (int)image.Sections[0].RawOffset); Equal(reader.PEHeaders.PEHeader!.ImageBase, image.ImageBase); }
        var real = PeImage.Parse(File.ReadAllBytes(typeof(PeImage).Assembly.Location)); Check(real.Managed); Check(real.AnyCpu);
        var samples = new List<byte[]> { new Fixture().Data }; var imports = new Fixture(); imports.Import("base.dll", "Add"); samples.Add(imports.Data); var exports = new Fixture(); exports.Export("Add", forward: "core.Add"); samples.Add(exports.Data);
        var random = new Random(172904); for (int i = 0; i < 1500; i++) { byte[] data = (byte[])samples[random.Next(samples.Count)].Clone(); for (int j = 0; j < 1 + i % 4; j++) data[random.Next(data.Length)] = (byte)random.Next(256); try { PeImage.Parse(data); } catch (InputException) { } Check(true); }
        foreach (int size in new[] { 0, 1, 2, 59, 63, 64, 127, 128, 151, 200, 375, 399, 511, 512, 1023, 4096, 8703 }) { byte[] data = samples[0][..size]; Throws<InputException>(() => PeImage.Parse(data)); }
        var mismatch = new Fixture(); mismatch.U16(0x84, 0x14c); Throws<InputException>(() => PeImage.Parse(mismatch.Data));
        var large = new Fixture(); Array.Resize(ref large.Data, 0x40200); large.U32(large.SectionTable + 8, 0x40000); large.U32(large.SectionTable + 16, 0x40000); large.U32(large.Opt + 56, 0x41000); uint descriptor = 0x1100, name = 0x1200, hint = 0x2000, thunks = 0x3000; System.Text.Encoding.ASCII.GetBytes("base.dll\0").CopyTo(large.Data, large.Offset(name)); large.Data[large.Offset(hint) + 2] = (byte)'X';
        for (int i = 0; i < 2; i++) { int p = large.Offset(descriptor) + (i * 20); large.U32(p, thunks); large.U32(p + 12, name); large.U32(p + 16, thunks); }
        for (int i = 0; i < 10000; i++) large.U64(large.Offset(thunks) + i * 8, hint); large.Directory(1, descriptor, 60); Throws<InputException>(() => PeImage.Parse(large.Data));
        var app = new Fixture(); app.Import("base.dll", "Add"); var forward = new Fixture(); forward.Export("Add", forward: "core.Add"); var target = new Fixture(false); target.Export(); var report = Analyzer.Audit(new[] { new PackageImage("app.exe", PeImage.Parse(app.Data)), new PackageImage("base.dll", PeImage.Parse(forward.Data)), new PackageImage("core.dll", PeImage.Parse(target.Data)) }); Check(report.Findings.Any(f => f.Code == "forwarder-architecture-mismatch"));
        report = Analyzer.Audit(new[] { new PackageImage("app.exe", PeImage.Parse(app.Data)), new PackageImage("base.dll", PeImage.Parse(forward.Data)) }, new[] { "core.dll" }); Check(report.Edges.Any(e => e.Status == "external-forwarder")); Check(report.Findings.Any(f => f.Code == "external-dependency"));
        using (var doc = JsonDocument.Parse(Renderers.Sarif(report))) { var result = doc.RootElement.GetProperty("runs")[0].GetProperty("results")[0]; Check(result.TryGetProperty("ruleId", out _)); Check(!result.TryGetProperty("rule_id", out _)); Check(result.GetProperty("locations")[0].GetProperty("physicalLocation").GetProperty("artifactLocation").TryGetProperty("uri", out _)); }
        var self = new Fixture(); self.Import("orphan.dll", "Self"); self.Export("Self"); var clean = new Fixture(); var scoped = Analyzer.Audit(new[] { new PackageImage("clean.dll", PeImage.Parse(clean.Data)), new PackageImage("orphan.dll", PeImage.Parse(self.Data)) }, entry: "clean.dll"); Equal(scoped.Cycles.Length, 0);
        using var tmp = new Temp(); string file = tmp.Put("snapshot.json", System.Text.Encoding.UTF8.GetBytes("{\"schema\":\"x\",\"schema\":\"y\"}")); Throws<InputException>(() => Reports.Compare(file, file));
        int status = Rudy.ImportGraph.Cli.App.Run(new[] { "--version" }, new BrokenOutput(), new StringWriter()); Equal(status, 2);
    }
    private sealed class BrokenOutput : StringWriter { public override void WriteLine(string? value) => throw new IOException("fixture broken output"); }
}
