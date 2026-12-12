namespace Rudy.ImportGraph;

public sealed partial class PeImage
{
    private void ReadClrFlags() { var dir = Directory(14); if (dir.Rva == 0) return; if (dir.Size < 72) throw new InputException("truncated CLR header"); int p = Map(dir.Rva, 72); if (bytes.U32(p) < 72) throw new InputException("invalid CLR header size"); uint flags = bytes.U32(p + 16); Managed = true; AnyCpu = !Is64 && Machine == 0x14c && (flags & 1) != 0 && (flags & (2u | 0x20000u)) == 0; }
}
