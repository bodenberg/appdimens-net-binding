using System.Windows;
using AppDimens.Samples;

namespace AppDimens.Wpf.Sample;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        SampleScreens.Install();
        var window = new MainWindow();
        window.Show();
        if (SampleSnapshot.Folder(e.Args) is { } folder)
        {
            window.TakeSnapshots(folder);
            Shutdown();
        }
    }
}
