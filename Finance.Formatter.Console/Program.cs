using Finance.Formatter.Core;
using Finance.Formatter.Models.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;

namespace Finance.Formatter.Console
{
    public class TestClass
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        public static void Main(string[] args)
        {
            try
            {
                System.Console.WriteLine("Input args:", args);

                foreach (var arg in args)
                {
                    System.Console.WriteLine(arg);
                }

                IConfigurationBuilder builder = new ConfigurationBuilder()
                            .AddJsonFile("appSettings.json");

                IConfigurationRoot configuration = builder.Build();

                var services = new ServiceCollection();

                services.Configure<AppConfig>(configuration.GetSection("AppConfig"));

                services.AddLogging();
                DIConfiguration.RegisterCoreServices(services);

                ServiceProvider = services.BuildServiceProvider();

                var processingService = ServiceProvider.GetRequiredService<ProcessingService>();
                var exportService = ServiceProvider.GetRequiredService<ExportService>();

                var processed = processingService.ProcessData(args);
                var outputFilePath = FilePathHelper.GetTimestampedOutputPath();

                exportService.ExportTransactions(processed, outputFilePath);

                var psInfo = new ProcessStartInfo
                {
                    FileName = outputFilePath,
                    UseShellExecute = true
                };

                Process.Start(psInfo);
            }
            catch (Exception exc)
            {
                System.Console.WriteLine("Error occured: {0}", exc?.ToString());
                System.Console.WriteLine("Press any key to exit...");
                System.Console.ReadKey();
            }
        }
    }
}
