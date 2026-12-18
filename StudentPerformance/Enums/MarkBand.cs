using System.ComponentModel;

namespace StudentPerformance.Enums;

public enum MarkBand
{
    [Description("Отлично (85–100)")]
    Excellent = 1,

    [Description("Хорошо (70–84)")]
    Good = 2,

    [Description("Удовлетворительно (50–69)")]
    Satisfactory = 3,

    [Description("Неудовлетворительно (0–49)")]
    Unsatisfactory = 4
}
