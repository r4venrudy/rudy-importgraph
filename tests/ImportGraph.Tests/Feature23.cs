using Rudy.ImportGraph;
public static partial class Tests
{
    public static void CliContracts() { using var tmp = new Temp(); tmp.Put("a.dll", new Fixture().Data); int Run(params string[] args) => Rudy.ImportGraph.Cli.App.Run(args, new StringWriter(), new StringWriter()); Equal(Run("--version"), 0); Equal(Run("audit", "--root", tmp.Root, "--format", "json"), 0); Equal(Run("audit", "--root", tmp.Root, "--bad"), 2); Equal(Run("audit", "--root", tmp.Root, "--root", tmp.Root), 2); Equal(Run("audit", "--root", tmp.Root, "--fail-on", "bad"), 2); var f = new Fixture(); f.Import("missing.dll", "X"); tmp.Put("a.dll", f.Data); Equal(Run("audit", "--root", tmp.Root), 1); Equal(Run("audit", "--root", tmp.Root, "--fail-on", "never"), 0); }
}