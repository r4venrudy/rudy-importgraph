using System.Security.Cryptography;
namespace Rudy.ImportGraph;

public sealed partial class PeImage
{
    public int FileSize => bytes.Length;
    public string Sha256 => Convert.ToHexStringLower(SHA256.HashData(bytes.Span(0, bytes.Length)));
}
