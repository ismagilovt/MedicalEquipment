using WinForms = System.Windows.Forms;

namespace MyMvcApp.Desktop;

/// <summary>
/// Повторный запуск exe не открывает вторую копию (две копии писали бы в одну базу),
/// а поднимает уже открытое окно.
/// </summary>
static class SingleInstance
{
    public static void ActivateExisting(string instanceName)
    {
        try
        {
            using var signal = EventWaitHandle.OpenExisting(instanceName + "_activate");
            signal.Set();
        }
        catch
        {
            // Первая копия ещё запускается или зависла
            ErrorReporter.ShowWarning("Программа уже запущена. Подождите, пока откроется её окно.");
        }
    }

    public static IDisposable ListenForActivation(string instanceName, WinForms.Form form)
    {
        var signal = new EventWaitHandle(false, EventResetMode.AutoReset, instanceName + "_activate");
        var stop = new CancellationTokenSource();

        var thread = new Thread(() =>
        {
            var handles = new[] { signal, stop.Token.WaitHandle };
            while (WaitHandle.WaitAny(handles) == 0)
            {
                if (!form.IsHandleCreated || form.IsDisposed) continue;
                try
                {
                form.BeginInvoke((Action)(() =>
                {
                    if (form.WindowState == WinForms.FormWindowState.Minimized)
                        form.WindowState = WinForms.FormWindowState.Normal;
                    // Windows не даёт фоновому процессу просто так перехватить фокус — трюк с TopMost
                    form.TopMost = true;
                    form.TopMost = false;
                    form.Activate();
                }));
                }
                catch (InvalidOperationException) { /* окно закрывается — игнорируем */ }
            }
        })
        { IsBackground = true, Name = "SingleInstanceListener" };
        thread.Start();

        return new Listener(signal, stop, thread);
    }

    private sealed class Listener(EventWaitHandle signal, CancellationTokenSource stop, Thread thread) : IDisposable
    {
        public void Dispose()
        {
            // Сначала дождаться выхода потока, потом освобождать хэндлы — иначе при закрытии
            // окна возможна ObjectDisposedException в фоновом потоке.
            stop.Cancel();
            thread.Join(TimeSpan.FromSeconds(1));
            stop.Dispose();
            signal.Dispose();
        }
    }
}
