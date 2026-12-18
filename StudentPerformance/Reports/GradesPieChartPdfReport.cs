using Serilog;
using StudentPerformance.Documents;
using StudentPerformance.Enums;
using StudentPerformance.Infrastructure;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Reports;

public sealed class GradesPieChartPdfReport
{
    private const int ExcellentMinMark = 85;
    private const int GoodMinMark = 70;
    private const int SatisfactoryMinMark = 50;

    private readonly IGradeRepository gradeRepository;
    private readonly ILogger logger;

    public GradesPieChartPdfReport(IGradeRepository gradeRepository, ILogger logger)
    {
        this.gradeRepository = gradeRepository;
        this.logger = logger;
    }

    public void Generate(string filePath, DateTime date)
    {
        logger.Information(
            "Формирование отчёта «Распределение оценок» (PDF). Файл: {FilePath}. Дата: {Date:dd.MM.yyyy}",
            filePath,
            date);

        try
        {
            List<Grade> grades = gradeRepository.GetAll()
                .Where(grade => grade.ExamDate.Date == date.Date)
                .ToList();

            if (grades.Count == 0)
            {
                throw new InvalidOperationException($"На {date:dd.MM.yyyy} оценки не выставлялись.");
            }

            List<PieSlice> slices = grades
                .GroupBy(grade => GetMarkBand(grade.Mark))
                .OrderBy(group => group.Key)
                .Select(group => new PieSlice(
                    $"{EnumDescriptionProvider.GetDescription(group.Key)}: {group.Count()}",
                    group.Count()))
                .ToList();

            double averageMark = grades.Average(grade => grade.Mark);

            PdfBuilder builder = new();
            builder.AddTitle("Распределение оценок студентов")
                .AddText($"Дата: {date:dd.MM.yyyy}")
                .AddText($"Всего оценок: {grades.Count}. Средний балл: {averageMark:F1}.")
                .AddPieChart(slices);

            builder.Save(filePath);
            logger.Information(
                "Отчёт «Распределение оценок» (PDF) успешно сформирован: {FilePath}. Оценок: {Count}",
                filePath,
                grades.Count);
        }
        catch (Exception exception)
        {
            logger.Error(
                exception,
                "Ошибка формирования отчёта «Распределение оценок» (PDF). Файл: {FilePath}",
                filePath);
            throw;
        }
    }

    private static MarkBand GetMarkBand(int mark)
    {
        if (mark >= ExcellentMinMark)
        {
            return MarkBand.Excellent;
        }

        if (mark >= GoodMinMark)
        {
            return MarkBand.Good;
        }

        return mark >= SatisfactoryMinMark ? MarkBand.Satisfactory : MarkBand.Unsatisfactory;
    }
}
