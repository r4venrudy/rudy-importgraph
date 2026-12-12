using System.Buffers.Binary;
using System.Text;
public sealed partial class Fixture
{
    public byte[] Data = new byte[0x2200]; public readonly bool Is64; public uint Next = 0x1100;
    public int Opt => 0x98; public int DirectoryStart => Opt + (Is64 ? 112 : 96); public int SectionTable => Opt + (Is64 ? 240 : 224);
    public Fixture(bool is64 = true, ushort? machine = null)
    {
        Is64 = is64; U16(0, 0x5a4d); U32(60, 0x80); U32(0x80, 0x4550); U16(0x84, machine ?? (is64 ? (ushort)0x8664 : (ushort)0x14c)); U16(0x86, 1); U16(0x94, (ushort)(is64 ? 240 : 224)); U16(0x96, 0x2022); U16(Opt, (ushort)(is64 ? 0x20b : 0x10b));
        if (is64) U64(Opt + 24, 0x140000000); else U32(Opt + 28, 0x400000);
        U32(Opt + 32, 0x1000); U32(Opt + 36, 0x200); U32(Opt + 56, 0x3000); U32(Opt + 60, 0x200); U16(Opt + 68, 3); U16(Opt + 70, 0x160); U32(DirectoryStart - 4, 16);
        Encoding.ASCII.GetBytes(".rdata").CopyTo(Data, SectionTable); U32(SectionTable + 8, 0x2000); U32(SectionTable + 12, 0x1000); U32(SectionTable + 16, 0x2000); U32(SectionTable + 20, 0x200); U32(SectionTable + 36, 0x40000040);
    }
    public void U16(int p, ushort v) => BinaryPrimitives.WriteUInt16LittleEndian(Data.AsSpan(p), v);
    public void U32(int p, uint v) => BinaryPrimitives.WriteUInt32LittleEndian(Data.AsSpan(p), v);
    public void U64(int p, ulong v) => BinaryPrimitives.WriteUInt64LittleEndian(Data.AsSpan(p), v);
    public int Offset(uint rva) => (int)rva - 0x1000 + 0x200;
    public uint Alloc(int size) { uint value = Next; Next += (uint)size; if (Next > 0x3000) throw new Exception("fixture exhausted"); return value; }
    public uint Text(string value) { var data = Encoding.ASCII.GetBytes(value + "\0"); uint rva = Alloc(data.Length); data.CopyTo(Data, Offset(rva)); return rva; }
    public void Directory(int index, uint rva, uint size) { U32(DirectoryStart + index * 8, rva); U32(DirectoryStart + index * 8 + 4, size); }
}
