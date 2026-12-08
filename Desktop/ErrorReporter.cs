using WinForms = System.Windows.Forms;

namespace MyMvcApp.Desktop;

/// <summary>
/// Консоли нет, поэтому ошибки показываем в окне сообщения и пишем в UserData\logs —
/// пользователь может прислать файл разработчику.
/// </summary>
static class ErrorReporter
{
    public static string? LogDirectory { get; set; }

    public static void Show(string title, Exception? exception)
    {
        var logFile = Write(title, exception);
        var text = $"{title}.\n\n{exception?.GetBaseException().Message}";
        if (logFile is not null)
            text += $"\n\nПодробности сохранены в файл:\n{logFile}";

        WinForms.MessageBox.Show(text, Program.AppTitle + " — ошибка",
            WinForms.MessageBoxButtons.OK, WinForms.MessageBoxIcon.Error);
    }

    public static void ShowWarning(string text) =>
        WinForms.MessageBox.Show(text, Program.AppTitle,
            WinForms.MessageBoxButtons.OK, WinForms.MessageBoxIcon.Warning);

    private static string? Write(string title, Exception? exception)
    {
        try
        {
            if (LogDirectory is null) return null;
            Directory.CreateDirectory(LogDirectory);
            var file = Path.Combine(LogDirectory, $"error-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
            File.WriteAllText(file, $"{DateTime.Now:O}\n{title}\n\n{exception}");
            return file;
        }
        catch
        {
            return null; // флешка только для чтения или переполнена — хотя бы покажем окно
        }
    }
}
