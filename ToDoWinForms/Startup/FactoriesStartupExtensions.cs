using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Factories;
using TaskFactory = ToDo.Application.Factories.TaskFactory;
namespace ToDoWinForms.Startup
{
    internal static class FactoriesStartupExtensions
    {
        public static IServiceCollection AddFactories(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddSingleton<ITaskFactory,TaskFactory>();
        }
    }
}
