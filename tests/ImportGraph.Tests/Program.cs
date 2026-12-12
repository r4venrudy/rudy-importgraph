using Rudy.ImportGraph;
try
{
    Tests.Equal(BuildInfo.Version, "0.1.0-preview");
    Tests.BoundedBytes();
    Tests.Headers();
    Tests.Mapping();
    Tests.NamedImports();
    Tests.OrdinalImports();
    Tests.Exports();
    Tests.ForwardedExports();
    Tests.DelayImports();
    Tests.LegacyDelay();
    Tests.PackageInventory();
    Tests.ModuleGraph();
    Tests.SymbolBinding();
    Tests.ForwarderResolution();
    Tests.Architectures();
    Tests.ExternalModules();
    Tests.EntryClosure();
    Tests.Cycles();
    Tests.Hardening();
    Tests.Certificates();
    Tests.Identities();
    Tests.SnapshotComparison();
    Tests.CliContracts();
    Tests.Sarif();
    Tests.Dot();
    Tests.AdversarialValidation();
    // FEATURES
    Console.WriteLine($"{Tests.Count} checks passed"); return 0;
}
catch (Exception error) { Console.Error.WriteLine(error); return 1; }
public static partial class Tests
{
    public static int Count;
    public static void Check(bool condition, string message = "assertion failed") { Count++; if (!condition) throw new Exception(message); }
    public static void Equal<T>(T left, T right) => Check(EqualityComparer<T>.Default.Equals(left, right), $"{left} != {right}");
    public static void Throws<T>(Action action) where T : Exception { Count++; try { action(); } catch (T) { return; } throw new Exception("expected " + typeof(T).Name); }
}
