namespace Rudy.ImportGraph;

public static partial class Renderers
{
    public static string Sarif(AuditReport report)
    {
        var codes = report.Findings.Select(f => f.Code).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var rules = codes.Select(code => new Dictionary<string, object> { { "id", code }, { "shortDescription", new { text = code } } }).ToArray();
        var results = report.Findings.Select(f => new { ruleId = f.Code, level = f.Severity == Severity.Error ? "error" : f.Severity == Severity.Warning ? "warning" : "note", message = new { text = f.Message }, locations = new[] { new { physicalLocation = new { artifactLocation = new { uri = Uri.EscapeDataString(f.Module) } } } } }).ToArray();
        return System.Text.Json.JsonSerializer.Serialize(new Dictionary<string, object> { { "$schema", "https://json.schemastore.org/sarif-2.1.0.json" }, { "version", "2.1.0" }, { "runs", new[] { new { tool = new { driver = new { name = "Rudy ImportGraph", version = BuildInfo.Version, rules } }, results } } } }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }
}
