using Rudy.ImportGraph;
public static partial class Tests
{
    public static void BoundedBytes()
    {
        var b = new Bytes(new byte[] { 1, 2, 3, 4, 0, 65, 0 }); Equal(b.U32(0), 0x04030201u); Equal(b.Text(5, 2), "A");
        Throws<InputException>(() => b.U64(0)); Throws<InputException>(() => b.Span(-1, 1)); Throws<InputException>(() => b.Text(0, 3));
        Throws<InputException>(() => new Bytes(new byte[] { 255, 0 }).Text(0, 2));
    }
}