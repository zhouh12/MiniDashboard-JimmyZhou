using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using MiniDashboard.App.Services;
using MiniDashboard.App.ViewModels;
using MiniDashboard.App.Views;
using System.Net.Http;

namespace MiniDashboard.App;

public static class DependencyInjection
{
    public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration configuration)
    {
        var apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:3000/";
        
        services.AddSingleton(new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
        services.AddSingleton<IBookApiService, BookApiService>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
        
        services.AddTransient<BookEditViewModel>();
        services.AddTransient<BookEditWindow>();
        
        return services;
    }
}
