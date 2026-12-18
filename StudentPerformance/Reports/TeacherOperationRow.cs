namespace StudentPerformance.Reports;

internal sealed record TeacherOperationRow(
    DateTime Date,
    string Operation,
    string Subject,
    string Department,
    string Student,
    string LessonTypes,
    string AssessmentType,
    int? Mark);
