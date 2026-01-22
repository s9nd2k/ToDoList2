using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using ToDoWinForms.Forms;
using ToDoWinForms.Startup;

namespace ToDoWinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();


            IConfiguration configuration = new ConfigurationBuilder()
                                     .SetBasePath(Directory.GetCurrentDirectory())
                                        .AddJsonFile("appsettings.json", optional: true)
                                        .Build();


            IServiceProvider provider = new ServiceCollection()
                                        .AddApplication(configuration)
                                        .BuildApplication();

            
            
            Application.Run(provider.GetRequiredService<TaskForms>());
        }
    }
}