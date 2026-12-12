namespace Rudy.ImportGraph;

public sealed partial class PeImage
{
    private void ValidateSections()
    {
        static bool Power(uint value) => value != 0 && (value & (value - 1)) == 0;
        if (!Power(SectionAlignment) || !Power(FileAlignment) || FileAlignment > 65536 || (FileAlignment < 512 && SectionAlignment >= 4096) || SectionAlignment < FileAlignment || (SectionAlignment < 4096 && SectionAlignment != FileAlignment)) throw new InputException("unsupported PE alignment");
        if (HeaderSize % FileAlignment != 0 || ImageSize % SectionAlignment != 0) throw new InputException("unaligned image/header size");
        foreach (var section in Sections)
        {
            if (section.VirtualAddress < HeaderSize || section.RawSize % FileAlignment != 0 || section.VirtualAddress % SectionAlignment != 0 || (section.RawSize != 0 && section.RawOffset % FileAlignment != 0)) throw new InputException("unaligned PE section");
            if ((ulong)section.VirtualAddress + Math.Max(section.VirtualSize, section.RawSize) > ImageSize || (ulong)section.RawOffset + section.RawSize > (ulong)bytes.Length || (section.RawSize != 0 && section.RawOffset < HeaderSize)) throw new InputException("PE section extent outside image");
        }
        for (int i = 0; i < Sections.Length; i++) for (int j = i + 1; j < Sections.Length; j++)
        {
            var a = Sections[i]; var b = Sections[j];
            if (Overlap(a.RawOffset, a.RawSize, b.RawOffset, b.RawSize) || Overlap(a.VirtualAddress, Math.Max(a.VirtualSize, a.RawSize), b.VirtualAddress, Math.Max(b.VirtualSize, b.RawSize))) throw new InputException("overlapping PE sections");
        }
    }
    private static bool Overlap(uint a, uint sizeA, uint b, uint sizeB) => sizeA != 0 && sizeB != 0 && (ulong)a + sizeA > b && (ulong)b + sizeB > a;
    public int Map(uint rva, int size = 1)
    {
        if (size < 0) throw new InputException("negative RVA span");
        if ((ulong)rva + (uint)size <= HeaderSize) return CheckedOffset(rva, size);
        foreach (var section in Sections) if (rva >= section.VirtualAddress && (ulong)rva - section.VirtualAddress + (uint)size <= section.RawSize) return CheckedOffset((ulong)section.RawOffset + rva - section.VirtualAddress, size);
        throw new InputException("RVA is not backed by a unique file range");
    }
    private int CheckedOffset(ulong offset, int size) { if (offset > int.MaxValue) throw new InputException("file offset overflows"); bytes.Span((long)offset, size); return (int)offset; }
    private bool VirtualRva(uint rva) => Sections.Any(s => rva >= s.VirtualAddress && (ulong)rva - s.VirtualAddress < Math.Max(s.VirtualSize, s.RawSize));
    private string RvaText(uint rva, int maximum = Limits.Text)
    {
        int offset = Map(rva), available = 0;
        if (rva < HeaderSize) available = (int)(HeaderSize - rva);
        else foreach (var section in Sections) if (rva >= section.VirtualAddress && (ulong)rva - section.VirtualAddress < section.RawSize) available = (int)(section.RawSize - (rva - section.VirtualAddress));
        return bytes.Text(offset, available, Math.Min(maximum, Limits.Text));
    }
    private DataDirectory Directory(int index) { var value = Directories[index]; if ((value.Rva == 0) != (value.Size == 0)) throw new InputException("partial PE directory extent"); if (value.Rva != 0) { if (value.Size > int.MaxValue) throw new InputException("PE directory is too large"); Map(value.Rva, (int)value.Size); } return value; }
}
