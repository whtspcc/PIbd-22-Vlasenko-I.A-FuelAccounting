using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using Color = System.Drawing.Color;
using PdfSharp.Fonts;
using PdfSharp.Snippets.Font;

namespace FuelAccounting.Reports.Builders;

public class PdfBuilder
{
    static PdfBuilder()
    {
        if (GlobalFontSettings.FontResolver == null)
        {
            GlobalFontSettings.FontResolver = new WindowsFontResolver();
        }
    }

    private readonly Document _document = new();
    private readonly Section _section;

    public PdfBuilder()
    {
        var normal = _document.Styles["Normal"];
        normal.Font.Name = "Arial";
        normal.Font.Size = 11;

        var heading = _document.Styles["Heading1"];
        heading.Font.Name = "Arial";
        heading.Font.Size = 16;
        heading.Font.Bold = true;

        _section = _document.AddSection();
        _section.PageSetup.PageFormat = PageFormat.A4;
    }


    public PdfBuilder AddHeading(string text)
    {
        _section.AddParagraph(text, "Heading1");
        return this;
    }

    public PdfBuilder AddText(string text)
    {
        _section.AddParagraph(text);
        return this;
    }

    public PdfBuilder AddPieChart(IReadOnlyList<KeyValuePair<string, double>> slices, string imagePath)
    {
        DrawPie(slices, imagePath);

        var image = _section.AddImage(imagePath);
        image.Width = Unit.FromCentimeter(12);
        image.LockAspectRatio = true;

        foreach (var slice in slices)
        {
            _section.AddParagraph($"{slice.Key}: {slice.Value:F1} л");
        }

        return this;
    }

    public void Save(string path)
    {
        var renderer = new PdfDocumentRenderer(true) { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(path);
    }

    private static void DrawPie(IReadOnlyList<KeyValuePair<string, double>> slices, string path)
    {
        var total = slices.Sum(s => s.Value);
        if (total <= 0)
        {
            throw new InvalidOperationException("Нет данных для диаграммы");
        }

        var palette = new[]
        {
            Color.SteelBlue, Color.Orange, Color.Gray,
            Color.Gold, Color.MediumSeaGreen, Color.IndianRed
        };

        using var bitmap = new Bitmap(600, 400);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.White);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        float startAngle = 0;
        for (int i = 0; i < slices.Count; i++)
        {
            var sweep = (float)(slices[i].Value / total * 360);
            using var brush = new SolidBrush(palette[i % palette.Length]);
            graphics.FillPie(brush, 50, 25, 300, 300, startAngle, sweep);
            startAngle += sweep;
        }

        bitmap.Save(path, ImageFormat.Png);
    }
}