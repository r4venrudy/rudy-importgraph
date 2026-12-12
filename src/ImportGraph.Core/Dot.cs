using System.Text;
namespace Rudy.ImportGraph;

public static partial class Renderers
{
    public static string Dot(AuditReport report)
    {
        static string Quote(string value) => "\"" + value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal).Replace("\r", "\\r", StringComparison.Ordinal).Replace("\n", "\\n", StringComparison.Ordinal) + "\"";
        var text = new StringBuilder("digraph ImportGraph {\n  rankdir=LR;\n"); foreach (var module in report.Modules) text.AppendLine($"  {Quote(module.Name)} [label={Quote(module.Name + " / " + module.Architecture)}];"); foreach (var edge in report.Edges) text.AppendLine($"  {Quote(edge.From)} -> {Quote(edge.To)} [label={Quote((edge.Delay ? "delay / " : "") + edge.Status)}];"); text.Append('}'); return text.ToString();
    }
}
