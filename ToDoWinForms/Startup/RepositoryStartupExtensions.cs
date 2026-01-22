//using DDD.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Factories;
using ToDo.Application.Abstachens.Repositories;
using ToDoPersistence.Contexts;
using ToDoPersistence.Repositories;


namespace ToDoWinForms.Startup
{
    internal static class RepositoryStartupExtensions
    {
        public static IServiceCollection AddRepository(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddScoped<ITaskRepositori, TaskRepository>()
                           .AddScoped<IUnitOfWork, UnitOfWork>()
                           .AddDbContext<ApplicationDbContext>(options => options.UseMySql(configuration.GetConnectionString(nameof(ApplicationDbContext)),
                                                              ServerVersion.AutoDetect(configuration.GetConnectionString(nameof(ApplicationDbContext)))));
        }
    }
}

