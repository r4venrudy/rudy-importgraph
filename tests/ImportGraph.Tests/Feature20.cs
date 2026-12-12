using Rudy.ImportGraph;
public static partial class Tests
{
    public static void Certificates() { var f = new Fixture(); Array.Resize(ref f.Data, 0x2210); f.U32(0x2200, 12); f.U16(0x2204, 0x200); f.U16(0x2206, 2); f.Directory(4, 0x2200, 16); Equal(PeImage.Parse(f.Data).CertificateRecords, 1); f.U32(0x2200, 7); Throws<InputException>(() => PeImage.Parse(f.Data)); f.Directory(4, 0x200, 16); Throws<InputException>(() => PeImage.Parse(f.Data)); }
}