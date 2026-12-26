using AppDimens.Samples;

namespace AppDimens.WinForms.Sample;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        SampleScreens.Install();
        using var form = new MainForm();
        if (SampleSnapshot.Folder(args) is { } folder)
        {
            form.Show();
            form.TakeSnapshots(folder);
            return;
        }
        Application.Run(form);
    }
}
