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

    private readonly int _widthWhole = ScreenWidthDp;
    private readonly float _widthDp = ScreenWidthDp;
    private readonly int _heightWhole = ScreenHeightDp;
    private readonly float _heightDp = ScreenHeightDp;
    private readonly int _smallestWidthWhole = SmallestScreenWidthDp;
    private readonly float _smallestWidthDp = SmallestScreenWidthDp;

    /// <summary>Window width in whole dp. Setting it also sets <see cref="WidthDp"/> to the same size.</summary>
    public int ScreenWidthDp { get => _widthWhole; init { _widthWhole = value; _widthDp = value; } }

    /// <summary>Window width in dp, with its fraction. In a <c>with</c> expression, set it after <see cref="ScreenWidthDp"/>.</summary>
    public float WidthDp { get => _widthDp; init => _widthDp = value; }

    /// <summary>Window height in whole dp. Setting it also sets <see cref="HeightDp"/> to the same size.</summary>
    public int ScreenHeightDp { get => _heightWhole; init { _heightWhole = value; _heightDp = value; } }

    /// <summary>Window height in dp, with its fraction. In a <c>with</c> expression, set it after <see cref="ScreenHeightDp"/>.</summary>
    public float HeightDp { get => _heightDp; init => _heightDp = value; }

    /// <summary>Smallest width in whole dp. Setting it also sets <see cref="SmallestWidthDp"/> to the same size.</summary>
    public int SmallestScreenWidthDp { get => _smallestWidthWhole; init { _smallestWidthWhole = value; _smallestWidthDp = value; } }

    /// <summary>Smallest width in dp, with its fraction. In a <c>with</c> expression, set it after <see cref="SmallestScreenWidthDp"/>.</summary>
    public float SmallestWidthDp { get => _smallestWidthDp; init => _smallestWidthDp = value; }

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

    public bool IsLandscape => Orientation == OrientationLandscape;
    public bool IsPortrait => Orientation == OrientationPortrait;
}
