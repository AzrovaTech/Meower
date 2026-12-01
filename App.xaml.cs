using System.ComponentModel;
using System.Windows;

namespace Meower;

public partial class App : Application
{
    private LetterKeyFilter? letterKeyFilter;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            letterKeyFilter = new LetterKeyFilter();
        }
        catch (Win32Exception error)
        {
            MessageBox.Show($"Meower could not start the keyboard filter.\n\n{error.Message}",
                "Meower", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        letterKeyFilter?.Dispose();
        base.OnExit(e);
    }
}
