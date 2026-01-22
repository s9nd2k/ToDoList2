using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Features;
using ToDo.Application.Abstachens.Repositories;
using ToDo.Application.Abstractions.Features;
using ToDo.Application.Abstractions.Services;
using ToDo.Application.Features;
using ToDo.Application.Servises;
using ToDoPersistence.Contexts;
using ToDoPersistence.Repositories;

namespace ToDoWinForms.Startup
{
    internal static class FeatureStartupExtensions
    {
        public static IServiceCollection AddFeature(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddScoped<ITaskCreateFeature, TaskCreateFeature>()
                           .AddScoped<ITaskDeleteFeature, TaskDeleteFeature>()
                           .AddScoped<ITaskGetAllFeature, TaskGetAllFeature>()
                           .AddScoped<ITaskChangeReadlyFeature,ChangeRewriteFeature>()
                           .AddScoped<ITaskUpdateFeature, TaskUpdateFeature>();

        }
    }
}
