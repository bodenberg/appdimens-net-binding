namespace AppDimens.Samples;

/// <summary>
/// A picture the desktop samples take with <c>--snapshot FOLDER</c>: window size, choices and file name. CI runs it on
/// Windows, so a sample that stops opening, or stops following the window, breaks the build.
/// </summary>
public sealed record SampleSnapshot(string Name, int WidthDp, int HeightDp, Action<SampleState> Choose)
{
    /// <summary>Sizes that fit the 1024 × 768 screen of a CI machine: Windows does not open larger windows.</summary>
    public static readonly IReadOnlyList<SampleSnapshot> All =
    [
        new("1-landscape", 1000, 700, _ => { }),
        new("2-portrait", 560, 740, _ => { }),
        new("3-large-text-pt", 1000, 700, s => { s.FontScale = 1.5f; s.Portuguese = true; }),
        new("4-phone-custom", 1000, 700, s => { s.ScreenIndex = 1; s.StrategyIndex = SampleStrategies.All.Count - 1; }),
        new("5-tv-percent", 1000, 700, s => { s.ScreenIndex = 7; s.StrategyIndex = 1; }),
    ];

    /// <summary>The folder after <c>--snapshot</c>, or null for a normal run.</summary>
    public static string? Folder(string[] args)
    {
        var i = Array.IndexOf(args, "--snapshot");
        return i >= 0 && i + 1 < args.Length ? Directory.CreateDirectory(args[i + 1]).FullName : null;
    }

    /// <summary>Fails when a value read in landscape and in portrait did not follow the window.</summary>
    public static void Check(string what, double expected, double actual)
    {
        if (!(Math.Abs(expected - actual) <= 1))
            throw new InvalidOperationException($"{what}: expected {expected:0.##}, got {actual:0.##}");
    }
}
