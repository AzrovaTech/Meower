using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Input;

namespace Meower;

public partial class MainWindow : Window
{
    private readonly Stream soundStream;
    private readonly SoundPlayer soundPlayer;

    public MainWindow()
    {
        InitializeComponent();

        soundStream = Application.GetResourceStream(new Uri("Assets/meow.wav", UriKind.Relative)).Stream;
        soundPlayer = new SoundPlayer(soundStream);
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);
        CommandBox.Focus();
        WindowsVolume.CapAtHalf();
        soundPlayer.PlayLooping();
    }

    protected override void OnClosed(EventArgs e)
    {
        soundPlayer.Stop();
        soundPlayer.Dispose();
        soundStream.Dispose();
        base.OnClosed(e);
    }

    private void CommandBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        e.Handled = true;
        if (string.Equals(CommandBox.Text.Trim(), "meow meow", StringComparison.OrdinalIgnoreCase))
            Close();
    }
}
