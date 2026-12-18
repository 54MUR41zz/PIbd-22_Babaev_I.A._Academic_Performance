using StudentPerformance.Enums;
using StudentPerformance.Models;
using StudentPerformance.Repositories.Interfaces;

namespace StudentPerformance.Repositories.Stubs;

public sealed class GradeRepositoryStub : IGradeRepository
{
    private const string SampleSemester = "2025/2026 осенний";

    private readonly List<Grade> grades =
    [
        Grade.Create(1, 1, 1, 1, 1, SampleSemester, AssessmentType.Exam, new DateTime(2026, 1, 20), 87),
        Grade.Create(2, 2, 1, 1, 1, SampleSemester, AssessmentType.Exam, new DateTime(2026, 1, 20), 72),
        Grade.Create(3, 3, 1, 2, 2, SampleSemester, AssessmentType.Credit, new DateTime(2026, 1, 20), 55),
        Grade.Create(4, 4, 2, 3, 3, SampleSemester, AssessmentType.Exam, new DateTime(2026, 1, 20), 91),
        Grade.Create(5, 2, 2, 3, 3, SampleSemester, AssessmentType.Credit, new DateTime(2026, 1, 20), 38),
        Grade.Create(6, 1, 1, 2, 2, SampleSemester, AssessmentType.Exam, new DateTime(2026, 1, 15), 64),
        Grade.Create(7, 2, 1, 2, 2, SampleSemester, AssessmentType.Credit, new DateTime(2026, 1, 15), 45),
        Grade.Create(8, 3, 2, 3, 3, SampleSemester, AssessmentType.Exam, new DateTime(2026, 1, 22), 78)
    ];

    private int lastId = 8;

    public IReadOnlyList<Grade> GetAll()
    {
        return grades.ToList();
    }

    public bool Exists(int studentId, int subjectId, string semester)
    {
        return grades.Any(grade => grade.StudentId == studentId
            && grade.SubjectId == subjectId
            && string.Equals(grade.Semester, semester, StringComparison.OrdinalIgnoreCase));
    }

    public void Add(Grade grade)
    {
        ArgumentNullException.ThrowIfNull(grade);

        lastId++;
        grades.Add(Grade.Create(
            lastId,
            grade.StudentId,
            grade.TeacherId,
            grade.DepartmentId,
            grade.SubjectId,
            grade.Semester,
            grade.AssessmentType,
            grade.ExamDate,
            grade.Mark));
    }
}
