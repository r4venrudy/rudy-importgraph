namespace Rudy.ImportGraph;

public sealed partial class PeImage
{
    private readonly Bytes bytes;
    private PeImage(byte[] data, string name) { bytes = new Bytes((byte[])data.Clone()); Name = name; }
    public string Name { get; }
    public bool Is64 { get; private set; }
    public bool Managed { get; private set; }
    public ushort Machine { get; private set; }
    public ushort Characteristics { get; private set; }
    public ushort DllCharacteristics { get; private set; }
    public ulong ImageBase { get; private set; }
    public uint HeaderSize { get; private set; }
    public uint ImageSize { get; private set; }
    public uint EntryPoint { get; private set; }
    public uint SectionAlignment { get; private set; }
    public uint FileAlignment { get; private set; }
    public SectionInfo[] Sections { get; private set; } = [];
    public DataDirectory[] Directories { get; private set; } = Enumerable.Repeat(new DataDirectory(0, 0), 16).ToArray();
    public ImportModule[] Imports { get; private set; } = [];
    public ExportSymbol[] Exports { get; private set; } = [];
    public int CertificateRecords { get; private set; }
    public bool AnyCpu { get; private set; }
    public string Architecture => AnyCpu ? "anycpu" : Machine switch { 0x14c => "x86", 0x8664 => "x64", 0xaa64 => "arm64", _ => $"machine-0x{Machine:x4}" };
    public static PeImage Parse(byte[] data, string name = "image")
    {
        if (data.Length > Limits.FileBytes) throw new InputException("image exceeds 16 MiB");
        var image = new PeImage(data, name); image.ReadHeaders();
        image.ValidateSections();
        image.ReadImports();
        image.ReadExports();
        image.ReadDelayImports();
        image.BuildExportIndex();
        image.ReadClrFlags();
        image.ReadCertificates();
        // PARSE STEPS
        return image;
    }
    private void ReadHeaders()
    {
        if (bytes.U16(0) != 0x5a4d) throw new InputException("missing DOS MZ signature");
        long pe = bytes.U32(60); if (pe < 64 || bytes.U32(pe) != 0x4550) throw new InputException("invalid PE signature offset");
        Machine = bytes.U16(pe + 4); int sections = bytes.U16(pe + 6), optional = bytes.U16(pe + 20); Characteristics = bytes.U16(pe + 22);
        if (sections < 1 || sections > Limits.Sections) throw new InputException("PE section count outside 1..96");
        long opt = pe + 24; ushort magic = bytes.U16(opt); Is64 = magic == 0x20b;
        if (magic != 0x10b && !Is64) throw new InputException("unsupported PE optional-header magic");
        if ((Machine == 0x14c && Is64) || ((Machine is 0x8664 or 0xaa64) && !Is64) || (Characteristics & 2) == 0) throw new InputException("machine/magic mismatch or non-executable image header");
        int start = Is64 ? 112 : 96; if (optional < start) throw new InputException("truncated PE optional header"); bytes.Span(opt, optional);
        ImageBase = Is64 ? bytes.U64(opt + 24) : bytes.U32(opt + 28); EntryPoint = bytes.U32(opt + 16);
        SectionAlignment = bytes.U32(opt + 32); FileAlignment = bytes.U32(opt + 36); ImageSize = bytes.U32(opt + 56); HeaderSize = bytes.U32(opt + 60); DllCharacteristics = bytes.U16(opt + 70);
        uint count = bytes.U32(opt + start - 4); if (count > 16 || (ulong)start + count * 8u > (uint)optional) throw new InputException("invalid PE data-directory count");
        for (int i = 0; i < count; i++) Directories[i] = new(bytes.U32(opt + start + i * 8), bytes.U32(opt + start + i * 8 + 4));
        long table = opt + optional; if (HeaderSize > bytes.Length || HeaderSize < table + sections * 40L || ImageSize < HeaderSize) throw new InputException("invalid PE header extent");
        Sections = new SectionInfo[sections];
        for (int i = 0; i < sections; i++) { long p = table + i * 40; Sections[i] = new(bytes.Text(p, 8, 8, true), bytes.U32(p + 12), bytes.U32(p + 8), bytes.U32(p + 20), bytes.U32(p + 16), bytes.U32(p + 36)); }
    }
}
