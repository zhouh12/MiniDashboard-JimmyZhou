using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using MiniDashboard.App.ViewModels;
using MiniDashboard.App.Views;
using System.IO;

namespace MiniDashboard.App;

public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        var configuration = BuildConfiguration();
        ConfigureServices(services, configuration);
        _serviceProvider = services.BuildServiceProvider();
    }

    private IConfiguration BuildConfiguration()
    {
        var env = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";

        return new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();
    }

    private void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAppServices(configuration);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
        
        var viewModel = _serviceProvider.GetRequiredService<MainViewModel>();
        viewModel.LoadBooksCommand.Execute(null);
    }
}
