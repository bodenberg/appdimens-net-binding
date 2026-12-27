using Android.Util;

namespace AppDimens.Binding.Smoke;

/// <summary>
/// Compares values returned by the bound AAR with the expected ones and writes the result to logcat, where
/// scripts/run-binding-smoke.sh reads it: one "SELFCHECK FAIL" line per difference and one "SELFCHECK DONE" per run.
/// </summary>
public sealed class SelfCheck(string reason)
{
    const string Tag = "SELFCHECK";
    int _total;
    int _failed;

    public void Equal(string name, Func<float> actual, float expected) =>
        Check(name, actual, v => MathF.Abs(v - expected) <= 0.001f * MathF.Max(1f, MathF.Abs(expected)), $"{expected}");

    /// <summary>
    /// The XML resources grow in steps of at most 15 dp of screen, so the value is at most one step behind. Android itself
    /// converts it to pixels: since Android 14 large text grows less than small text when the user asks for larger text.
    /// <paramref name="convertedTwice"/> is for a known defect of an old AAR, which converts the converted value again.
    /// </summary>
    public void ResourceStep(string name, Func<float> actual, int baseValue, int screenDp, ComplexUnitType unit, DisplayMetrics screen,
        bool convertedTwice = false)
    {
        float Convert(float value)
        {
            var px = TypedValue.ApplyDimension(unit, value, screen);
            return convertedTwice ? TypedValue.ApplyDimension(unit, px / screen.Density, screen) : px;
        }
        var low = Convert(baseValue * MathF.Max(screenDp - 15, 0) / 300f);
        var high = Convert(baseValue * screenDp / 300f);
        Check(name, actual, v => v > low - 0.5f && v < high + 0.5f, $"{low}..{high}");
    }

    public void Check(string name, Func<float> actual, Func<float, bool> accept, string expected)
    {
        _total++;
        try
        {
            var value = actual();
            if (float.IsFinite(value) && accept(value)) return;
            Fail(name, $"{value}, expected {expected}");
        }
        catch (Exception e)
        {
            // A missing Java method or class (R8, wrong Kotlin or AndroidX version) arrives here.
            Fail(name, $"{e.GetType().Name}: {e.Message}");
        }
    }

    void Fail(string name, string message)
    {
        _failed++;
        Log.Error(Tag, $"SELFCHECK FAIL {reason} {name}: {message}");
    }

    public void Done(string screen) => Log.Info(Tag, $"SELFCHECK DONE {reason} total={_total} failed={_failed} screen={screen}");
}
