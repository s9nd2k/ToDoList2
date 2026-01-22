using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Provides;
using ToDo.Application.Provides;

namespace ToDoWinForms.Startup
{
    internal static class ProviderStartupExtensions
    {
        public static IServiceCollection AddProviders(this IServiceCollection service,IConfiguration configuration)
        {
            return service.AddSingleton<ITimeProvider,ToDo.Application.Provides.TimeProvider>();
        }
    }
}
