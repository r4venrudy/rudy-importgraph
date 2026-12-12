namespace Rudy.ImportGraph;

public static partial class Analyzer
{
    public static Finding[] Hardening(PackageImage module)
    {
        var result = new List<Finding>(); var image = module.Image;
        if ((image.DllCharacteristics & 0x100) == 0) result.Add(new("dep-not-declared", Severity.Warning, module.Name, "NX_COMPAT is not declared in the PE header; runtime policy is not evaluated"));
        if ((image.DllCharacteristics & 0x40) == 0) result.Add(new("aslr-not-declared", Severity.Warning, module.Name, "DYNAMIC_BASE is not declared in the PE header"));
        if ((image.Characteristics & 1) != 0 && (image.DllCharacteristics & 0x40) != 0) result.Add(new("aslr-relocations-stripped", Severity.Warning, module.Name, "DYNAMIC_BASE is declared while RELOCS_STRIPPED is set"));
        foreach (var section in image.Sections) if ((section.Characteristics & 0xa0000000) == 0xa0000000) result.Add(new("writable-executable-section", Severity.Warning, module.Name, $"Section {section.Name} declares both writable and executable permissions"));
        return result.ToArray();
    }
}
