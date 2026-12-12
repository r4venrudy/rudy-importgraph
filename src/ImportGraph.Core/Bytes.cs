using System.Buffers.Binary;
using System.Text;
namespace Rudy.ImportGraph;

public sealed class Bytes(byte[] data)
{
    public int Length => data.Length;
    public ReadOnlySpan<byte> Span(long offset, int size)
    {
        if (offset < 0 || size < 0 || offset > data.Length - size) throw new InputException("byte range lies outside the image");
        return data.AsSpan((int)offset, size);
    }
    public ushort U16(long offset) => BinaryPrimitives.ReadUInt16LittleEndian(Span(offset, 2));
    public uint U32(long offset) => BinaryPrimitives.ReadUInt32LittleEndian(Span(offset, 4));
    public ulong U64(long offset) => BinaryPrimitives.ReadUInt64LittleEndian(Span(offset, 8));
    public string Text(long offset, int available, int maximum = Limits.Text, bool fixedField = false)
    {
        int count = Math.Min(available, maximum); var bytes = Span(offset, count); int end = bytes.IndexOf((byte)0);
        if (end < 0) { if (!fixedField) throw new InputException("unterminated or oversized PE string"); end = count; }
        foreach (byte value in bytes[..end]) if (value < 32 || value > 126) throw new InputException("PE string is outside the ASCII profile");
        return Encoding.ASCII.GetString(bytes[..end]);
    }
}
