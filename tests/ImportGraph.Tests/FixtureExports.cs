public sealed partial class Fixture
{
    public void Export(string? symbol = "Add", uint ordinal = 1, string? forward = null)
    {
        uint start = Alloc(40), addresses = Alloc(4), names = Alloc(symbol == null ? 0 : 4), ordinals = Alloc(symbol == null ? 0 : 2); uint text = symbol == null ? 0 : Text(symbol); uint target = forward == null ? 0x1000 : Text(forward); int p = Offset(start);
        U32(p + 16, ordinal); U32(p + 20, 1); U32(p + 24, symbol == null ? 0u : 1u); U32(p + 28, addresses); U32(p + 32, names); U32(p + 36, ordinals); U32(Offset(addresses), target); if (symbol != null) { U32(Offset(names), text); U16(Offset(ordinals), 0); }
        Directory(0, start, Next - start);
    }
}
