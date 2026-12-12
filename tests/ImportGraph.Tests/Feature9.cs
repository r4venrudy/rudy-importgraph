using Rudy.ImportGraph;
public static partial class Tests
{
    public static void DelayImports() { foreach (bool bits in new[] { true, false }) { var f = new Fixture(bits); f.Import("late.dll", "Run", delay: true); var p = PeImage.Parse(f.Data); Check(p.Imports[0].Delay); Equal(p.Imports[0].Symbols[0].Name, "Run"); } }
}