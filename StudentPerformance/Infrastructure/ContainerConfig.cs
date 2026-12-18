using Autofac;
using Serilog;
using StudentPerformance.Forms;
using StudentPerformance.Reports;
using StudentPerformance.Repositories.Interfaces;
using StudentPerformance.Repositories.Stubs;

namespace StudentPerformance.Infrastructure;

public static class ContainerConfig
{
    public static IContainer Build()
    {
        ContainerBuilder builder = new();

        #region Logging

        builder.RegisterInstance(LoggerConfig.Create()).As<ILogger>().SingleInstance();

        #endregion

        #region Repositories

        builder.RegisterType<DeaneryRepositoryStub>().As<IDeaneryRepository>().SingleInstance();
        builder.RegisterType<StudyStreamRepositoryStub>().As<IStudyStreamRepository>().SingleInstance();
        builder.RegisterType<StudentGroupRepositoryStub>().As<IStudentGroupRepository>().SingleInstance();
        builder.RegisterType<StudentRepositoryStub>().As<IStudentRepository>().SingleInstance();
        builder.RegisterType<DepartmentRepositoryStub>().As<IDepartmentRepository>().SingleInstance();
        builder.RegisterType<SubjectRepositoryStub>().As<ISubjectRepository>().SingleInstance();
        builder.RegisterType<TeacherRepositoryStub>().As<ITeacherRepository>().SingleInstance();
        builder.RegisterType<TeachingAssignmentRepositoryStub>().As<ITeachingAssignmentRepository>().SingleInstance();
        builder.RegisterType<GradeRepositoryStub>().As<IGradeRepository>().SingleInstance();

        #endregion

        #region Reports

        builder.RegisterType<ReferencesWordReport>();
        builder.RegisterType<OperationsExcelReport>();
        builder.RegisterType<GradesPieChartPdfReport>();

        #endregion

        #region Forms

        builder.RegisterType<MainForm>();
        builder.RegisterType<DepartmentListForm>().ExternallyOwned();
        builder.RegisterType<SubjectListForm>().ExternallyOwned();
        builder.RegisterType<TeacherListForm>().ExternallyOwned();
        builder.RegisterType<TeachingAssignmentListForm>().ExternallyOwned();
        builder.RegisterType<GradeListForm>().ExternallyOwned();
        builder.RegisterType<ReferencesReportForm>().ExternallyOwned();
        builder.RegisterType<OperationsReportForm>().ExternallyOwned();
        builder.RegisterType<GradesChartReportForm>().ExternallyOwned();

        #endregion

        return builder.Build();
    }
}
