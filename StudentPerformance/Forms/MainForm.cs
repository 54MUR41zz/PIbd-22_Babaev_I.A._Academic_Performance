namespace StudentPerformance.Forms;

public partial class MainForm : Form
{
    private readonly Func<DepartmentListForm> departmentListFormFactory;
    private readonly Func<SubjectListForm> subjectListFormFactory;
    private readonly Func<TeacherListForm> teacherListFormFactory;
    private readonly Func<TeachingAssignmentListForm> teachingAssignmentListFormFactory;
    private readonly Func<GradeListForm> gradeListFormFactory;
    private readonly Func<ReferencesReportForm> referencesReportFormFactory;
    private readonly Func<OperationsReportForm> operationsReportFormFactory;
    private readonly Func<GradesChartReportForm> gradesChartReportFormFactory;

    public MainForm(
        Func<DepartmentListForm> departmentListFormFactory,
        Func<SubjectListForm> subjectListFormFactory,
        Func<TeacherListForm> teacherListFormFactory,
        Func<TeachingAssignmentListForm> teachingAssignmentListFormFactory,
        Func<GradeListForm> gradeListFormFactory,
        Func<ReferencesReportForm> referencesReportFormFactory,
        Func<OperationsReportForm> operationsReportFormFactory,
        Func<GradesChartReportForm> gradesChartReportFormFactory)
    {
        InitializeComponent();
        this.departmentListFormFactory = departmentListFormFactory;
        this.subjectListFormFactory = subjectListFormFactory;
        this.teacherListFormFactory = teacherListFormFactory;
        this.teachingAssignmentListFormFactory = teachingAssignmentListFormFactory;
        this.gradeListFormFactory = gradeListFormFactory;
        this.referencesReportFormFactory = referencesReportFormFactory;
        this.operationsReportFormFactory = operationsReportFormFactory;
        this.gradesChartReportFormFactory = gradesChartReportFormFactory;
    }

    private void ShowDialogForm<TForm>(Func<TForm> formFactory) where TForm : Form
    {
        using TForm dialogForm = formFactory();
        dialogForm.ShowDialog(this);
    }

    private void departmentsMenuItem_Click(object? sender, EventArgs e)
    {
        ShowDialogForm(departmentListFormFactory);
    }

    private void subjectsMenuItem_Click(object? sender, EventArgs e)
    {
        ShowDialogForm(subjectListFormFactory);
    }

    private void teachersMenuItem_Click(object? sender, EventArgs e)
    {
        ShowDialogForm(teacherListFormFactory);
    }

    private void teachingAssignmentsMenuItem_Click(object? sender, EventArgs e)
    {
        ShowDialogForm(teachingAssignmentListFormFactory);
    }

    private void gradesMenuItem_Click(object? sender, EventArgs e)
    {
        ShowDialogForm(gradeListFormFactory);
    }

    private void referencesReportMenuItem_Click(object? sender, EventArgs e)
    {
        ShowDialogForm(referencesReportFormFactory);
    }

    private void operationsReportMenuItem_Click(object? sender, EventArgs e)
    {
        ShowDialogForm(operationsReportFormFactory);
    }

    private void gradesChartReportMenuItem_Click(object? sender, EventArgs e)
    {
        ShowDialogForm(gradesChartReportFormFactory);
    }
}
