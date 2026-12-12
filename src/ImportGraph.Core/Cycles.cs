namespace Rudy.ImportGraph;

public static partial class Analyzer
{
    public static string[][] FindCycles(IEnumerable<string> names, IEnumerable<DependencyEdge> edges)
    {
        var vertices = names.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.Ordinal).ToArray(); if (vertices.Length > Limits.Files) throw new InputException("cycle analysis exceeds module limit");
        var available = vertices.ToHashSet(StringComparer.OrdinalIgnoreCase); var adjacency = edges.Where(e => available.Contains(e.To)).GroupBy(e => e.From, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.Select(e => e.To).Distinct(StringComparer.OrdinalIgnoreCase).ToArray(), StringComparer.OrdinalIgnoreCase);
        var indices = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase); var low = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase); var active = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var stack = new Stack<string>(); var result = new List<string[]>(); int next = 0;
        void Visit(string node)
        {
            indices[node] = low[node] = next++; stack.Push(node); active.Add(node);
            if (adjacency.TryGetValue(node, out var neighbors)) foreach (var neighbor in neighbors) { if (!indices.ContainsKey(neighbor)) { Visit(neighbor); low[node] = Math.Min(low[node], low[neighbor]); } else if (active.Contains(neighbor)) low[node] = Math.Min(low[node], indices[neighbor]); }
            if (low[node] != indices[node]) return; var component = new List<string>(); string value; do { value = stack.Pop(); active.Remove(value); component.Add(value); } while (!value.Equals(node, StringComparison.OrdinalIgnoreCase));
            if (component.Count > 1 || adjacency.GetValueOrDefault(node, []).Contains(node, StringComparer.OrdinalIgnoreCase)) result.Add(component.Order(StringComparer.Ordinal).ToArray());
        }
        foreach (string node in vertices) if (!indices.ContainsKey(node)) Visit(node); return result.OrderBy(c => c[0], StringComparer.Ordinal).ToArray();
    }
}
