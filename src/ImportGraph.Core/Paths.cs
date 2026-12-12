namespace Rudy.ImportGraph;

public static partial class Analyzer
{
    public static Dictionary<string, string[]> ShortestPaths(string start, IEnumerable<DependencyEdge> edges)
    {
        var adjacency = edges.GroupBy(e => e.From, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.Select(e => e.To).Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.Ordinal).ToArray(), StringComparer.OrdinalIgnoreCase);
        var result = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase) { { start, [start] } }; var queue = new Queue<string>(); queue.Enqueue(start);
        while (queue.TryDequeue(out var item)) if (adjacency.TryGetValue(item, out var next)) foreach (var name in next) if (!result.ContainsKey(name)) { result[name] = [.. result[item], name]; queue.Enqueue(name); }
        return result.OrderBy(r => r.Key, StringComparer.Ordinal).ToDictionary(r => r.Key, r => r.Value, StringComparer.Ordinal);
    }
}
