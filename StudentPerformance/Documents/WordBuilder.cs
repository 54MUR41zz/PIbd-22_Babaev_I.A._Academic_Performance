using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace StudentPerformance.Documents;

public sealed class WordBuilder : IDisposable
{
    private const double TwipsPerCentimeter = 567;
    private const string HeaderFillColor = "D9E2F3";

    private readonly MemoryStream documentStream = new();
    private readonly WordprocessingDocument document;
    private readonly Body body = new();

    public WordBuilder()
    {
        document = WordprocessingDocument.Create(documentStream, WordprocessingDocumentType.Document);
        MainDocumentPart mainPart = document.AddMainDocumentPart();
        mainPart.Document = new Document(body);
    }

    public WordBuilder AddHeading(string text, int fontSize = 14)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        RunProperties headingProperties = new(new Bold(), new FontSize { Val = (fontSize * 2).ToString() });
        ParagraphProperties paragraphProperties = new(new SpacingBetweenLines { Before = "240", After = "120" });

        body.Append(new Paragraph(paragraphProperties, new Run(headingProperties, CreateText(text))));

        return this;
    }

    public WordBuilder AddText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        ParagraphProperties paragraphProperties = new(new SpacingBetweenLines { After = "120" });

        body.Append(new Paragraph(paragraphProperties, new Run(CreateText(text))));

        return this;
    }

    public WordBuilder AddTable(
        IReadOnlyList<string> headers,
        IEnumerable<IReadOnlyList<string>> rows,
        IReadOnlyList<double> columnWidthsCm)
    {
        if (headers.Count == 0)
        {
            throw new ArgumentException("Таблица должна содержать хотя бы одну колонку.");
        }

        if (columnWidthsCm.Count != headers.Count)
        {
            throw new ArgumentException("Число ширин колонок не совпадает с числом заголовков.");
        }

        List<IReadOnlyList<string>> dataRows = rows.ToList();
        if (dataRows.Any(row => row.Count != headers.Count))
        {
            throw new ArgumentException("Число ячеек в строке не совпадает с числом колонок.");
        }

        List<int> columnWidths = columnWidthsCm
            .Select(width => (int)(width * TwipsPerCentimeter))
            .ToList();

        List<TableRow> tableRows = new[] { headers }
            .Concat(dataRows)
            .Select(cells => CreateRow(cells, columnWidths))
            .ToList();

        TableRow headerRow = tableRows.First();
        HighlightHeaderRow(headerRow);

        Table table = new(
            CreateTableProperties(),
            new TableGrid(columnWidths.Select(width => new GridColumn { Width = width.ToString() })));

        table.Append(headerRow);
        foreach (TableRow dataRow in tableRows.Skip(1))
        {
            table.Append(dataRow);
        }

        body.Append(table);
        body.Append(new Paragraph());

        return this;
    }

    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        document.MainDocumentPart!.Document.Save();
        document.Dispose();
        File.WriteAllBytes(filePath, documentStream.ToArray());
    }

    public void Dispose()
    {
        document.Dispose();
        documentStream.Dispose();
    }

    private static Text CreateText(string text)
    {
        return new Text(text) { Space = SpaceProcessingModeValues.Preserve };
    }

    private static TableProperties CreateTableProperties()
    {
        return new TableProperties(
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 },
                new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }),
            new TableLayout { Type = TableLayoutValues.Fixed });
    }

    private static TableRow CreateRow(IReadOnlyList<string> cells, IReadOnlyList<int> columnWidths)
    {
        IEnumerable<TableCell> tableCells = cells.Select((text, index) => new TableCell(
            new TableCellProperties(
                new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = columnWidths[index].ToString() }),
            new Paragraph(new Run(CreateText(text)))));

        return new TableRow(tableCells);
    }

    private static void HighlightHeaderRow(TableRow headerRow)
    {
        foreach (Run run in headerRow.Descendants<Run>().ToList())
        {
            run.PrependChild(new RunProperties(new Bold()));
        }

        foreach (TableCellProperties cellProperties in headerRow.Descendants<TableCellProperties>().ToList())
        {
            cellProperties.Append(new Shading
            {
                Val = ShadingPatternValues.Clear,
                Color = "auto",
                Fill = HeaderFillColor
            });
        }
    }
}
