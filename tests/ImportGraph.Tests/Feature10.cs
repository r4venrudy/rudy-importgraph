using Rudy.ImportGraph;
public static partial class Tests
{
    public static void LegacyDelay() { var f = new Fixture(false); f.Import("late.dll", "Run", delay: true, legacy: true); Equal(PeImage.Parse(f.Data).Imports[0].Name, "late.dll"); f = new Fixture(true); f.Import("late.dll", "Run", delay: true, legacy: true); Throws<InputException>(() => PeImage.Parse(f.Data)); }
}