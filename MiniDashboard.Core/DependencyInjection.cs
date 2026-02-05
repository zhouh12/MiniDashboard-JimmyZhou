using Microsoft.Extensions.DependencyInjection;
using MiniDashboard.Core.Services;

namespace MiniDashboard.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DependencyInjection).Assembly);
        services.AddScoped<IBookService, BookService>();
        
        return services;
    }
}
