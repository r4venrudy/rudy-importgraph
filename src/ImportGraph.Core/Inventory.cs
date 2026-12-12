namespace Rudy.ImportGraph;

public static class Inventory
{
    public static PackageImage[] Read(string directory)
    {
        string root = Path.GetFullPath(directory);
        if (!System.IO.Directory.Exists(root) || (File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0) throw new InputException("package root must be a real directory");
        var candidates = new List<string>(); int entries = 0;
        foreach (string path in System.IO.Directory.EnumerateFileSystemEntries(root))
        {
            if (++entries > Limits.DirectoryEntries) throw new InputException("package directory exceeds entry budget");
            string suffix = Path.GetExtension(path); if (!suffix.Equals(".dll", StringComparison.OrdinalIgnoreCase) && !suffix.Equals(".exe", StringComparison.OrdinalIgnoreCase)) continue;
            var attributes = File.GetAttributes(path); if ((attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0) throw new InputException("PE package members must be regular files, not links or directories");
            candidates.Add(path); if (candidates.Count > Limits.Files) throw new InputException("package exceeds 256 PE files");
        }
        if (candidates.Count == 0) throw new InputException("no PE .dll or .exe files found"); long total = 0; var result = new List<PackageImage>(); int symbols = 0;
        foreach (string path in candidates.Order(StringComparer.Ordinal))
        {
            var info = new FileInfo(path); long size = info.Length; if (size < 1 || size > Limits.FileBytes || (total += size) > Limits.TotalBytes) throw new InputException("package file or aggregate byte limit exceeded");
            DateTime modified = info.LastWriteTimeUtc;
            byte[] data;
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length != size) throw new InputException("package file changed while opening"); data = new byte[(int)size]; stream.ReadExactly(data); if (stream.ReadByte() != -1) throw new InputException("package file grew during read");
            }
            var after = new FileInfo(path); if (after.Length != size || after.LastWriteTimeUtc != modified || (after.Attributes & FileAttributes.ReparsePoint) != 0) throw new InputException("package file changed during read");
            string name = Path.GetFileName(path); var image = PeImage.Parse(data, name);
            symbols += image.Exports.Length + image.Imports.Sum(m => m.Symbols.Length); if (symbols > Limits.TotalSymbols) throw new InputException("aggregate symbol budget exceeded"); result.Add(new(name, image));
        }
        return result.ToArray();
    }
}
