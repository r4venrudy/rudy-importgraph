using System.Text.Json;
using System.Text.Json.Serialization;
namespace Rudy.ImportGraph;

public record ModuleChange(string Kind, string Name, string? BeforeSha256, string? AfterSha256);
public record SnapshotDifference(string Schema, bool Changed, ModuleChange[] Modules, Finding[] AddedFindings, Finding[] RemovedFindings);
public static class Reports
{
    public static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower, WriteIndented = true, Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower) } };
    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Json);
    public static SnapshotDifference Compare(string before, string after)
    {
        var left = Read(before); var right = Read(after); var changes = new List<ModuleChange>();
        foreach (string name in left.Modules.Keys.Union(right.Modules.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal)) { string? a = left.Modules.GetValueOrDefault(name), b = right.Modules.GetValueOrDefault(name); if (a == b) continue; changes.Add(new(a == null ? "added" : b == null ? "removed" : "changed", name, a, b)); }
        var added = right.Findings.Except(left.Findings).OrderBy(f => f.Module, StringComparer.Ordinal).ThenBy(f => f.Code, StringComparer.Ordinal).ThenBy(f => f.Message, StringComparer.Ordinal).ToArray();
        var removed = left.Findings.Except(right.Findings).OrderBy(f => f.Module, StringComparer.Ordinal).ThenBy(f => f.Code, StringComparer.Ordinal).ThenBy(f => f.Message, StringComparer.Ordinal).ToArray();
        return new("rudy.importgraph.diff/v1", changes.Count != 0 || added.Length != 0 || removed.Length != 0, changes.ToArray(), added, removed);
    }
    private record Snapshot(Dictionary<string, string> Modules, HashSet<Finding> Findings);
    private static Snapshot Read(string path)
    {
        using var stream = File.OpenRead(path); if (stream.Length > Limits.JsonBytes) throw new InputException("snapshot exceeds eight MiB"); using var memory = new MemoryStream(); byte[] buffer = new byte[65536]; int got;
        while ((got = stream.Read(buffer)) > 0) { if (memory.Length + got > Limits.JsonBytes) throw new InputException("snapshot grew beyond limit"); memory.Write(buffer, 0, got); }
        try
        {
            using var doc = JsonDocument.Parse(memory.ToArray(), new JsonDocumentOptions { MaxDepth = 64 }); ValidateUnique(doc.RootElement); var root = doc.RootElement;
            if (Text(root, "schema") != "rudy.importgraph.audit/v1") throw new InputException("unsupported snapshot schema"); var rows = Required(root, "modules"); if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() < 1 || rows.GetArrayLength() > Limits.Files) throw new InputException("invalid snapshot module count"); var modules = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var row in rows.EnumerateArray()) { string name = Analyzer.ModuleKey(Text(row, "name")), digest = Text(row, "sha256"); if (digest.Length != 64 || digest.Any(c => !char.IsAsciiHexDigitLower(c)) || !modules.TryAdd(name, digest)) throw new InputException("invalid or duplicate snapshot module identity"); }
            var findings = new HashSet<Finding>(); var entries = Required(root, "findings"); if (entries.ValueKind != JsonValueKind.Array || entries.GetArrayLength() > Limits.TotalSymbols) throw new InputException("invalid snapshot finding count");
            foreach (var row in entries.EnumerateArray()) { string module = Analyzer.ModuleKey(Text(row, "module")), code = Text(row, "code"), message = Text(row, "message"), level = Text(row, "severity"); if (!modules.ContainsKey(module) || code.Length is < 1 or > 80 || code.Any(c => !(char.IsAsciiLetterOrDigit(c) || c == '-')) || message.Length > 4096 || message.Any(char.IsControl)) throw new InputException("invalid snapshot finding"); Severity severity = level switch { "info" => Severity.Info, "warning" => Severity.Warning, "error" => Severity.Error, _ => throw new InputException("invalid snapshot severity") }; findings.Add(new(code, severity, module, message)); }
            return new(modules, findings);
        }
        catch (JsonException e) { throw new InputException("invalid snapshot JSON: " + e.Message); }
        catch (InvalidOperationException) { throw new InputException("invalid JSON value or string encoding"); }
    }
    private static JsonElement Required(JsonElement parent, string name) { if (parent.ValueKind != JsonValueKind.Object || !parent.TryGetProperty(name, out var value)) throw new InputException("snapshot lacks " + name); return value; }
    private static string Text(JsonElement parent, string name) { var value = Required(parent, name); if (value.ValueKind != JsonValueKind.String || value.GetString() is not string text) throw new InputException("invalid snapshot text: " + name); return text; }
    private static void ValidateUnique(JsonElement item) { if (item.ValueKind == JsonValueKind.Object) { var seen = new HashSet<string>(StringComparer.Ordinal); foreach (var property in item.EnumerateObject()) { if (!seen.Add(property.Name)) throw new InputException("duplicate JSON property"); ValidateUnique(property.Value); } } else if (item.ValueKind == JsonValueKind.Array) foreach (var value in item.EnumerateArray()) ValidateUnique(value); }
}
