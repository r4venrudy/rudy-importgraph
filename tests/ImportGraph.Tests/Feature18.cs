using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Cycles() { var edges = new[] { new DependencyEdge("a.dll", "b.dll", false, "package"), new DependencyEdge("b.dll", "a.dll", false, "package") }; var c = Analyzer.FindCycles(new[] { "a.dll", "b.dll" }, edges); Equal(c.Length, 1); Equal(c[0].Length, 2); Equal(Analyzer.FindCycles(new[] { "a.dll" }, Array.Empty<DependencyEdge>()).Length, 0); }
}