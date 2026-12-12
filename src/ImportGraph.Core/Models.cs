namespace Rudy.ImportGraph;

public static class BuildInfo { public const string Version = "0.1.0-preview"; }
public sealed class InputException(string message) : Exception(message);
public static class Limits
{
    public const int FileBytes = 16 * 1024 * 1024, TotalBytes = 128 * 1024 * 1024, Files = 256, DirectoryEntries = 8192, Sections = 96, Symbols = 16384, TotalSymbols = 100000, Libraries = 512, Text = 512, ForwardDepth = 32, JsonBytes = 8 * 1024 * 1024;
}
public record DataDirectory(uint Rva, uint Size);
public record SectionInfo(string Name, uint VirtualAddress, uint VirtualSize, uint RawOffset, uint RawSize, uint Characteristics);
public record ImportSymbol(string? Name, ushort? Ordinal);
public record ImportModule(string Name, bool Delay, ImportSymbol[] Symbols);
public record ExportSymbol(uint Ordinal, string[] Names, uint Rva, string? Forwarder);
public enum Severity { Info, Warning, Error }
public record Finding(string Code, Severity Severity, string Module, string Message);
public record DependencyEdge(string From, string To, bool Delay, string Status);
public record ImageNode(string Name, string Sha256, long Bytes, string Architecture, bool Managed, bool Dll, ushort DllCharacteristics, SectionInfo[] Sections, ImportModule[] Imports, ExportSymbol[] Exports, int CertificateRecords);
public record AuditReport(string Schema, ImageNode[] Modules, DependencyEdge[] Edges, Finding[] Findings, string[][] Cycles, Dictionary<string, string[]> Paths);
public record PackageImage(string Name, PeImage Image);
public sealed partial class PeImage { }
