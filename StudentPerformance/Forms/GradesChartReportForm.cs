using StudentPerformance.Infrastructure;
using StudentPerformance.Models;
using StudentPerformance.Reports;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Forms;

public partial class GradesChartReportForm : Form
{
    private readonly GradesPieChartPdfReport report;

    public GradesChartReportForm(IGradeRepository gradeRepository, GradesPieChartPdfReport report)
    {
        InitializeComponent();
        this.report = report;

        IReadOnlyList<Grade> grades = gradeRepository.GetAll();
        if (grades.Count > 0)
        {
            reportDatePicker.Value = grades.Max(grade => grade.ExamDate);
        }
    }

    private void generateButton_Click(object? sender, EventArgs e)
    {
        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            report.Generate(saveFileDialog.FileName, reportDatePicker.Value);
            MessageDialogs.ShowReportSaved(this, saveFileDialog.FileName);
        }
        catch (Exception exception)
        {
            MessageDialogs.ShowReportError(this, exception.Message);
        }
    }
}
