using AppDimens.Net.Custom;

namespace AppDimens.Samples;

/// <summary>Custom strategies, written in code and read from JSON. Declare them once, never inside a layout pass.</summary>
public static class SampleCustom
{
    /// <summary>Factor: the number that multiplies every value.</summary>
    public static readonly ScalingStrategy Product = CustomScaleStrategy.Create(s => s.Clamp(s.Width / 360f, 0.85f, 1.8f));

    /// <summary>Formula: the final value; <c>Base</c> is the 16 of <c>16.Cdp(Hud)</c>.</summary>
    public static readonly ScalingStrategy Hud = ScalingStrategy.Formula(s => s.Base * s.Pow(s.Sw / 360f, 0.8f));

    /// <summary>Full configuration: reference screen, curve, limits and rules per device.</summary>
    public static readonly ScalingStrategy Reading = ScalingStrategy.Define("sample-reading", b =>
    {
        b.SetReference(360, 640);
        b.Curve = ScalingCurve.Power(0.5f);
        b.Clamp(0.9f, 1.5f);
        b.On(DeviceClass.Tv, r => r.Multiply(0.8f));
    }, register: false);

    public const string CodeSource =
        """
        var Product = CustomScaleStrategy.Create(s => s.Clamp(s.Width / 360f, 0.85f, 1.8f));
        var Hud     = ScalingStrategy.Formula(s => s.Base * s.Pow(s.Sw / 360f, 0.8f));
        var Reading = ScalingStrategy.Define("sample-reading", b =>
        {
            b.SetReference(360, 640);
            b.Curve = ScalingCurve.Power(0.5f);
            b.Clamp(0.9f, 1.5f);
            b.On(DeviceClass.Tv, r => r.Multiply(0.8f));
        });
        """;

    /// <summary>The text of <c>appdimens-strategies.json</c>. The same file loads on every AppDimens platform.</summary>
    public static readonly string JsonSource = ReadJson();

    private static readonly IReadOnlyDictionary<string, ScalingStrategy> FromJson = ScalingStrategies.LoadJson(JsonSource);

    public static readonly ScalingStrategy Brand = FromJson["sample-brand"];
    public static readonly ScalingStrategy BrandText = FromJson["sample-brand-text"];
    public static readonly ScalingStrategy JsonHud = FromJson["sample-hud"];

    private static string ReadJson()
    {
        using var stream = typeof(SampleCustom).Assembly.GetManifestResourceStream("appdimens-strategies.json")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
