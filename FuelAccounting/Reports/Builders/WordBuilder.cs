using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

public class WordBuilder
{
    private readonly Body _body = new();

    public WordBuilder AddHeading(string text)
    {
        var run = new Run(new RunProperties(new Bold()), new Text(text));
        _body.Append(new Paragraph(run));
        return this;
    }

    public WordBuilder AddTable(IList<string> headers, IEnumerable<IList<string>> rows, IList<int> widths)
    {
        var table = new Table(new TableProperties(new TableBorders(
            new TopBorder { Val = BorderValues.Single },
            new BottomBorder { Val = BorderValues.Single },
            new LeftBorder { Val = BorderValues.Single },
            new RightBorder { Val = BorderValues.Single },
            new InsideHorizontalBorder { Val = BorderValues.Single },
            new InsideVerticalBorder { Val = BorderValues.Single })));

        table.Append(new TableGrid(widths.Select(w => new GridColumn { Width = w.ToString() })));
        table.Append(CreateRow(headers, widths, bold: true));
        table.Append(rows.Select(r => CreateRow(r, widths, bold: false)));

        _body.Append(table);
        return this;
    }

    private static TableRow CreateRow(IList<string> values, IList<int> widths, bool bold)
    {
        var row = new TableRow();
        row.Append(values.Select((v, i) => new TableCell(
            new TableCellProperties(new TableCellWidth
            {
                Type = TableWidthUnitValues.Dxa,
                Width = widths[i].ToString()
            }),
            new Paragraph(new Run(bold ? new RunProperties(new Bold()) : null, new Text(v))))));
        return row;
    }

    public void Save(string path)
    {
        using var doc = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document);
        doc.AddMainDocumentPart().Document = new Document(_body);
    }
}