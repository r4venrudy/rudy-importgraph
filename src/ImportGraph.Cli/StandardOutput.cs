using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Text;
namespace Rudy.ImportGraph.Cli;

public static partial class App
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int handle);
    private static int RunStandard(string[] args)
    {
        try
        {
            IntPtr handle = OperatingSystem.IsWindows() ? GetStdHandle(-11) : new IntPtr(1);
            if (handle == IntPtr.Zero || handle == new IntPtr(-1)) throw new IOException("standard output is unavailable");
            using var safe = new SafeFileHandle(handle, ownsHandle: false);
            using var stream = new FileStream(safe, FileAccess.Write, 4096, isAsync: false);
            using var writer = new StreamWriter(stream, new UTF8Encoding(false), 4096, leaveOpen: true) { AutoFlush = true };
            return Run(args, writer, Console.Error);
        }
        catch (IOException error) { Console.Error.WriteLine("importgraph: " + error.Message); return 2; }
    }
}
