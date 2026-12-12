string root = Path.GetFullPath(args.Length == 1 ? args[0] : throw new ArgumentException("choose an output directory"));
void Save(string scenario, string name, Fixture fixture) { string folder = Path.Combine(root, scenario); Directory.CreateDirectory(folder); string path = Path.Combine(folder, name); if (File.Exists(path)) { if (!File.ReadAllBytes(path).SequenceEqual(fixture.Data)) throw new IOException("refusing to overwrite different fixture: " + path); } else { using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write); stream.Write(fixture.Data); } }
Fixture App(string symbol = "Add") { var value = new Fixture(); value.U16(0x96, 0x22); value.Import("base.dll", symbol); return value; }
var basis = new Fixture(); basis.Export("Add", 7); Save("clean", "app.exe", App()); Save("clean", "base.dll", basis);
Save("broken", "app.exe", App("Missing")); Save("broken", "base.dll", basis);
var forward = new Fixture(); forward.Export("Add", forward: "core.#7"); var target = new Fixture(); target.Export(null, 7); Save("forwarded", "app.exe", App()); Save("forwarded", "base.dll", forward); Save("forwarded", "core.dll", target);
var wrong = new Fixture(false); wrong.Export("Add", 7); Save("wrong-architecture", "app.exe", App()); Save("wrong-architecture", "base.dll", wrong);
Console.WriteLine("Generated/verified nine inert metadata fixtures in four scenarios");
