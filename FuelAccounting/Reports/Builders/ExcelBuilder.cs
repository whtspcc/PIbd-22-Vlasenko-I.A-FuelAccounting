using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace FuelAccounting.Reports.Builders;

public class ExcelBuilder
{
    private const uint StyleNormal = 0;
    private const uint StyleBold = 1;
    private const uint StyleBordered = 2;
    private const uint StyleHeader = 3;
    private const uint StyleTotal = 4;

    private readonly SheetData _sheetData = new();
    private readonly Columns _columns = new();
    private uint _rowIndex = 1;

    public ExcelBuilder AddHeading(string text)
    {
        AppendRow(new[] { CreateTextCell($"A{_rowIndex}", text, StyleBold) });
        return this;
    }

    public ExcelBuilder SetColumnWidths(IList<double> widths)
    {
        for (int i = 0; i < widths.Count; i++)
        {
            _columns.Append(new Column
            {
                Min = (uint)(i + 1),
                Max = (uint)(i + 1),
                Width = widths[i],
                CustomWidth = true
            });
        }
        return this;
    }

    public ExcelBuilder AddTable(IList<string> headers, IEnumerable<IList<string>> rows)
    {
        AppendRow(CreateTextCells(headers, StyleHeader));

        foreach (var row in rows)
        {
            if (row.Count != headers.Count)
            {
                throw new ArgumentException(
                    $"Строка содержит {row.Count} значений, ожидается {headers.Count}");
            }

            AppendRow(CreateTextCells(row, StyleBordered));
        }

        return this;
    }

    public ExcelBuilder AddTotalRow(string label, IList<double?> totals)
    {
        var cells = new List<Cell> { CreateTextCell($"A{_rowIndex}", label, StyleTotal) };

        for (int i = 0; i < totals.Count; i++)
        {
            if (totals[i] is double value)
            {
                cells.Add(CreateNumberCell($"{ColumnName(i)}{_rowIndex}", value, StyleTotal));
            }
        }

        AppendRow(cells);
        return this;
    }

    public void Save(string path)
    {
        using var document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);

        var workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();

        var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = CreateStylesheet();
        stylesPart.Stylesheet.Save();

        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        var worksheet = new Worksheet();
        if (_columns.HasChildren)
        {
            worksheet.Append(_columns);
        }
        worksheet.Append(_sheetData);
        worksheetPart.Worksheet = worksheet;
        worksheetPart.Worksheet.Save();

        var sheets = workbookPart.Workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Отчет"
        });
        workbookPart.Workbook.Save();
    }

    private void AppendRow(IEnumerable<Cell> cells)
    {
        var row = new Row { RowIndex = _rowIndex };
        row.Append(cells);
        _sheetData.Append(row);
        _rowIndex++;
    }

    private List<Cell> CreateTextCells(IEnumerable<string> values, uint style)
    {
        return values
            .Select((value, i) => CreateTextCell($"{ColumnName(i)}{_rowIndex}", value, style))
            .ToList();
    }

    private static Cell CreateTextCell(string reference, string text, uint style)
    {
        return new Cell
        {
            CellReference = reference,
            DataType = CellValues.InlineString,
            InlineString = new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve }),
            StyleIndex = style
        };
    }

    private static Cell CreateNumberCell(string reference, double value, uint style)
    {
        return new Cell
        {
            CellReference = reference,
            CellValue = new CellValue(value.ToString(CultureInfo.InvariantCulture)),
            StyleIndex = style
        };
    }

    private static string ColumnName(int index)
    {
        var name = string.Empty;
        index++;
        while (index > 0)
        {
            var remainder = (index - 1) % 26;
            name = (char)('A' + remainder) + name;
            index = (index - 1) / 26;
        }
        return name;
    }

    private static Stylesheet CreateStylesheet()
    {
        var fonts = new Fonts(
            new Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
            new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" }));

        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
            new Fill(new PatternFill(new ForegroundColor { Rgb = "FFDCE6F1" })
            {
                PatternType = PatternValues.Solid
            }));

        var thin = BorderStyleValues.Thin;
        var borders = new Borders(
            new Border(),
            new Border(
                new LeftBorder { Style = thin },
                new RightBorder { Style = thin },
                new TopBorder { Style = thin },
                new BottomBorder { Style = thin },
                new DiagonalBorder()));

        var cellFormats = new CellFormats(
            new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },                 // 0: обычный
            new CellFormat { FontId = 1, FillId = 0, BorderId = 0 },                 // 1: жирный
            new CellFormat { FontId = 0, FillId = 0, BorderId = 1 },                 // 2: с границами
            new CellFormat                                                           // 3: шапка
            {
                FontId = 1,
                FillId = 2,
                BorderId = 1,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center }
            },
            new CellFormat { FontId = 1, FillId = 0, BorderId = 1 });                // 4: итого

        var stylesheet = new Stylesheet();
        stylesheet.Append(fonts, fills, borders, cellFormats);
        return stylesheet;
    }
}