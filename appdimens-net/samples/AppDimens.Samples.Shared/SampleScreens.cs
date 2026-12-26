using AppDimens.Net;
using AppDimens.Net.Common;
using AppDimens.Net.Core;
using AppDimens.Net.Custom;

namespace AppDimens.Samples;

/// <summary>A screen to calculate for. Sizes in dp; <see cref="Density"/> is pixels per dp.</summary>
/// <param name="SplitScreenOf">Smallest width of the whole device when the app only has a part of it (split screen).</param>
public sealed record SampleScreen(SampleText Name, int WidthDp, int HeightDp, float Density, DeviceClass Device,
    UiModeType UiMode = UiModeType.Normal, int? SplitScreenOf = null)
{
    public IAppDimensContext WithFontScale(float fontScale) => new SampleContext(this, fontScale);
}

/// <summary>The screens offered by every sample app. The first choice of the apps, the real window, is not in this list.</summary>
public static class SampleScreens
{
    public static readonly SampleText Window = ("This window", "Esta janela");

    public static readonly IReadOnlyList<SampleScreen> All =
    [
        new(("Phone, portrait", "Celular, retrato"), 360, 800, 3f, DeviceClass.Phone),
        new(("Phone, landscape", "Celular, paisagem"), 800, 360, 3f, DeviceClass.Phone),
        new(("Phone, split screen", "Celular, tela dividida"), 360, 320, 3f, DeviceClass.Phone, SplitScreenOf: 360),
        new(("Tablet, portrait", "Tablet, retrato"), 800, 1280, 2f, DeviceClass.Tablet),
        new(("Tablet, split screen", "Tablet, tela dividida"), 400, 800, 2f, DeviceClass.Tablet, SplitScreenOf: 800),
        new(("Desktop", "Computador"), 1440, 900, 1f, DeviceClass.Desktop),
        new(("TV", "TV"), 960, 540, 2f, DeviceClass.Tv, UiModeType.Television),
        new(("Watch", "Relógio"), 200, 200, 2f, DeviceClass.Watch, UiModeType.Watch),
    ];

    /// <summary>
    /// Tells the custom strategies the device of each simulated screen. Call it once when the app starts: on a desktop
    /// system every other context is a desktop, whatever its size.
    /// </summary>
    public static void Install() => CustomDimens.DeviceClassResolver = context => (context as SampleContext)?.Screen.Device;
}

/// <summary>
/// The smallest possible <see cref="IAppDimensContext"/>: a screen that never changes. Any host can write its own in the
/// same way; for a live window, <see cref="HostDimensScope"/> already does the work.
/// </summary>
public sealed class SampleContext(SampleScreen screen, float fontScale) : IAppDimensContext
{
    public SampleScreen Screen => screen;

    public ScreenConfiguration Configuration { get; } = new(
        screen.WidthDp, screen.HeightDp,
        screen.SplitScreenOf ?? Math.Min(screen.WidthDp, screen.HeightDp),
        (int)MathF.Round(160f * screen.Density), fontScale,
        screen.WidthDp > screen.HeightDp ? ScreenConfiguration.OrientationLandscape : ScreenConfiguration.OrientationPortrait,
        UiMode: 0);

    public float Density => screen.Density;

    public float Xdpi => 160f * screen.Density;

    public bool IsInMultiWindowMode => screen.SplitScreenOf is not null;

    public UiModeType UiModeType => screen.UiMode;

    public IDisposable RegisterConfigurationListener(Action listener) => NeverChanges.Instance;

    private sealed class NeverChanges : IDisposable
    {
        public static readonly NeverChanges Instance = new();
        public void Dispose() { }
    }
}
