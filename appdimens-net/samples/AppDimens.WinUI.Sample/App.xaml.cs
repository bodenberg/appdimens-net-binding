using AppDimens.Samples;
using Microsoft.UI.Xaml;

namespace AppDimens.WinUI.Sample;

public partial class App : Application
{
    private MainWindow? _window;

    public App() => InitializeComponent();

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        SampleScreens.Install();
        _window = new MainWindow();
        _window.Activate();
        if (SampleSnapshot.Folder(Environment.GetCommandLineArgs()) is not { } folder) return;
        try
        {
            await _window.TakeSnapshots(folder);
            Environment.Exit(0);
        }
        catch (Exception e)
        {
            // A window app has no console: leave the reason next to the pictures.
            File.WriteAllText(Path.Combine(folder, "winui-error.txt"), e.ToString());
            Environment.Exit(1);
        }
    }
}
