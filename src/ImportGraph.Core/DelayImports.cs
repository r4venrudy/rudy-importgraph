namespace Rudy.ImportGraph;

public sealed partial class PeImage
{
    private void ReadDelayImports()
    {
        var dir = Directory(13); if (dir.Rva == 0) return; var modules = Imports.ToList();
        for (uint offset = 0; offset + 32 <= dir.Size; offset += 32)
        {
            int p = Map(checked(dir.Rva + offset), 32); uint[] fields = Enumerable.Range(0, 8).Select(i => bytes.U32(p + i * 4)).ToArray(); if (fields.All(v => v == 0)) { Imports = modules.ToArray(); return; }
            if (modules.Count >= Limits.Libraries || fields[0] > 1) throw new InputException("unsupported delay-import attributes or count");
            uint Convert(uint value) { if (fields[0] == 1 || value == 0) return value; if (Is64 || value < ImageBase || (ulong)value - ImageBase > uint.MaxValue) throw new InputException("legacy delay VA cannot map to this PE32 image"); return (uint)((ulong)value - ImageBase); }
            uint name = Convert(fields[1]), lookup = Convert(fields[4] != 0 ? fields[4] : fields[3]);
            if (name == 0 || lookup == 0) throw new InputException("incomplete delay-import descriptor"); string module = RvaText(name); if (module.Length == 0) throw new InputException("empty delay-import module"); modules.Add(new(module, true, ReadThunks(lookup)));
        }
        throw new InputException("delay-import table lacks null terminator");
    }
}
