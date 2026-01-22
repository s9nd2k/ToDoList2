using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Features;
using ToDo.Application.Abstachens.Services;
using ToDo.Application.Abstractions.Services;
using ToDo.Application.Features;
using ToDo.Application.Servises;

namespace ToDoWinForms.Startup
{
    internal static class ServicesStartupExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddScoped<ITaskChangeReadly, TaskChangeReadly>()
                           .AddScoped<ITaskCreationService, TaskCreationService>()
                           .AddScoped<ITaskDelited, TaskDelited>()
                           .AddScoped<ITaskGetAll, TaskGetAll>()
                           .AddScoped<ITaskUpdate, TaskUpdatingService>();

        }
    }
}
