namespace Rudy.ImportGraph;

public record SymbolResolution(bool Resolved, bool External, string? Error, string[] ForwardModules);
public sealed partial class PeImage
{
    private readonly Dictionary<string, ExportSymbol> namedExports = new(StringComparer.Ordinal);
    private readonly Dictionary<uint, ExportSymbol> ordinalExports = [];
    private void BuildExportIndex() { foreach (var symbol in Exports) { ordinalExports.Add(symbol.Ordinal, symbol); foreach (string name in symbol.Names) namedExports.Add(name, symbol); } }
    public ExportSymbol? FindExport(ImportSymbol symbol) { if ((symbol.Name == null) == (symbol.Ordinal == null)) throw new InputException("an import requires exactly one name or ordinal"); return symbol.Name != null ? namedExports.GetValueOrDefault(symbol.Name) : ordinalExports.GetValueOrDefault(symbol.Ordinal!.Value); }
}
public static partial class Analyzer
{
    public static SymbolResolution ResolveSymbol(PackageImage target, ImportSymbol symbol, IReadOnlyDictionary<string, PackageImage> index, ISet<string>? external = null)
    {
        var visited = new HashSet<(string, string?, ushort?)>(); var modules = new List<string>();
        for (int depth = 0; depth <= Limits.ForwardDepth; depth++)
        {
            if (!visited.Add((ModuleKey(target.Name), symbol.Name, symbol.Ordinal))) return new(false, false, "forwarder cycle", modules.ToArray());
            var found = target.Image.FindExport(symbol); if (found == null) return new(false, false, "export not found", modules.ToArray());
            if (found.Forwarder == null) return new(true, false, null, modules.ToArray());
            if (depth == Limits.ForwardDepth) return new(false, false, "forwarder depth exceeds 32", modules.ToArray());
            string forward = found.Forwarder; int dot = forward.LastIndexOf('.'); if (dot < 1 || dot == forward.Length - 1) return new(false, false, "invalid forwarder syntax", modules.ToArray());
            string key; try { key = ModuleKey(forward[..dot]); } catch (InputException) { return new(false, false, "forwarder module outside basename profile", modules.ToArray()); }
            string name = forward[(dot + 1)..];
            if (name[0] == '#') { if (!ushort.TryParse(name.AsSpan(1), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out ushort ordinal)) return new(false, false, "invalid forwarder ordinal", modules.ToArray()); symbol = new(null, ordinal); } else symbol = new(name, null);
            modules.Add(key);
            if (!index.ContainsKey(key) && external?.Contains(key) == true) return new(false, true, null, modules.ToArray());
            if (!index.TryGetValue(key, out var next)) return new(false, false, "forwarder dependency missing: " + key, modules.ToArray()); target = next;
        }
        throw new InputException("unreachable forwarder state");
    }
}
