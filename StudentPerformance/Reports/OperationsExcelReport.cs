using System.Globalization;
using Serilog;
using StudentPerformance.Documents;
using StudentPerformance.Infrastructure;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Reports;

public sealed class OperationsExcelReport
{
    private const string AssignmentOperation = "Допуск";
    private const string GradeOperation = "Оценка";
    private const string DateFormat = "dd.MM.yyyy";

    private static readonly string[] TableHeaders =
    [
        "Дата",
        "Операция",
        "Дисциплина",
        "Кафедра",
        "Студент",
        "Виды занятий",
        "Форма контроля",
        "Балл"
    ];

    private readonly ITeachingAssignmentRepository assignmentRepository;
    private readonly IGradeRepository gradeRepository;
    private readonly ITeacherRepository teacherRepository;
    private readonly IDepartmentRepository departmentRepository;
    private readonly ISubjectRepository subjectRepository;
    private readonly IStudentRepository studentRepository;
    private readonly ILogger logger;

    public OperationsExcelReport(
        ITeachingAssignmentRepository assignmentRepository,
        IGradeRepository gradeRepository,
        ITeacherRepository teacherRepository,
        IDepartmentRepository departmentRepository,
        ISubjectRepository subjectRepository,
        IStudentRepository studentRepository,
        ILogger logger)
    {
        this.assignmentRepository = assignmentRepository;
        this.gradeRepository = gradeRepository;
        this.teacherRepository = teacherRepository;
        this.departmentRepository = departmentRepository;
        this.subjectRepository = subjectRepository;
        this.studentRepository = studentRepository;
        this.logger = logger;
    }

    public void Generate(string filePath, int teacherId, DateTime dateFrom, DateTime dateTo)
    {
        logger.Information(
            "Формирование отчёта «Операции преподавателя» (Excel). Файл: {FilePath}. "
            + "Преподаватель (Id): {TeacherId}. Период: {DateFrom:dd.MM.yyyy} — {DateTo:dd.MM.yyyy}",
            filePath,
            teacherId,
            dateFrom,
            dateTo);

        try
        {
            if (dateFrom.Date > dateTo.Date)
            {
                throw new ArgumentException("Начало периода не может быть позже его окончания.");
            }

            Teacher teacher = teacherRepository.GetById(teacherId)
                ?? throw new InvalidOperationException("Выбранный преподаватель не найден.");

            List<TeacherOperationRow> operations = LoadOperations(teacher, dateFrom.Date, dateTo.Date);
            if (operations.Count == 0)
            {
                throw new InvalidOperationException("За выбранный период у преподавателя нет операций.");
            }

            using ExcelBuilder builder = new("Операции");
            builder.SetColumnWidths([12, 14, 28, 34, 30, 30, 18, 14])
                .AddTitle($"Операции преподавателя: {teacher.FullName}")
                .AddText($"Должность: {teacher.Position}")
                .AddText($"Период: {dateFrom:dd.MM.yyyy} — {dateTo:dd.MM.yyyy}")
                .AddEmptyRow()
                .AddTable(TableHeaders, operations.Select(CreateTableRow))
                .AddTotalRow(CreateTotalRow(operations));

            builder.Save(filePath);
            logger.Information(
                "Отчёт «Операции преподавателя» (Excel) успешно сформирован: {FilePath}. Записей: {Count}",
                filePath,
                operations.Count);
        }
        catch (Exception exception)
        {
            logger.Error(
                exception,
                "Ошибка формирования отчёта «Операции преподавателя» (Excel). Файл: {FilePath}",
                filePath);
            throw;
        }
    }

    private static IReadOnlyList<object?> CreateTableRow(TeacherOperationRow operation)
    {
        return new object?[]
        {
            operation.Date.ToString(DateFormat),
            operation.Operation,
            operation.Subject,
            operation.Department,
            operation.Student,
            operation.LessonTypes,
            operation.AssessmentType,
            operation.Mark
        };
    }

    private static IReadOnlyList<object?> CreateTotalRow(IReadOnlyList<TeacherOperationRow> operations)
    {
        Dictionary<string, int> countsByOperation = operations
            .GroupBy(operation => operation.Operation)
            .ToDictionary(group => group.Key, group => group.Count());

        List<int> marks = operations
            .Select(operation => operation.Mark)
            .OfType<int>()
            .ToList();

        string averageMark = marks.Count == 0
            ? "—"
            : marks.Average().ToString("F1", CultureInfo.CurrentCulture);

        return new object?[]
        {
            "Итого",
            $"Допусков: {countsByOperation.GetValueOrDefault(AssignmentOperation)}",
            string.Empty,
            string.Empty,
            $"Оценок: {countsByOperation.GetValueOrDefault(GradeOperation)}",
            string.Empty,
            string.Empty,
            $"Ср. балл: {averageMark}"
        };
    }

    private List<TeacherOperationRow> LoadOperations(Teacher teacher, DateTime dateFrom, DateTime dateTo)
    {
        Dictionary<int, string> departmentNames = departmentRepository.GetAll()
            .ToDictionary(department => department.Id, department => department.Name);
        Dictionary<int, string> subjectNames = subjectRepository.GetAll()
            .ToDictionary(subject => subject.Id, subject => subject.Name);
        Dictionary<int, string> studentNames = studentRepository.GetAll()
            .ToDictionary(student => student.Id, student => student.FullName);

        IEnumerable<TeacherOperationRow> assignmentRows = assignmentRepository.GetAll()
            .Where(assignment => assignment.TeacherId == teacher.Id
                && assignment.AssignedOn.Date >= dateFrom
                && assignment.AssignedOn.Date <= dateTo)
            .Select(assignment => new TeacherOperationRow(
                assignment.AssignedOn.Date,
                AssignmentOperation,
                NameLookup.Find(subjectNames, assignment.SubjectId),
                NameLookup.Find(departmentNames, assignment.DepartmentId),
                string.Empty,
                EnumDescriptionProvider.GetDescription(assignment.LessonTypes),
                string.Empty,
                null));

        IEnumerable<TeacherOperationRow> gradeRows = gradeRepository.GetAll()
            .Where(grade => grade.TeacherId == teacher.Id
                && grade.ExamDate.Date >= dateFrom
                && grade.ExamDate.Date <= dateTo)
            .Select(grade => new TeacherOperationRow(
                grade.ExamDate.Date,
                GradeOperation,
                NameLookup.Find(subjectNames, grade.SubjectId),
                NameLookup.Find(departmentNames, grade.DepartmentId),
                NameLookup.Find(studentNames, grade.StudentId),
                string.Empty,
                EnumDescriptionProvider.GetDescription(grade.AssessmentType),
                grade.Mark));

        return assignmentRows
            .Concat(gradeRows)
            .OrderBy(operation => operation.Date)
            .ThenBy(operation => operation.Operation)
            .ThenBy(operation => operation.Student)
            .ToList();
    }
}
