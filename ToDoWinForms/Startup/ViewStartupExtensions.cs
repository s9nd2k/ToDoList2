using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Features;
using ToDo.Application.Features;
using ToDoView.Abstraction.View;
using ToDoWinForms.Forms;

namespace ToDoWinForms.Startup
{
    internal static class ViewStartupExtensions
    {
        public static IServiceCollection AddView(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddTransient<AddForm>()
                           .AddTransient<EditForm>()
                           .AddTransient<TaskForms>();

        }
    }
}
