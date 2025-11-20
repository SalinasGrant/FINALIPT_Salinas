using System.Windows;
using Carwash.Framework;
using Carwash.Framework.Repositories;
using Carwash.WPF.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Carwash.WPF;

public partial class App : Application
{
    private IHost _host = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((ctx, cfg) =>
            {
                cfg.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            })
            .ConfigureServices((ctx, services) =>
            {
                var cs = ctx.Configuration.GetConnectionString("DefaultConnection")
                         ?? "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Carwash;Integrated Security=True;Trust Server Certificate=True";

                services.AddDbContext<CarwashDbContext>(o => o.UseSqlServer(cs));
                services.AddScoped<IWashRecordRepository, WashRecordRepository>();

                services.AddSingleton<MainViewModel>();
                services.AddTransient<MainWindow>();
            })
            .Build();

        _host.Start();
        using (var scope = _host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CarwashDbContext>();
            db.Database.Migrate();
        }

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        MainWindow = mainWindow;
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
            await _host.StopAsync();

        _host?.Dispose();
        base.OnExit(e);
    }
}
