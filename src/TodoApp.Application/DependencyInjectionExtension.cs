using Microsoft.Extensions.DependencyInjection;
using TodoApp.Application.Services;

namespace TodoApp.Application;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITodoService, TodoService>();
    }
}
