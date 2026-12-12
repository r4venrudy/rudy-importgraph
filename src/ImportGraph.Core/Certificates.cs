namespace Rudy.ImportGraph;

public sealed partial class PeImage
{
    private void ReadCertificates()
    {
        var dir = Directories[4]; if (dir.Rva == 0 && dir.Size == 0) return;
        if (dir.Rva == 0 || dir.Size < 8 || dir.Rva % 8 != 0 || (ulong)dir.Rva + dir.Size > (ulong)bytes.Length) throw new InputException("invalid certificate table file extent");
        if (Sections.Any(s => Overlap(dir.Rva, dir.Size, s.RawOffset, s.RawSize)) || dir.Rva < HeaderSize) throw new InputException("certificate table overlaps mapped image bytes");
        ulong position = dir.Rva, end = position + dir.Size; int records = 0;
        while (position < end)
        {
            if (end - position < 8 || ++records > 4096) throw new InputException("invalid certificate table record count or tail"); uint size = bytes.U32((long)position); if (size < 8 || position + size > end) throw new InputException("invalid certificate record length");
            ulong padded = ((ulong)size + 7) & ~7ul; if (position + padded > end) throw new InputException("truncated certificate record padding"); position += padded;
        }
        CertificateRecords = records;
    }
}
