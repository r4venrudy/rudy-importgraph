namespace Rudy.ImportGraph;

public static partial class Analyzer
{
    public static string ModuleKey(string name)
    {
        if (name.Length == 0 || name.Length > 255 || name[0] == '.' || name.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-'))) throw new InputException("module name is outside the flat ASCII basename profile");
        string key = name.ToLowerInvariant(); if (!key.Contains('.')) key += ".dll";
        if (!key.EndsWith(".dll", StringComparison.Ordinal) && !key.EndsWith(".exe", StringComparison.Ordinal)) throw new InputException("unsupported dependency filename suffix"); return key;
    }
    public static AuditReport Audit(IReadOnlyList<PackageImage> images, IReadOnlyList<string>? external = null, string? entry = null)
    {
        if (images.Count < 1 || images.Count > Limits.Files) throw new InputException("invalid package image count");
        var index = new Dictionary<string, PackageImage>(StringComparer.Ordinal);
        foreach (var image in images) { string key = ModuleKey(image.Name); if (!index.TryAdd(key, image)) throw new InputException("case-colliding package module names"); }
        var findings = new List<Finding>(); var edges = new HashSet<DependencyEdge>();
        var externalSet = new HashSet<string>((external ?? []).Select(ModuleKey), StringComparer.Ordinal);
        foreach (var image in images.OrderBy(i => i.Name, StringComparer.Ordinal)) foreach (var library in image.Image.Imports)
        {
            string key = ModuleKey(library.Name);
            if (!index.ContainsKey(key) && externalSet.Contains(key)) { edges.Add(new(image.Name, library.Name, library.Delay, "external")); findings.Add(new("external-dependency", Severity.Info, image.Name, $"External dependency explicitly allowed without symbol verification: {library.Name}")); continue; }
            if (!index.TryGetValue(key, out var target)) { edges.Add(new(image.Name, library.Name, library.Delay, "missing")); findings.Add(new("missing-module", Severity.Error, image.Name, $"Missing package dependency: {library.Name}")); continue; }
            edges.Add(new(image.Name, target.Name, library.Delay, "package"));
            if (!image.Image.AnyCpu && !target.Image.AnyCpu && image.Image.Machine != target.Image.Machine) { bool known = image.Image.Machine is 0x14c or 0x8664 or 0xaa64 && target.Image.Machine is 0x14c or 0x8664 or 0xaa64; findings.Add(new("architecture-mismatch", known ? Severity.Error : Severity.Info, image.Name, $"{image.Image.Architecture} imports {target.Image.Architecture} module {target.Name}; hybrid/emulated loading is not modeled")); }
            foreach (var symbol in library.Symbols)
            {
                var resolution = ResolveSymbol(target, symbol, index, externalSet); string previous = target.Name; foreach (string forwarded in resolution.ForwardModules)
                {
                    string next = index.TryGetValue(forwarded, out var provider) ? provider.Name : forwarded; bool isExternal = provider == null && externalSet.Contains(forwarded); edges.Add(new(previous, next, library.Delay, isExternal ? "external-forwarder" : "forwarder"));
                    if (isExternal) findings.Add(new("external-dependency", Severity.Info, image.Name, "Forwarded export reaches an explicitly allowed external module without symbol verification: " + forwarded));
                    if (provider != null && index.TryGetValue(ModuleKey(previous), out var from) && !from.Image.AnyCpu && !provider.Image.AnyCpu && from.Image.Machine != provider.Image.Machine) { bool known = from.Image.Machine is 0x14c or 0x8664 or 0xaa64 && provider.Image.Machine is 0x14c or 0x8664 or 0xaa64; findings.Add(new("forwarder-architecture-mismatch", known ? Severity.Error : Severity.Info, image.Name, $"Forwarder {previous} -> {next} crosses machine types; hybrid/emulated loading is not modeled")); }
                    previous = next;
                }
                if (!resolution.Resolved && !resolution.External) findings.Add(new("unresolved-symbol", Severity.Error, image.Name, $"{library.Name}!{symbol.Name ?? ("#" + symbol.Ordinal)}: {resolution.Error}"));
            }
        }
        string[][] cycles = []; var paths = new Dictionary<string, string[]>(StringComparer.Ordinal);
        if (entry != null) { string key = ModuleKey(entry); if (!index.TryGetValue(key, out var start)) throw new InputException("entry module is not in the package"); paths = ShortestPaths(start.Name, edges); }
        cycles = FindCycles(images.Select(i => i.Name), edges); foreach (var cycle in cycles) findings.Add(new("dependency-cycle", Severity.Info, cycle[0], "Strongly connected dependency component: " + string.Join(", ", cycle)));
        foreach (var image in images) findings.AddRange(Hardening(image));
        var modules = images.OrderBy(i => i.Name, StringComparer.Ordinal).Select(i => new ImageNode(i.Name, i.Image.Sha256, i.Image.FileSize, i.Image.Architecture, i.Image.Managed, (i.Image.Characteristics & 0x2000) != 0, i.Image.DllCharacteristics, i.Image.Sections, i.Image.Imports, i.Image.Exports, i.Image.CertificateRecords)).ToArray();
        if (entry != null) { var reachable = paths.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase); modules = modules.Where(n => reachable.Contains(n.Name)).ToArray(); edges = edges.Where(e => reachable.Contains(e.From)).ToHashSet(); cycles = cycles.Where(c => c.Any(reachable.Contains)).ToArray(); findings = findings.Where(f => reachable.Contains(f.Module)).ToList(); }
        return new("rudy.importgraph.audit/v1", modules, edges.Distinct().OrderBy(e => e.From, StringComparer.Ordinal).ThenBy(e => e.To, StringComparer.Ordinal).ThenBy(e => e.Delay).ToArray(), findings.Distinct().OrderBy(f => f.Module, StringComparer.Ordinal).ThenBy(f => f.Code, StringComparer.Ordinal).ThenBy(f => f.Message, StringComparer.Ordinal).ToArray(), cycles, paths);
    }
}
