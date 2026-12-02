using Microsoft.Web.WebView2.Core;

namespace MyMvcApp.Desktop;

static class WebViewRuntime
{
    public const string FixedRuntimeFolderName = "WebView2Runtime";

    public const string NotFoundMessage =
        "На этом компьютере не найден компонент Microsoft Edge WebView2, нужный для окна программы.\n\n" +
        "Варианты:\n" +
        "1. Установить «Microsoft Edge WebView2 Runtime» (бесплатно, с сайта Microsoft).\n" +
        "2. Положить портативную версию WebView2 (Fixed Version) в папку \"" + FixedRuntimeFolderName +
        "\" рядом с программой — см. ПРОЧТИ.txt.";

    /// <summary>
    /// Если рядом с exe лежит папка WebView2Runtime с портативной (Fixed Version) сборкой —
    /// используем её, тогда на компьютере ничего устанавливать не нужно.
    /// </summary>
    public static string? FindFixedRuntime(string baseDirectory)
    {
        var folder = Path.Combine(baseDirectory, FixedRuntimeFolderName);
        return File.Exists(Path.Combine(folder, "msedgewebview2.exe")) ? folder : null;
    }

    public static bool IsAvailable(string? browserFolder)
    {
        try
        {
            return !string.IsNullOrEmpty(CoreWebView2Environment.GetAvailableBrowserVersionString(browserFolder));
        }
        catch (WebView2RuntimeNotFoundException)
        {
            return false;
        }
    }
}
