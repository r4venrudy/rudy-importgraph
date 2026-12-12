using Rudy.ImportGraph;
namespace Rudy.ImportGraph.Cli;
public static partial class App {
 public static int Main(string[] args)=>Run(args,Console.Out,Console.Error);
 public static int Run(string[] args,TextWriter output,TextWriter error) {
  if(args.SequenceEqual(new[]{"--version"})) {output.WriteLine("importgraph "+BuildInfo.Version);return 0;}
  error.WriteLine("importgraph: use --version");return 2;
 }
}
