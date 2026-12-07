using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace MyMvcApp.Data;

/// <summary>Все пути программы — внутри UserData рядом с exe (буква диска не важна).</summary>
public sealed record AppPaths(string DataDirectory)
{
    public string DatabaseFile     => Path.Combine(DataDirectory, "medical-equipment.db");
    public string BackupDirectory  => Path.Combine(DataDirectory, "backup");
    public string DocsDirectory    => Path.Combine(DataDirectory, "docs");
    public string KeysDirectory    => Path.Combine(DataDirectory, "keys");
    public string LogsDirectory    => Path.Combine(DataDirectory, "logs");
    public string WebViewDirectory => Path.Combine(DataDirectory, "webview"); // кэш окна, можно удалять

    public string ConnectionString => new SqliteConnectionStringBuilder
    {
        DataSource = DatabaseFile,
        DefaultTimeout = 30, // ждать блокировку, а не падать с "database is locked"
        Pooling = false,     // файл отпускается сразу -> флешку можно извлечь после выхода
    }.ToString();

    /// <summary>Уникально для папки: две разные копии программы друг другу не мешают.</summary>
    public string InstanceName => "MedicalEquipment_" + Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(DataDirectory.ToLowerInvariant())))[..16];

    public static AppPaths FromBaseDirectory(string baseDirectory) =>
        new(Path.Combine(baseDirectory, "UserData"));

    public void EnsureCreated()
    {
        Directory.CreateDirectory(DataDirectory);
        Directory.CreateDirectory(BackupDirectory);
        Directory.CreateDirectory(DocsDirectory);
        Directory.CreateDirectory(KeysDirectory);
        Directory.CreateDirectory(LogsDirectory);
        Directory.CreateDirectory(WebViewDirectory);
    }
}
