using System.Diagnostics;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using WinForms = System.Windows.Forms;

namespace MyMvcApp.Desktop;

/// <summary>Главное окно: WebView2 на весь экран, показывает встроенный веб-сервер.</summary>
sealed class MainForm : WinForms.Form
{
    private readonly WebView2 _web = new() { Dock = WinForms.DockStyle.Fill };
    private readonly string _title;

    public MainForm(string title, string startUrl, string? browserFolder, string userDataFolder, bool devTools)
    {
        _title = title;
        Text = title;
        try
        {
            // Иконка окна = иконка exe (maris.ico из ApplicationIcon)
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath ?? WinForms.Application.ExecutablePath);
        }
        catch { /* без иконки — не критично */ }

        StartPosition = WinForms.FormStartPosition.CenterScreen;
        Size = new System.Drawing.Size(1280, 820);
        MinimumSize = new System.Drawing.Size(800, 500);
        WindowState = WinForms.FormWindowState.Maximized;
        Controls.Add(_web);

        Load += async (_, _) => await InitializeAsync(startUrl, browserFolder, userDataFolder, devTools);
    }

    private async Task InitializeAsync(string startUrl, string? browserFolder, string userDataFolder, bool devTools)
    {
        try
        {
            var options = new CoreWebView2EnvironmentOptions
            {
                Language = "ru-RU",
                // Кэш браузера пишется на флешку — ограничиваем его размер (20 МБ)
                AdditionalBrowserArguments = "--disk-cache-size=20971520",
            };
            var environment = await CoreWebView2Environment.CreateAsync(browserFolder, userDataFolder, options);
            await _web.EnsureCoreWebView2Async(environment);

            var core = _web.CoreWebView2;
            core.Settings.AreDevToolsEnabled = devTools;
            core.Settings.IsStatusBarEnabled = false;
            // Компьютер может быть общим: не запоминаем введённое в формы
            core.Settings.IsPasswordAutosaveEnabled = false;
            core.Settings.IsGeneralAutofillEnabled = false;

            core.DocumentTitleChanged += (_, _) =>
                Text = string.IsNullOrWhiteSpace(core.DocumentTitle) ? _title : core.DocumentTitle;
            core.NewWindowRequested += OnNewWindowRequested;

            core.Navigate(startUrl);
        }
        catch (Exception ex)
        {
            ErrorReporter.Show("Не удалось открыть окно программы", ex);
            Close();
        }
    }

    /// <summary>
    /// Внешние ссылки (не localhost) — в системный браузер, если он есть.
    /// Локальные (документы из /docs, target="_blank") — в стандартном окне WebView2:
    /// PDF откроется во встроенном просмотрщике.
    /// </summary>
    private static void OnNewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
    {
        if (!Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) || uri.IsLoopback) return;

        e.Handled = true;
        try { Process.Start(new ProcessStartInfo(e.Uri) { UseShellExecute = true }); }
        catch { ErrorReporter.ShowWarning($"Не удалось открыть внешнюю ссылку:\n{e.Uri}"); }
    }
}
