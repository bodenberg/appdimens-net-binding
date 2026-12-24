using AppDimens.Net.Code.Fluid;
using AppDimens.Net.Code.Percent;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Core;
using AppDimens.Net.Maui.Xaml;
using AppDimens.Net.Testing;
using AppDimens.Net.WinForms;
using Xunit;

namespace AppDimens.Net.Tests;

/// <summary>XAML / DimenFunction accept decimals; whole numbers stay bit-identical to the int API.</summary>
public class DecimalDesignValueTests
{
    private static void WithAmbient(FakeAppDimensContext ctx, Action test)
    {
        var previous = AppDimensAmbient.Current;
        AppDimensAmbient.Set(ctx);
        try { test(); }
        finally { AppDimensAmbient.Set(previous); }
    }

    private static float IntApi(DimenFunction f, int v)
    {
        var ctx = AppDimensAmbient.Require();
        if (f == DimenFunction.SpaceW) return v.SpaceWDp(ctx);
        if (f == DimenFunction.SpaceH) return v.SpaceHDp(ctx);
        var type = f.ToString() switch
        {
            ['F', ..] => typeof(FluidExtensions),
            ['P', ..] => typeof(PercentExtensions),
            _ => typeof(ScaledExtensions),
        };
        return (float)type.GetMethod(f.ToString(), [typeof(int)])!.Invoke(null, [v])!;
    }

    public static TheoryData<FakeAppDimensContext> Contexts() => new() { Fx.Phone(), Fx.Tablet(), Fx.Desktop(), Fx.FoldableMultiWindow() };

    [Theory]
    [MemberData(nameof(Contexts))]
    public void Whole_numbers_are_bit_identical_to_the_int_functions(FakeAppDimensContext ctx) => WithAmbient(ctx, () =>
    {
        foreach (var f in Enum.GetValues<DimenFunction>())
            for (var v = -20; v <= 600; v++)
            {
                Assert.Equal((double)IntApi(f, v), f.Evaluate((double)v));
                Assert.Equal((double)IntApi(f, v), f.Evaluate(v));
            }
    });

    [Theory]
    [MemberData(nameof(Contexts))]
    public void Decimals_land_halfway_between_their_neighbours(FakeAppDimensContext ctx) => WithAmbient(ctx, () =>
    {
        if (ctx.IsInMultiWindowMode) return;
        foreach (var f in Enum.GetValues<DimenFunction>())
            Assert.Equal((f.Evaluate(10) + f.Evaluate(11)) / 2, f.Evaluate(10.5), 3);
    });

    [Fact]
    public void Maui_extensions_and_converters_keep_decimals() => WithAmbient(Fx.Phone(), () =>
    {
        (DimenMarkupExtension Ext, double Factor)[] all =
        [
            (new SdpExtension(), 1.2), (new SdpaExtension(), 16.Sdpa() / 16d), (new HdpExtension(), 740 / 300d),
            (new WdpExtension(), 1.2), (new SspExtension(), 1.2), (new FsdpExtension(), 10.FSdp() / 10d), (new PsdpxExtension(), 3.6),
        ];
        foreach (var (ext, factor) in all)
        {
            ext.Value = 10.5;
            Assert.Equal(10.5 * factor, ext.ProvideValue(null!), 3);
        }
        Assert.Equal((double)16.Sdp(), new SdpExtension { Value = 16 }.ProvideValue(null!));

        var culture = System.Globalization.CultureInfo.InvariantCulture;
        Assert.Equal(12.6f, (float)new SdpConverter().Convert(10.5, typeof(double), null, culture), 3);
        Assert.Equal(12.6f, (float)new SspConverter().Convert(10.5, typeof(double), null, culture), 3);
        Assert.Equal(16.Ssp(), new SspConverter().Convert(16, typeof(double), null, culture));
    });
}
