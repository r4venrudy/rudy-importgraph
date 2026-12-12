namespace Rudy.ImportGraph;
public record SymbolResolution(bool Resolved,bool External,string? Error,string[] ForwardModules);
public sealed partial class PeImage {
 private readonly Dictionary<string,ExportSymbol> namedExports=new(StringComparer.Ordinal);
 private readonly Dictionary<uint,ExportSymbol> ordinalExports=[];
 private void BuildExportIndex(){foreach(var symbol in Exports){ordinalExports.Add(symbol.Ordinal,symbol);foreach(string name in symbol.Names)namedExports.Add(name,symbol);}}
 public ExportSymbol? FindExport(ImportSymbol symbol){if((symbol.Name==null)==(symbol.Ordinal==null))throw new InputException("an import requires exactly one name or ordinal");return symbol.Name!=null?namedExports.GetValueOrDefault(symbol.Name):ordinalExports.GetValueOrDefault(symbol.Ordinal!.Value);}
}
public static partial class Analyzer {
 public static SymbolResolution ResolveSymbol(PackageImage target,ImportSymbol symbol,IReadOnlyDictionary<string,PackageImage> index){
  var found=target.Image.FindExport(symbol);if(found==null)return new(false,false,"export not found",[]);
  if(found.Forwarder!=null)return new(false,false,"forwarded export needs further resolution",[]);
  return new(true,false,null,[]);
 }
}
