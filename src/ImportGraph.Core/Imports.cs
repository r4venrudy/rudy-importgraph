namespace Rudy.ImportGraph;

public sealed partial class PeImage
{
    private int parsedImportSymbols;
    private void ReadImports()
    {
        var dir = Directory(1); if (dir.Rva == 0) return; var modules = new List<ImportModule>();
        for (uint offset = 0; offset + 20 <= dir.Size; offset += 20)
        {
            int p = Map(checked(dir.Rva + offset), 20); uint lookup = bytes.U32(p), stamp = bytes.U32(p + 4), chain = bytes.U32(p + 8), name = bytes.U32(p + 12), iat = bytes.U32(p + 16);
            if ((lookup | stamp | chain | name | iat) == 0) { Imports = modules.ToArray(); return; }
            if (modules.Count >= Limits.Libraries || name == 0 || iat == 0) throw new InputException("invalid or excessive import descriptors");
            if (lookup == 0 && stamp != 0) throw new InputException("bound IAT without an import lookup table is unsupported");
            string module = RvaText(name); if (module.Length == 0) throw new InputException("empty import module name"); modules.Add(new(module, false, ReadThunks(lookup == 0 ? iat : lookup)));
        }
        throw new InputException("import directory lacks a null descriptor");
    }
    private ImportSymbol[] ReadThunks(uint rva)
    {
        int width = Is64 ? 8 : 4; var symbols = new List<ImportSymbol>();
        for (int i = 0; i <= Limits.Symbols; i++)
        {
            ulong address = (ulong)rva + (uint)(i * width); if (address > uint.MaxValue) throw new InputException("import lookup RVA overflows"); int p = Map((uint)address, width); ulong value = Is64 ? bytes.U64(p) : bytes.U32(p);
            if (value == 0) return symbols.ToArray(); if (++parsedImportSymbols > Limits.Symbols) throw new InputException("aggregate image import-symbol budget exceeded"); if (i == Limits.Symbols) throw new InputException("import symbol count exceeds limit"); ulong flag = Is64 ? 0x8000000000000000 : 0x80000000;
            if ((value & flag) != 0) { if ((value & ~(flag | 0xfffful)) != 0) throw new InputException("noncanonical ordinal import"); symbols.Add(new(null, (ushort)value)); continue; }
            if (value > uint.MaxValue - 2) throw new InputException("import name RVA overflows"); Map((uint)value, 2); string name = RvaText((uint)value + 2); if (name.Length == 0) throw new InputException("empty imported symbol"); symbols.Add(new(name, null));
        }
        throw new InputException("unterminated import lookup table");
    }
}
