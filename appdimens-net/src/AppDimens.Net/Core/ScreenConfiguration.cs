namespace AppDimens.Net.Core;

/// <summary>
/// Immutable snapshot of the window fields that drive dimension resolution.
/// Platform-neutral replacement for Android <c>Configuration</c>; every platform
/// adapter produces this from its native window state.
/// </summary>
/// <remarks>
/// The <c>Screen*Dp</c> sizes are whole dp, as Android reports them. A desktop window can have a fraction (411.43 dp):
/// <see cref="OfWindow"/> keeps it, and every calculation reads <see cref="WidthDp"/>, <see cref="HeightDp"/> and
/// <see cref="SmallestWidthDp"/>.
/// </remarks>
public sealed record ScreenConfiguration(
    int ScreenWidthDp,
    int ScreenHeightDp,
    int SmallestScreenWidthDp,
    int DensityDpi,
    float FontScale,
    int Orientation,
    int UiMode)
{
    public const int OrientationUndefined = 0;
    public const int OrientationPortrait = 1;
    public const int OrientationLandscape = 2;

    /// <summary>Synthetic baseline window (300x533 @ 160 dpi) used by tests and defaults.</summary>
    public static readonly ScreenConfiguration Default =
        new(300, 533, 300, 160, 1f, OrientationUndefined, 0);

    private readonly float _widthDp = ScreenWidthDp;
    private readonly float _heightDp = ScreenHeightDp;
    private readonly float _smallestWidthDp = SmallestScreenWidthDp;

    /// <summary>Window width in dp, with its fraction.</summary>
    public float WidthDp { get => ExactOr(_widthDp, ScreenWidthDp); init => _widthDp = value; }

    /// <summary>Window height in dp, with its fraction.</summary>
    public float HeightDp { get => ExactOr(_heightDp, ScreenHeightDp); init => _heightDp = value; }

    /// <summary>Smallest width in dp, with its fraction.</summary>
    public float SmallestWidthDp { get => ExactOr(_smallestWidthDp, SmallestScreenWidthDp); init => _smallestWidthDp = value; }

    /// <summary>Snapshot of a live window: keeps the fraction of its size.</summary>
    /// <param name="widthDp">Width in dp / DIP.</param>
    /// <param name="heightDp">Height in dp / DIP.</param>
    /// <param name="densityDpi">Density × 160.</param>
    /// <param name="fontScale">Font scale, 1 = normal text.</param>
    /// <param name="squareOrientation">Orientation of a window with equal sides.</param>
    public static ScreenConfiguration OfWindow(
        double widthDp, double heightDp, int densityDpi, float fontScale = 1f, int squareOrientation = OrientationUndefined)
    {
        var smallest = Math.Min(widthDp, heightDp);
        return new ScreenConfiguration(
            (int)Math.Round(widthDp), (int)Math.Round(heightDp), (int)Math.Round(smallest), densityDpi, fontScale,
            widthDp > heightDp ? OrientationLandscape : heightDp > widthDp ? OrientationPortrait : squareOrientation, 0)
        {
            WidthDp = (float)widthDp,
            HeightDp = (float)heightDp,
            SmallestWidthDp = (float)smallest,
        };
    }

    // The exact size, unless it belongs to another whole size: `with { ScreenWidthDp = 500 }` alone must mean 500 dp.
    private static float ExactOr(float exact, int whole) => Math.Abs(exact - whole) < 1f ? exact : whole;

    public bool IsLandscape => Orientation == OrientationLandscape;
    public bool IsPortrait => Orientation == OrientationPortrait;
}
