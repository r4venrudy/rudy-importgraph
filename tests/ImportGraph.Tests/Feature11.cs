using Rudy.ImportGraph;
public static partial class Tests
{
    public static void PackageInventory() { using var tmp = new Temp(); Throws<InputException>(() => Inventory.Read(tmp.Root)); tmp.Put("a.DLL", new Fixture().Data); tmp.Put("ignored.txt", new byte[] { 1 }); Equal(Inventory.Read(tmp.Root).Length, 1); tmp.Put("bad.exe", new byte[4]); Throws<InputException>(() => Inventory.Read(tmp.Root)); }
}