using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using SheetColor = DocumentFormat.OpenXml.Spreadsheet.Color;
using SheetFont = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace StudentPerformance.Documents;

public sealed class ExcelBuilder : IDisposable
{
    private const uint DefaultStyle = 0;
    private const uint TitleStyle = 1;
    private const uint TableHeaderStyle = 2;
    private const uint TableTextStyle = 3;
    private const uint TableNumberStyle = 4;
    private const uint TotalRowStyle = 5;

    private readonly MemoryStream documentStream = new();
    private readonly SpreadsheetDocument document;
    private readonly WorksheetPart worksheetPart;
    private readonly SheetData sheetData = new();

    private IReadOnlyList<double> columnWidths = [];
    private uint nextRowIndex = 1;
    private int lastTableColumnCount;

    public ExcelBuilder(string sheetName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sheetName);

        document = SpreadsheetDocument.Create(documentStream, SpreadsheetDocumentType.Workbook);
        WorkbookPart workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();
        worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        workbookPart.AddNewPart<WorkbookStylesPart>().Stylesheet = CreateStylesheet();
        workbookPart.Workbook.AppendChild(new Sheets(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = sheetName
        }));
    }

    public ExcelBuilder SetColumnWidths(IReadOnlyList<double> widths)
    {
        if (widths.Any(width => width <= 0))
        {
            throw new ArgumentException("Ширина колонки должна быть положительным числом.");
        }

        columnWidths = widths;

        return this;
    }

    public ExcelBuilder AddTitle(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        AppendRow([text], TitleStyle, TitleStyle);

        return this;
    }

    public ExcelBuilder AddText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        AppendRow([text], DefaultStyle, DefaultStyle);

        return this;
    }

    public ExcelBuilder AddEmptyRow()
    {
        nextRowIndex++;

        return this;
    }

    public ExcelBuilder AddTable(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows)
    {
        if (headers.Count == 0)
        {
            throw new ArgumentException("Таблица должна содержать хотя бы одну колонку.");
        }

        if (columnWidths.Count != 0 && columnWidths.Count != headers.Count)
        {
            throw new ArgumentException("Число ширин колонок не совпадает с числом заголовков.");
        }

        List<IReadOnlyList<object?>> dataRows = rows.ToList();
        int invalidRowIndex = dataRows.FindIndex(row => row.Count != headers.Count);
        if (invalidRowIndex >= 0)
        {
            throw new ArgumentException(
                $"В строке {invalidRowIndex + 1} число ячеек не совпадает с числом колонок ({headers.Count}).");
        }

        lastTableColumnCount = headers.Count;
        AppendRow(headers, TableHeaderStyle, TableHeaderStyle);
        foreach (IReadOnlyList<object?> dataRow in dataRows)
        {
            AppendRow(dataRow, TableTextStyle, TableNumberStyle);
        }

        return this;
    }

    public ExcelBuilder AddTotalRow(IReadOnlyList<object?> cells)
    {
        if (lastTableColumnCount == 0)
        {
            throw new InvalidOperationException("Строку «Итого» можно добавить только после таблицы.");
        }

        if (cells.Count != lastTableColumnCount)
        {
            throw new ArgumentException(
                $"Строка «Итого» должна содержать {lastTableColumnCount} ячеек, передано {cells.Count}.");
        }

        AppendRow(cells, TotalRowStyle, TotalRowStyle);

        return this;
    }

    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        Worksheet worksheet = new();
        if (columnWidths.Count > 0)
        {
            worksheet.Append(CreateColumns());
        }

        worksheet.Append(sheetData);
        worksheetPart.Worksheet = worksheet;

        document.Dispose();
        File.WriteAllBytes(filePath, documentStream.ToArray());
    }

    public void Dispose()
    {
        document.Dispose();
        documentStream.Dispose();
    }

    private static string GetColumnName(int columnIndex)
    {
        string columnName = string.Empty;
        int number = columnIndex + 1;

        while (number > 0)
        {
            int remainder = (number - 1) % 26;
            columnName = (char)('A' + remainder) + columnName;
            number = (number - 1) / 26;
        }

        return columnName;
    }

    private static bool IsNumber(object? value)
    {
        return value is int or long or double or decimal;
    }

    private static Cell CreateCell(int columnIndex, uint rowIndex, object? value, uint styleIndex)
    {
        Cell cell = new()
        {
            CellReference = $"{GetColumnName(columnIndex)}{rowIndex}",
            StyleIndex = styleIndex
        };

        if (IsNumber(value))
        {
            cell.DataType = CellValues.Number;
            cell.CellValue = new CellValue(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
        }
        else if (value is not null)
        {
            cell.DataType = CellValues.InlineString;
            cell.InlineString = new InlineString(
                new Text(value.ToString() ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });
        }

        return cell;
    }

    private static Border CreateThinBorder()
    {
        return new Border(
            new LeftBorder(new SheetColor { Auto = true }) { Style = BorderStyleValues.Thin },
            new RightBorder(new SheetColor { Auto = true }) { Style = BorderStyleValues.Thin },
            new TopBorder(new SheetColor { Auto = true }) { Style = BorderStyleValues.Thin },
            new BottomBorder(new SheetColor { Auto = true }) { Style = BorderStyleValues.Thin },
            new DiagonalBorder());
    }

    private static Alignment CreateAlignment(HorizontalAlignmentValues horizontal, VerticalAlignmentValues vertical)
    {
        return new Alignment { Horizontal = horizontal, Vertical = vertical, WrapText = true };
    }

    private static Stylesheet CreateStylesheet()
    {
        Fonts fonts = new(
            new SheetFont(new FontSize { Val = 11D }, new FontName { Val = "Calibri" }),
            new SheetFont(new Bold(), new FontSize { Val = 11D }, new FontName { Val = "Calibri" }),
            new SheetFont(new Bold(), new FontSize { Val = 14D }, new FontName { Val = "Calibri" }));

        Fills fills = new(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
            new Fill(new PatternFill(
                new ForegroundColor { Rgb = "FFD9E2F3" },
                new BackgroundColor { Indexed = 64U })
            {
                PatternType = PatternValues.Solid
            }));

        Borders borders = new(
            new Border(
                new LeftBorder(),
                new RightBorder(),
                new TopBorder(),
                new BottomBorder(),
                new DiagonalBorder()),
            CreateThinBorder());

        CellFormats cellFormats = new(
            new CellFormat(),
            new CellFormat { FontId = 2U, ApplyFont = true },
            new CellFormat(CreateAlignment(HorizontalAlignmentValues.Center, VerticalAlignmentValues.Center))
            {
                FontId = 1U,
                FillId = 2U,
                BorderId = 1U,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            },
            new CellFormat(CreateAlignment(HorizontalAlignmentValues.Left, VerticalAlignmentValues.Top))
            {
                BorderId = 1U,
                ApplyBorder = true,
                ApplyAlignment = true
            },
            new CellFormat(CreateAlignment(HorizontalAlignmentValues.Center, VerticalAlignmentValues.Top))
            {
                BorderId = 1U,
                ApplyBorder = true,
                ApplyAlignment = true
            },
            new CellFormat(CreateAlignment(HorizontalAlignmentValues.Left, VerticalAlignmentValues.Top))
            {
                FontId = 1U,
                BorderId = 1U,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true
            });

        return new Stylesheet(fonts, fills, borders, cellFormats);
    }

    private Columns CreateColumns()
    {
        return new Columns(columnWidths.Select((width, index) => new Column
        {
            Min = (uint)(index + 1),
            Max = (uint)(index + 1),
            Width = width,
            CustomWidth = true
        }));
    }

    private void AppendRow(IEnumerable<object?> values, uint textStyle, uint numberStyle)
    {
        Row row = new() { RowIndex = nextRowIndex };
        int columnIndex = 0;

        foreach (object? value in values)
        {
            uint styleIndex = IsNumber(value) ? numberStyle : textStyle;
            row.Append(CreateCell(columnIndex, nextRowIndex, value, styleIndex));
            columnIndex++;
        }

        sheetData.Append(row);
        nextRowIndex++;
    }
}
