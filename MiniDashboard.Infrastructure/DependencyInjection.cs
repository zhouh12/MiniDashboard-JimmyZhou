using Microsoft.Extensions.DependencyInjection;
using MiniDashboard.Infrastructure.Repositories;

namespace MiniDashboard.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddSingleton<IBookRepository, BookRepository>();
        
        return services;
    }
}
