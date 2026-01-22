using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoWinForms.Startup
{
    internal static class StartupExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services,IConfiguration configuration)
        {
            return services.AddProviders(configuration)
                .AddFeature(configuration)
                .AddFactories(configuration)
                .AddView(configuration)
                .AddRepository(configuration)
                .AddServices(configuration);
        }

        public static IServiceProvider BuildApplication(this  IServiceCollection services) {
            return services.BuildServiceProvider(); 
        }
    }
}
