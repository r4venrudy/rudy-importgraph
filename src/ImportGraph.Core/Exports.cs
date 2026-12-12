namespace Rudy.ImportGraph;

public sealed partial class PeImage
{
    private void ReadExports()
    {
        var dir = Directory(0); if (dir.Rva == 0) return; if (dir.Size < 40) throw new InputException("truncated export directory"); int p = Map(dir.Rva, 40);
        uint basis = bytes.U32(p + 16), functions = bytes.U32(p + 20), names = bytes.U32(p + 24), addresses = bytes.U32(p + 28), nameTable = bytes.U32(p + 32), ordinals = bytes.U32(p + 36);
        if (functions > Limits.Symbols || names > Limits.Symbols || names > 0 && functions == 0) throw new InputException("export table exceeds profile");
        if (functions > 0) Map(addresses, checked((int)functions * 4)); if (names > 0) { Map(nameTable, checked((int)names * 4)); Map(ordinals, checked((int)names * 2)); }
        var aliases = new Dictionary<uint, List<string>>(); var seen = new HashSet<string>(StringComparer.Ordinal); string? previousName = null;
        for (uint i = 0; i < names; i++) { uint index = bytes.U16(Map(ordinals + i * 2, 2)); if (index >= functions) throw new InputException("export name ordinal outside address table"); string name = RvaText(bytes.U32(Map(nameTable + i * 4, 4))); if (previousName != null && StringComparer.Ordinal.Compare(previousName, name) >= 0) throw new InputException("export name pointers are not sorted"); previousName = name; if (name.Length == 0 || !seen.Add(name)) throw new InputException("empty or duplicate exported name"); if (!aliases.TryGetValue(index, out var list)) aliases[index] = list = []; list.Add(name); }
        var exports = new List<ExportSymbol>();
        for (uint i = 0; i < functions; i++)
        {
            uint address = bytes.U32(Map(addresses + i * 4, 4)); if (address == 0) { if (aliases.ContainsKey(i)) throw new InputException("export name refers to an empty ordinal slot"); continue; }
            if ((ulong)basis + i > uint.MaxValue) throw new InputException("export ordinal overflows");
            string? forward = null;
            if (address >= dir.Rva && (ulong)address < (ulong)dir.Rva + dir.Size) { forward = RvaText(address, (int)((ulong)dir.Rva + dir.Size - address)); if (forward.Length == 0) throw new InputException("empty export forwarder"); }
            if (forward == null && !VirtualRva(address)) throw new InputException("export address outside virtual image");
            exports.Add(new(basis + i, aliases.TryGetValue(i, out var list) ? list.Order(StringComparer.Ordinal).ToArray() : [], address, forward));
        }
        Exports = exports.ToArray();
    }
}
