using AppDimens.Net;
using AppDimens.Net.Code.Resize;
using AppDimens.Net.Core;

namespace AppDimens.Samples;

/// <summary>What the person chose in the app. The same in every sample.</summary>
public sealed class SampleState
{
    /// <summary>0 is the real window; the others are <see cref="SampleScreens.All"/>.</summary>
    public int ScreenIndex { get; set; }

    public int StrategyIndex { get; set; } = SampleStrategies.DefaultIndex;

    /// <summary>Starts with the text size chosen in Windows (Settings, Accessibility, Text size).</summary>
    public float FontScale { get; set; } = SystemTextSize.Read();

    public bool Portuguese { get; set; }

    public SampleStrategy Strategy => SampleStrategies.All[StrategyIndex];

    /// <summary>The context to calculate with: the window (<paramref name="window"/>) or the simulated screen.</summary>
    public IAppDimensContext Context(IAppDimensContext window) =>
        ScreenIndex == 0 ? window : SampleScreens.All[ScreenIndex - 1].WithFontScale(FontScale);

    public string Text(SampleText text) => text.Get(Portuguese);

    /// <summary>Names of the screens, the real window first.</summary>
    public string[] ScreenNames() => [Text(SampleScreens.Window), .. SampleScreens.All.Select(s => Text(s.Name))];

    /// <summary>Names of the strategies with their short name in C#.</summary>
    public static string[] StrategyNames() => [.. SampleStrategies.All.Select(s => $"{s.Name}  ({s.ShortName})")];
}

/// <summary>Every size of the preview card, from one strategy. All in dp; the text sizes include the font scale.</summary>
public sealed record SampleCard(float Padding, float Gap, float Icon, float Corner, float Title, float Body,
    float ButtonWidth, float ButtonHeight)
{
    public static SampleCard Measure(SampleStrategy s, IAppDimensContext c) => new(
        Padding: s.Dp(12, c), Gap: s.Dp(8, c), Icon: s.Dp(40, c), Corner: s.Dp(10, c),
        Title: s.Sp(15, c), Body: s.Sp(11, c),
        ButtonWidth: s.Dp(96, c), ButtonHeight: s.Dp(30, c));
}

/// <summary>The auto-resize box of the samples: text in one line and a square, both as large as the box allows.</summary>
public static class SampleResize
{
    public const float MinWidth = 200, MaxWidth = 480, Height = 96, Inset = 8;

    /// <summary>Font size (dp) of <paramref name="text"/> in one line of the box.</summary>
    public static float FontSize(string text, float boxWidthDp, IAppDimensContext c) =>
        DimenResize.AutoResizeTextPx(text, (boxWidthDp - 2 * Inset) * c.Density, 4, 40, 0.5f, 1, c);

    /// <summary>Side (dp) of the largest square in what is left under a text of <paramref name="fontSize"/>.</summary>
    public static float Square(float boxWidthDp, float fontSize, IAppDimensContext c) =>
        DimenResize.AutoResizeSquarePx((boxWidthDp - 2 * Inset) * c.Density,
            (Height - 2 * Inset - fontSize * 1.5f) * c.Density, 8, 64, 2, c);
}

/// <summary>
/// The text size of Windows. WPF and Windows Forms ignore it, so an app that wants to respect it reads it and gives it to
/// AppDimens once, in <c>HostDimensScope.FontScale</c>. MAUI and WinUI 3 apply it themselves.
/// </summary>
public static class SystemTextSize
{
    /// <summary>1 to 2.25; 1 on other systems.</summary>
    public static float Read()
    {
        if (!OperatingSystem.IsWindows()) return 1f;
        using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Accessibility");
        return key?.GetValue("TextScaleFactor") is int percent ? Math.Clamp(percent / 100f, 1f, 2.25f) : 1f;
    }
}
