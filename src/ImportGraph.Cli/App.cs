using System.Text;
using Rudy.ImportGraph;
namespace Rudy.ImportGraph.Cli;

public static partial class App
{
    public static int Main(string[] args) => RunStandard(args);
    private const string Help = "Rudy ImportGraph / offline PE dependency audits\nimportgraph audit --root DIR [--entry app.exe] [--external DLL] [--format text|json|sarif|dot] [--fail-on error|warning|never]\nimportgraph compare --before before.json --after after.json [--format text|json]\nExit 0: clear, 1: findings/drift gate, 2: invalid input or output. Requires .NET 10. External DLL exports are not verified.";
    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        try
        {
            if (args.Length == 0 || args.SequenceEqual(new[] { "--help" })) { output.WriteLine(Help); output.Flush(); return 0; }
            if (args.SequenceEqual(new[] { "--version" })) { output.WriteLine("importgraph " + BuildInfo.Version); output.Flush(); return 0; }
            string command = args[0]; if (command != "audit" && command != "compare") throw new InputException("expected audit or compare; see --help");
            var options = new Dictionary<string, string>(StringComparer.Ordinal); var external = new List<string>();
            for (int i = 1; i < args.Length; i++) { string key = args[i]; if (!new[] { "--root", "--entry", "--external", "--format", "--fail-on", "--before", "--after" }.Contains(key) || i + 1 == args.Length) throw new InputException("unknown or incomplete option: " + key); string value = args[++i]; if (key == "--external") { if (external.Count >= Limits.Libraries) throw new InputException("too many external module options"); external.Add(value); } else if (!options.TryAdd(key, value)) throw new InputException("duplicate option: " + key); }
            string Get(string name) => options.GetValueOrDefault(name) ?? throw new InputException("required option: " + name);
            string format = options.GetValueOrDefault("--format", "text"), level = options.GetValueOrDefault("--fail-on", "error");
            if (level != "error" && level != "warning" && level != "never") throw new InputException("--fail-on must be error, warning or never");
            string rendered; int status;
            if (command == "audit")
            {
                if (options.ContainsKey("--before") || options.ContainsKey("--after")) throw new InputException("snapshot options require compare");
                if (format is not ("text" or "json" or "sarif" or "dot")) throw new InputException("unknown report format");
                var report = Analyzer.Audit(Inventory.Read(Get("--root")), external, options.GetValueOrDefault("--entry"));
                rendered = format switch
                {
                    "json" => Reports.Serialize(report),
                    "sarif" => Renderers.Sarif(report),
                    "dot" => Renderers.Dot(report),
                    // FORMATS
                    "text" => RenderText(report),
                    _ => throw new InputException("format not available in this source revision")
                };
                status = level == "never" ? 0 : report.Findings.Any(f => f.Severity >= (level == "warning" ? Severity.Warning : Severity.Error)) ? 1 : 0;
            }
            else
            {
                if (external.Count != 0 || options.Keys.Any(k => k is "--root" or "--entry" or "--fail-on")) throw new InputException("audit options are not valid for compare");
                if (format is not ("text" or "json")) throw new InputException("compare supports text or json"); var report = Reports.Compare(Get("--before"), Get("--after")); rendered = format == "json" ? Reports.Serialize(report) : $"Package drift: {report.Changed}; changed modules: {report.Modules.Length}; finding additions: {report.AddedFindings.Length}; removals: {report.RemovedFindings.Length}"; status = report.Changed ? 1 : 0;
            }
            output.WriteLine(rendered); output.Flush(); return status;
        }
        catch (Exception exception) when (exception is InputException or IOException or UnauthorizedAccessException or System.Security.SecurityException) { error.WriteLine("importgraph: " + exception.Message); return 2; }
    }
    private static string RenderText(AuditReport report) { var text = new StringBuilder($"PE package audit: {report.Modules.Length} modules; {report.Edges.Length} edges; {report.Findings.Length} findings\n"); foreach (var module in report.Modules) text.AppendLine($"{module.Name}  {module.Architecture}  SHA256:{module.Sha256}"); foreach (var finding in report.Findings) text.AppendLine($"{finding.Severity.ToString().ToLowerInvariant()} {finding.Code} [{finding.Module}] {finding.Message}"); return text.ToString().TrimEnd(); }
}
