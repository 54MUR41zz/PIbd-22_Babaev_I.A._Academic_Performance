using StudentPerformance.Infrastructure;
using StudentPerformance.Models;
using StudentPerformance.Reports;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Forms;

public partial class OperationsReportForm : Form
{
    private readonly OperationsExcelReport report;

    public OperationsReportForm(ITeacherRepository teacherRepository, OperationsExcelReport report)
    {
        InitializeComponent();
        this.report = report;

        teacherComboBox.DataSource = teacherRepository.GetAll().ToList();
        teacherComboBox.DisplayMember = nameof(Teacher.FullName);
        teacherComboBox.SelectedIndex = -1;
        dateFromPicker.Value = new DateTime(DateTime.Today.Year - 1, 1, 1);
    }

    private void generateButton_Click(object? sender, EventArgs e)
    {
        if (teacherComboBox.SelectedItem is not Teacher selectedTeacher)
        {
            MessageDialogs.ShowInputError(this, "Выберите преподавателя.");
            return;
        }

        if (dateFromPicker.Value.Date > dateToPicker.Value.Date)
        {
            MessageDialogs.ShowInputError(this, "Начало периода не может быть позже его окончания.");
            return;
        }

        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            report.Generate(saveFileDialog.FileName, selectedTeacher.Id, dateFromPicker.Value, dateToPicker.Value);
            MessageDialogs.ShowReportSaved(this, saveFileDialog.FileName);
        }
        catch (Exception exception)
        {
            MessageDialogs.ShowReportError(this, exception.Message);
        }
    }
}
