using System.ComponentModel;

namespace StudentPerformance.Enums;

[Flags]
public enum ReferenceEntities
{
    [Description("Не выбрано")]
    None = 0,

    [Description("Кафедры")]
    Departments = 1,

    [Description("Дисциплины")]
    Subjects = 2,

    [Description("Преподаватели")]
    Teachers = 4
}
