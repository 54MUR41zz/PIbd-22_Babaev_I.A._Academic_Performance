using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace StudentPerformance.Documents;

public sealed class PdfBuilder
{
    private const string FontName = "Arial";

    private static readonly MigraDoc.DocumentObjectModel.Color[] SliceColors =
    [
        Colors.SeaGreen,
        Colors.SteelBlue,
        Colors.Goldenrod,
        Colors.IndianRed,
        Colors.MediumPurple,
        Colors.Teal
    ];

    private readonly Document document = new();
    private readonly Section section;

    public PdfBuilder()
    {
        document.Styles[StyleNames.Normal]!.Font.Name = FontName;
        document.Styles[StyleNames.Normal]!.Font.Size = 11;
        section = document.AddSection();
    }

    public PdfBuilder AddTitle(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        section.AddParagraph(text, StyleNames.Heading1);

        return this;
    }

    public PdfBuilder AddText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        section.AddParagraph(text);

        return this;
    }

    public PdfBuilder AddPieChart(IReadOnlyList<PieSlice> slices)
    {
        if (slices.Count == 0)
        {
            throw new ArgumentException("Для диаграммы нужен хотя бы один сектор.");
        }

        var chart = section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(15);
        chart.Height = Unit.FromCentimeter(10);
        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

        var series = chart.SeriesCollection.AddSeries();
        series.HasDataLabel = true;
        for (int index = 0; index < slices.Count; index++)
        {
            var point = series.Add(slices[index].Value);
            point.FillFormat.Color = SliceColors[index % SliceColors.Length];
        }

        var labels = chart.XValues.AddXSeries();
        labels.Add(slices.Select(slice => slice.Label).ToArray());
        chart.RightArea.AddLegend();

        return this;
    }

    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        PdfDocumentRenderer renderer = new() { Document = document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(filePath);
    }
}
