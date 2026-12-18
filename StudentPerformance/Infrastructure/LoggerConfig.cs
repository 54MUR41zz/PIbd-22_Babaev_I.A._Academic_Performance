using Serilog;
using Serilog.Core;

namespace StudentPerformance.Infrastructure;

public static class LoggerConfig
{
    public static Logger Create()
    {
        string logFilePath = Path.Combine(AppContext.BaseDirectory, "logs", "student-performance-.log");

        return new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }
}
