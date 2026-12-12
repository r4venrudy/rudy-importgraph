public sealed class Temp : IDisposable
{
    public string Root { get; } = Directory.CreateTempSubdirectory("importgraph-").FullName;
    public string Put(string name, byte[] data) { string path = Path.Combine(Root, name); File.WriteAllBytes(path, data); return path; }
    public void Dispose() { Directory.Delete(Root, true); }
}
