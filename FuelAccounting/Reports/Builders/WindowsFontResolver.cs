using PdfSharp.Fonts;

namespace FuelAccounting.Reports.Builders;

public class WindowsFontResolver : IFontResolver
{
    public string DefaultFontName => "Arial";

    public byte[] GetFont(string faceName)
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), GetFileName(faceName));
        return File.ReadAllBytes(path);
    }

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        var name = familyName.ToLowerInvariant() switch
        {
            "arial" => isBold ? "arialbd" : "arial",
            "consolas" => "consola",
            "courier new" => "cour",
            _ => "arial"
        };
        return new FontResolverInfo(name);
    }

    private static string GetFileName(string faceName) => faceName switch
    {
        "arial" => "arial.ttf",
        "arialbd" => "arialbd.ttf",
        "consola" => "consola.ttf",
        "cour" => "cour.ttf",
        _ => "arial.ttf"
    };
}