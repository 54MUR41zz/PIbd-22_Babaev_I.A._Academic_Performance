using StudentPerformance.Enums;
using StudentPerformance.Infrastructure;
using StudentPerformance.Reports;

namespace StudentPerformance.Forms;

public partial class ReferencesReportForm : Form
{
    private readonly ReferencesWordReport report;

    public ReferencesReportForm(ReferencesWordReport report)
    {
        InitializeComponent();
        this.report = report;
    }

    private ReferenceEntities GetSelectedEntities()
    {
        ReferenceEntities selectedEntities = ReferenceEntities.None;

        if (departmentsCheckBox.Checked)
        {
            selectedEntities |= ReferenceEntities.Departments;
        }

        if (subjectsCheckBox.Checked)
        {
            selectedEntities |= ReferenceEntities.Subjects;
        }

        if (teachersCheckBox.Checked)
        {
            selectedEntities |= ReferenceEntities.Teachers;
        }

        return selectedEntities;
    }

    private void generateButton_Click(object? sender, EventArgs e)
    {
        ReferenceEntities selectedEntities = GetSelectedEntities();
        if (selectedEntities == ReferenceEntities.None)
        {
            MessageDialogs.ShowInputError(this, "Выберите хотя бы один справочник.");
            return;
        }

        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            report.Generate(saveFileDialog.FileName, selectedEntities);
            MessageDialogs.ShowReportSaved(this, saveFileDialog.FileName);
        }
        catch (Exception exception)
        {
            MessageDialogs.ShowReportError(this, exception.Message);
        }
    }
}
