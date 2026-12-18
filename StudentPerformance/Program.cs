using Autofac;
using Serilog;
using StudentPerformance.Forms;
using StudentPerformance.Infrastructure;

namespace StudentPerformance;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using IContainer container = ContainerConfig.Build();
        ILogger logger = container.Resolve<ILogger>();

        logger.Information("Приложение запущено");
        Application.Run(container.Resolve<MainForm>());
        logger.Information("Приложение завершено");
    }
}
