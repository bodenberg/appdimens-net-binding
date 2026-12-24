using AppDimens.Net.Code.Fill;
using AppDimens.Net.Code.Fit;
using AppDimens.Net.Code.Interpolated;
using AppDimens.Net.Code.Logarithmic;
using AppDimens.Net.Code.Power;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Common;
using AppDimens.Net.Core;
using AppDimens.Net.Testing;
using Xunit;

namespace AppDimens.Net.Tests;

/// <summary>Fit = min(shorter/300, longer/533); Interpolated / Logarithmic / Power follow the requested axis (KMP parity).</summary>
public class AxisAndFitParityTests
{
    private static FakeAppDimensContext Ctx(int w, int h) => new(new ScreenConfiguration(w, h, Math.Min(w, h), 160, 1f,
        w > h ? ScreenConfiguration.OrientationLandscape : ScreenConfiguration.OrientationPortrait, 0));

    // factor = min(shorter/300, longer/533)
    [Theory]
    [InlineData(300, 533, 1.0)]
    [InlineData(360, 800, 1.2)]                  // tall phone: the width is the tighter side
    [InlineData(800, 1280, 1280.0 / 533)]        // tablet: the height is the tighter side
    [InlineData(1280, 800, 1280.0 / 533)]        // same after rotation
    [InlineData(1366, 768, 768.0 / 300)]
    [InlineData(600, 600, 600.0 / 533)]
    public void Fit_uses_the_tighter_side(int w, int h, double factor)
    {
        var ctx = Ctx(w, h);
        Assert.Equal(16 * factor, 16.ToFitDp(ctx), 3);
        Assert.Equal(16 * factor * ctx.Density, 16f.ToFitPx(ctx), 3);
        Assert.Equal(16 * factor * ctx.Density, 16.FitScaledDp().Ftsdp(ctx), 3);
        Assert.True(16.ToFitDp(ctx) <= 16f.ToFillDp(ctx));
    }

    [Fact]
    public void Fit_is_not_scaled_and_ignores_the_qualifier()
    {
        var ctx = Ctx(800, 1280);
        Assert.NotEqual(16.Sdp(ctx), 16.ToFitDp(ctx), 1);
        foreach (var q in Enum.GetValues<DpQualifier>())
            foreach (var i in Enum.GetValues<Inverter>())
                Assert.Equal(16.ToFitDp(ctx), 16.ToFitDp(ctx, q, i));
    }

    [Fact]
    public void Fit_applies_aspect_ratio_and_multi_window()
    {
        var ctx = Ctx(800, 1280);
        var m = DimenMetrics.From(ctx.Configuration);
        Assert.Equal(16.ToFitDp(ctx) * m.DefaultAspectRatioMultiplier, 16.ToFitDp(ctx, applyAspectRatio: true));
        Assert.Equal(16.ToFitDp(ctx) * (1f + 0.5f * m.LogNormalizedAspectRatio),
            16.ToFitDp(ctx, applyAspectRatio: true, customSensitivityK: 0.5f), 4);

        var split = Ctx(800, 1280);
        split.IsInMultiWindowMode = true;
        Assert.Equal(16f, 16.ToFitDp(split, ignoreMultiWindows: true));
        Assert.Equal(16.ToFitDp(ctx), 16.ToFitDp(split));
    }

    private static double Interp(double d) => 1 + (d / 300 - 1) * 0.5;
    private static double Log(double d) => 1 + 0.4 * Math.Log(d / 300);
    private static double Pow(double d) => Math.Pow(d / 300, 0.75);

    [Theory]
    [InlineData(360, 800)]
    [InlineData(800, 1280)]
    [InlineData(1280, 800)]
    [InlineData(280, 250)] // below the 300 dp reference
    public void Axis_variants_follow_their_axis(int w, int h)
    {
        var ctx = Ctx(w, h);
        var sw = Math.Min(w, h);
        Assert.Equal(16 * Interp(sw), 16.ISdp(ctx), 3);
        Assert.Equal(16 * Interp(h), 16.IHdp(ctx), 3);
        Assert.Equal(16 * Interp(w), 16.IWdp(ctx), 3);
        Assert.Equal(16 * Log(sw), 16.LOGSdp(ctx), 3);
        Assert.Equal(16 * Log(h), 16.LOGHdp(ctx), 3);
        Assert.Equal(16 * Log(w), 16.LOGWdp(ctx), 3);
        Assert.Equal(16 * Pow(sw), 16.PWSdp(ctx), 3);
        Assert.Equal(16 * Pow(h), 16.PWHdp(ctx), 3);
        Assert.Equal(16 * Pow(w), 16.PWWdp(ctx), 3);
        Assert.Equal(16.IHdp(ctx) * ctx.Density, 16.IHdpPx(ctx));
        Assert.Equal(16.LOGHdp(ctx) * ctx.Density, 16.LOGHdpPx(ctx));
        Assert.Equal(16.PWHdp(ctx) * ctx.Density, 16.PWHdpPx(ctx));
        // second read comes from the cache
        Assert.Equal(16 * Interp(h), 16.IHdp(ctx), 3);
    }

    [Fact]
    public void Axis_variants_honour_the_inverter()
    {
        var land = Ctx(1280, 800);
        Assert.Equal(16.IWdp(land), 16f.ToInterpolatedDp(land, DpQualifier.Height, Inverter.PhToLw));
        Assert.Equal(16.LOGWdp(land), 16f.ToLogarithmicDp(land, DpQualifier.SmallWidth, Inverter.SwToLw));
        Assert.Equal(16.PWHdp(land), 16f.ToPowerDp(land, DpQualifier.SmallWidth, Inverter.SwToLh));
    }
}
