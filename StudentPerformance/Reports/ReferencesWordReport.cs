using Serilog;
using StudentPerformance.Documents;
using StudentPerformance.Enums;
using StudentPerformance.Infrastructure;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Reports;

public sealed class ReferencesWordReport
{
    private readonly IDepartmentRepository departmentRepository;
    private readonly IDeaneryRepository deaneryRepository;
    private readonly ISubjectRepository subjectRepository;
    private readonly ITeacherRepository teacherRepository;
    private readonly ILogger logger;

    public ReferencesWordReport(
        IDepartmentRepository departmentRepository,
        IDeaneryRepository deaneryRepository,
        ISubjectRepository subjectRepository,
        ITeacherRepository teacherRepository,
        ILogger logger)
    {
        this.departmentRepository = departmentRepository;
        this.deaneryRepository = deaneryRepository;
        this.subjectRepository = subjectRepository;
        this.teacherRepository = teacherRepository;
        this.logger = logger;
    }

    public void Generate(string filePath, ReferenceEntities selectedEntities)
    {
        logger.Information(
            "Формирование отчёта «Справочники» (Word). Файл: {FilePath}. Выбранные справочники: {Entities}",
            filePath,
            EnumDescriptionProvider.GetDescription(selectedEntities));

        try
        {
            if (selectedEntities == ReferenceEntities.None)
            {
                throw new ArgumentException("Не выбран ни один справочник.");
            }

            using WordBuilder builder = new();
            builder.AddHeading("Справочники учёта успеваемости студентов", 16)
                .AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            if (selectedEntities.HasFlag(ReferenceEntities.Departments))
            {
                AddDepartments(builder);
            }

            if (selectedEntities.HasFlag(ReferenceEntities.Subjects))
            {
                AddSubjects(builder);
            }

            if (selectedEntities.HasFlag(ReferenceEntities.Teachers))
            {
                AddTeachers(builder);
            }

            builder.Save(filePath);
            logger.Information("Отчёт «Справочники» (Word) успешно сформирован: {FilePath}", filePath);
        }
        catch (Exception exception)
        {
            logger.Error(exception, "Ошибка формирования отчёта «Справочники» (Word). Файл: {FilePath}", filePath);
            throw;
        }
    }

    private void AddDepartments(WordBuilder builder)
    {
        Dictionary<int, string> deaneryNames = deaneryRepository.GetAll()
            .ToDictionary(deanery => deanery.Id, deanery => deanery.Name);

        IEnumerable<IReadOnlyList<string>> rows = departmentRepository.GetAll()
            .OrderBy(department => department.Name)
            .Select((department, index) => new[]
            {
                (index + 1).ToString(),
                department.Name,
                NameLookup.Find(deaneryNames, department.DeaneryId)
            });

        builder.AddHeading("Кафедры")
            .AddTable(["№", "Наименование", "Деканат"], rows, [1.2, 9.0, 6.0]);
    }

    private void AddSubjects(WordBuilder builder)
    {
        IEnumerable<IReadOnlyList<string>> rows = subjectRepository.GetAll()
            .OrderBy(subject => subject.Name)
            .Select((subject, index) => new[]
            {
                (index + 1).ToString(),
                subject.Name,
                subject.Hours.ToString()
            });

        builder.AddHeading("Дисциплины")
            .AddTable(["№", "Наименование", "Часов"], rows, [1.2, 11.0, 4.0]);
    }

    private void AddTeachers(WordBuilder builder)
    {
        IEnumerable<IReadOnlyList<string>> rows = teacherRepository.GetAll()
            .OrderBy(teacher => teacher.FullName)
            .Select((teacher, index) => new[]
            {
                (index + 1).ToString(),
                teacher.FullName,
                teacher.Position
            });

        builder.AddHeading("Преподаватели")
            .AddTable(["№", "ФИО", "Должность"], rows, [1.2, 9.0, 6.0]);
    }
}
