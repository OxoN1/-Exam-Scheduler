using System;
using System.IO;
using PdfSharp.Fonts;

public class PdfFontResolver : IFontResolver
{
    readonly string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        if (string.Equals(familyName, "Arial", StringComparison.OrdinalIgnoreCase))
        {
            if (isBold && isItalic) return new FontResolverInfo("ARIAL#BI");
            if (isBold) return new FontResolverInfo("ARIAL#B");
            if (isItalic) return new FontResolverInfo("ARIAL#I");
            return new FontResolverInfo("ARIAL#R");
        }

        // fallback: yönlendir Arial'e (veya baþka bir sistem fontuna)
        return new FontResolverInfo("ARIAL#R");
    }

    public byte[] GetFont(string faceName)
    {
        string file = faceName switch
        {
            "ARIAL#R" => Path.Combine(fontsFolder, "arial.ttf"),
            "ARIAL#B" => Path.Combine(fontsFolder, "arialbd.ttf"),
            "ARIAL#I" => Path.Combine(fontsFolder, "ariali.ttf"),
            "ARIAL#BI" => Path.Combine(fontsFolder, "arialbi.ttf"),
            _ => null
        };

        if (file != null && File.Exists(file))
            return File.ReadAllBytes(file);

        throw new FileNotFoundException($"Beklenen font dosyasý bulunamadý: {file ?? faceName}");
    }
}