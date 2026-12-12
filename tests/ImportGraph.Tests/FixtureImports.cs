public sealed partial class Fixture
{
    public uint Import(string module, string? symbol = null, ushort? ordinal = null, bool delay = false, bool legacy = false)
    {
        int width = Is64 ? 8 : 4; uint name = Text(module), hint = 0;
        if (symbol != null) { hint = Alloc(2); Text(symbol); }
        uint thunk = Alloc(width * 2); ulong value = ordinal.HasValue ? (Is64 ? 0x8000000000000000ul : 0x80000000ul) | ordinal.Value : hint;
        if (Is64) U64(Offset(thunk), value); else U32(Offset(thunk), (uint)value);
        uint descriptor = Alloc(delay ? 64 : 40); int p = Offset(descriptor);
        if (delay) { uint convert(uint v) => legacy ? v + 0x400000 : v; U32(p, legacy ? 0u : 1u); U32(p + 4, convert(name)); U32(p + 12, convert(thunk)); U32(p + 16, convert(thunk)); Directory(13, descriptor, 64); }
        else { U32(p, thunk); U32(p + 12, name); U32(p + 16, thunk); Directory(1, descriptor, 40); }
        return descriptor;
    }
}
