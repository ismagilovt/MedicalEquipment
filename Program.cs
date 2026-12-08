using System.Globalization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using MyMvcApp.Data;
using MyMvcApp.Desktop;
using WinForms = System.Windows.Forms;

namespace MyMvcApp;

// =====================================================================
// Десктоп-приложение для запуска с флешки (Windows 10/11, без установки).
// Внутри — ASP.NET Core MVC на 127.0.0.1, снаружи — окно WinForms с WebView2.
// Все данные — в папке UserData рядом с exe и переезжают вместе с ней.
// Закрыть окно = выйти из программы.
// =====================================================================
static class Program
{
    public const string AppTitle = "Медоборудование";

    [STAThread] // WebView2 и WinForms требуют STA-поток
    static int Main(string[] args)
    {
        WinForms.Application.SetHighDpiMode(WinForms.HighDpiMode.PerMonitorV2);
        WinForms.Application.EnableVisualStyles();
        WinForms.Application.SetCompatibleTextRenderingDefault(false);

        var paths = AppPaths.FromBaseDirectory(AppContext.BaseDirectory);
        ErrorReporter.LogDirectory = paths.LogsDirectory;

        WinForms.Application.SetUnhandledExceptionMode(WinForms.UnhandledExceptionMode.CatchException);
        WinForms.Application.ThreadException += (_, e) => ErrorReporter.Show("Непредвиденная ошибка", e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            ErrorReporter.Show("Критическая ошибка", e.ExceptionObject as Exception);

        try
        {
            paths.EnsureCreated();

            // ---- Один экземпляр на одну папку: вторая копия просто поднимает окно первой ----
            using var mutex = new Mutex(initiallyOwned: true, paths.InstanceName + "_mutex", out var isFirstInstance);
            if (!isFirstInstance)
            {
                SingleInstance.ActivateExisting(paths.InstanceName);
                return 0;
            }

            // ---- WebView2: встроенный в Windows или Fixed Version из папки WebView2Runtime рядом с exe ----
            var browserFolder = WebViewRuntime.FindFixedRuntime(AppContext.BaseDirectory);
            if (!WebViewRuntime.IsAvailable(browserFolder))
            {
                ErrorReporter.ShowWarning(WebViewRuntime.NotFoundMessage);
                return 2;
            }

            using var app = BuildWebApp(args, paths);

            // ---- Бэкап перед миграцией, затем миграция ----
            DatabaseMaintenance.Backup(paths, keep: 10);
            using (var scope = app.Services.CreateScope())
            {
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
            }

            app.StartAsync().GetAwaiter().GetResult();
            var address = app.Services.GetRequiredService<IServer>()
                .Features.Get<IServerAddressesFeature>()!.Addresses.First();

            using (var form = new MainForm(AppTitle, address, browserFolder, paths.WebViewDirectory,
                       devTools: app.Environment.IsDevelopment()))
            using (SingleInstance.ListenForActivation(paths.InstanceName, form))
            {
                WinForms.Application.Run(form);
            }

            using var stopTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            app.StopAsync(stopTimeout.Token).GetAwaiter().GetResult();
            return 0;
        }
        catch (Exception ex)
        {
            ErrorReporter.Show("Не удалось запустить программу", ex);
            return 1;
        }
    }

    private static WebApplication BuildWebApp(string[] args, AppPaths paths)
    {
        var isDev = string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Development",
            StringComparison.OrdinalIgnoreCase);

        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            // В portable-режиме wwwroot и конфиги ищем рядом с exe, а не в текущей папке
            ContentRootPath = isDev ? null : AppContext.BaseDirectory,
        });

        // Только localhost и свободный порт: нет запроса брандмауэра, прав админа и конфликтов портов
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        builder.Services.AddControllersWithViews();
        builder.Services.AddSingleton(paths); // пути UserData — в контроллеры через DI

        builder.Services.AddDbContext<ApplicationDbContext>(options => options
            .UseSqlite(paths.ConnectionString)
            .AddInterceptors(new UnicodeCaseInterceptor()));

        // Ключи (antiforgery) — на флешке, без DPAPI: DPAPI привязан к пользователю Windows,
        // на другом ПК ключи не расшифруются. Заодно не оставляем следов в профиле пользователя.
        builder.Services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(paths.KeysDirectory))
            .SetApplicationName("MedicalEquipment");

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // HTTPS/HSTS намеренно отключены: трафик не покидает 127.0.0.1
        }

        var ru = new CultureInfo("ru-RU");
        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture(ru),
            SupportedCultures = [ru],
            SupportedUICultures = [ru],
        });

        app.UseRouting();
        app.UseAuthorization();

        app.MapStaticAssets();

        // Документы (РЭ, сертификаты) лежат в UserData/docs и открываются по ссылке /docs/<файл>
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(paths.DocsDirectory),
            RequestPath = "/docs",
        });

        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=MedicalEquipment}/{action=Index}/{id?}")
            .WithStaticAssets();

        return app;
    }
}
