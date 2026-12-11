using EquipmentManager.Application.Interfaces;
using EquipmentManager.View.ViewModels;
using EquipmentManager.Infrastructure.Data;
using EquipmentManager.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;

namespace EquipmentManager.View
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private IHost? _host;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.SetBasePath(AppContext.BaseDirectory);
                    config.AddJsonFile(
                        "appsettings.json",
                        optional: false,
                        reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    var connectionString =
                        context.Configuration.GetConnectionString("DefaultConnection");

                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlServer(connectionString));

                    services.AddTransient<MainSideBarViewModel>();
                    services.AddTransient<EquipmentViewModel>();
                    services.AddTransient<MainWindowViewModel>();
                    services.AddTransient<MainWindow>();
                    services.AddScoped<IEquipmentRepository, EquipmentRepository>();
                })
                .Build();

            await _host.StartAsync();

            InitializeDatabaseAsync();

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                await _host.StopAsync();
                _host.Dispose();
            }

            base.OnExit(e);
        }

        private async void InitializeDatabaseAsync()
        {
            if (_host == null)
                return;

            using (var scope = _host.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await dbContext.Database.MigrateAsync();
            }
        }
    }
}
