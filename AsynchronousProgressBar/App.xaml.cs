using System.Windows;
using AsynchronousProgressBar.ViewModels;
using AsynchronousProgressBar.Views;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using LongOperationLib;

public class App : Application
{
    private ServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Seq("http://localhost:5341")
            .CreateLogger();

        // Register services
        services.AddSingleton(Log.Logger);
        services.AddTransient<ILongOperation, LongOperation>();
        services.AddTransient<MainViewModel>();
        // Register other services as needed
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainWindow = new MainWindow
        {
            DataContext = _serviceProvider.GetService<MainViewModel>()
        };
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}