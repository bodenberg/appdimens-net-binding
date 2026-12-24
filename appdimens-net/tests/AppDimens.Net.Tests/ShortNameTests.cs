using System.Reflection;
using AppDimens.Net.Code.Percent;
using AppDimens.Net.Code.Power;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Code.Units;
using AppDimens.Net.Common;
using AppDimens.Net.Core;
using AppDimens.Net.Testing;
using Xunit;

namespace AppDimens.Net.Tests;

/// <summary>Every short name of the AppDimens standard exists and is the kernel with the right axis, inverter and flags.</summary>
public class ShortNameTests
{
    private static readonly (string Token, Inverter Inverter)[][] Tokens =
    [
        [("", Inverter.Default), ("Ph", Inverter.SwToPh), ("Lh", Inverter.SwToLh), ("Pw", Inverter.SwToPw), ("Lw", Inverter.SwToLw)],
        [("", Inverter.Default), ("Lw", Inverter.PhToLw), ("Pw", Inverter.LhToPw)],
        [("", Inverter.Default), ("Lh", Inverter.PwToLh), ("Ph", Inverter.LwToPh)],
    ];

    private static FakeAppDimensContext Ctx(int w, int h, float fontScale = 1f, bool split = false) =>
        new(new ScreenConfiguration(w, h, split ? Math.Max(w, h) : Math.Min(w, h), 320, fontScale,
            w > h ? ScreenConfiguration.OrientationLandscape : ScreenConfiguration.OrientationPortrait, 0)) { IsInMultiWindowMode = split };

    [Theory]
    [InlineData("AppDimens.Net", "DynamicScaled", "")]
    [InlineData("AppDimens.Net.Auto", "Auto", "A")]
    [InlineData("AppDimens.Net.Percent", "Percent", "P")]
    [InlineData("AppDimens.Net.Power", "Power", "PW")]
    [InlineData("AppDimens.Net.Fluid", "Fluid", "F")]
    [InlineData("AppDimens.Net.Interpolated", "Interpolated", "I")]
    [InlineData("AppDimens.Net.Logarithmic", "Logarithmic", "LOG")]
    [InlineData("AppDimens.Net.Diagonal", "Diagonal", "DG")]
    [InlineData("AppDimens.Net.Perimeter", "Perimeter", "PR")]
    [InlineData("AppDimens.Net.Fit", "Fit", "FT")]
    [InlineData("AppDimens.Net.Fill", "Fill", "FL")]
    [InlineData("AppDimens.Net.Density", "Density", "D")]
    public void Every_name_is_its_kernel(string assembly, string kernel, string prefix)
    {
        var methods = Assembly.Load(assembly).GetExportedTypes().Where(t => t is { IsAbstract: true, IsSealed: true })
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static)).ToArray();
        var toDp = methods.Single(m => m.Name == $"To{kernel}Dp" && m.GetParameters()[0].ParameterType == typeof(float));
        // How C# resolves v.Name() and v.Name(ctx): the rest of the parameters is optional.
        MethodInfo[] Find(string name, Type value, bool context) => methods.Where(m => m.Name == name && m.GetParameters() is { } p
            && p[0].ParameterType == value && (context
                ? p.Length > 1 && p[1].ParameterType == typeof(IAppDimensContext) && p.Skip(2).All(x => x.IsOptional)
                : p.Skip(1).All(x => x.IsOptional))).ToArray();
        float Call(MethodInfo m, params object?[] given) =>
            (float)m.Invoke(null, m.GetParameters().Select((p, i) => i < given.Length ? given[i] : p.DefaultValue).ToArray())!;

        var before = AppDimensAmbient.Current;
        try
        {
            foreach (var ctx in new[] { Ctx(411, 891, 1.3f), Ctx(1280, 800, 0.85f), Ctx(411, 700, 1.5f, split: true) })
            {
                AppDimensAmbient.Set(ctx);
                foreach (var axis in Enum.GetValues<DpQualifier>())
                foreach (var (token, inverter) in Tokens[(int)axis])
                foreach (var kind in new[] { "dp", "sp", "em" })
                foreach (var flags in new[] { "", "a", "i", "ia" })
                foreach (var px in new[] { "", "Px" })
                {
                    var name = prefix + "SHW"[(int)axis] + kind + token + flags + px;
                    var expected = Call(toDp, 16f, ctx, axis, inverter, flags.Contains('i'), flags.Contains('a'), null)
                        * (kind == "sp" ? ctx.Configuration.FontScale : 1f) * (px == "" ? 1f : 2f);
                    foreach (var value in new object[] { 16, 16.0 })
                    foreach (var context in new[] { true, false })
                    {
                        var found = Find(name, value.GetType(), context);
                        Assert.True(found.Length == 1, $"{name}({value.GetType().Name}{(context ? ", ctx" : "")}): {found.Length} methods");
                        var actual = context ? Call(found[0], value, ctx) : Call(found[0], value);
                        Assert.True(MathF.Abs(actual - expected) <= 1e-5f * MathF.Abs(expected),
                            $"{name}: expected {expected}, got {actual}");
                    }
                }
            }
        }
        finally { AppDimensAmbient.Set(before); }
    }

    [Fact]
    public void Orientation_tokens_read_the_axis_they_name()
    {
        var (portrait, landscape) = (Ctx(400, 900), Ctx(900, 400));
        Assert.Equal(27f, 9.SdpPh(portrait), 4);     // height, only in portrait
        Assert.Equal(12f, 9.SdpPh(landscape), 4);
        Assert.Equal(27f, 9.SdpLw(landscape), 4);    // width, only in landscape
        Assert.Equal(12f, 9.SdpLw(portrait), 4);
        Assert.Equal(27f, 9.HdpLw(landscape), 4);    // height that reads the width in landscape
        Assert.Equal(27f, 9.HdpLw(portrait), 4);
        Assert.Equal(12f, 9.HdpPw(portrait), 4);     // height that reads the width in portrait
        Assert.Equal(12f, 9.WdpLh(landscape), 4);    // width that reads the height in landscape
        Assert.Equal(12f, 9.WdpLh(portrait), 4);
        Assert.Equal(27f, 9.WdpPh(portrait), 4);     // width that reads the height in portrait
        Assert.Equal(9.PWHdp(portrait), 9.PWSdpPh(portrait));
        Assert.Equal(9.SdpPha(portrait), 9.SdpPh(portrait, ar: true));
    }

    [Fact]
    public void Text_grows_with_the_font_scale_and_em_does_not()
    {
        var before = AppDimensAmbient.Current;
        try
        {
            var (normal, large) = (Ctx(400, 900), Ctx(400, 900, 1.5f));
            Assert.Equal(1.5f * 15.Ssp(normal), 15.Ssp(large), 4);
            Assert.Equal(30f, 15.Ssp(large), 4);
            Assert.Equal(20f, 15.Sem(large), 4);
            Assert.Equal(30f, DimenSsp.Ssp(large, 15), 4);
            Assert.Equal(20f, DimenSsp.Sem(large, 15), 4);
            Assert.Equal(5f * 4f * 1.5f, 5.SpaceWSp(large), 4);
            Assert.Equal(5f * 4f, 5.SpaceWSp(large, fontScale: false), 4);
            AppDimensAmbient.Set(large);
            Assert.Equal(30f, 15.ScaledSp().Ssp(), 4);
            Assert.Equal(20f, 15.ScaledSp().Sdp(), 4);
            Assert.Equal(15.Hsp(), 15.ScaledSp().Hsp());
            Assert.Equal(15.Wsp(), 15.ScaledSp().Wsp());
        }
        finally { AppDimensAmbient.Set(before); }
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void A_font_scale_that_makes_no_sense_counts_as_one(float fontScale) =>
        Assert.Equal(20f, 15.Ssp(Ctx(400, 900, fontScale)), 4);

    [Fact]
    public void Units_use_the_ambient_window_when_no_context_is_given()
    {
        var before = AppDimensAmbient.Current;
        try
        {
            var ctx = Ctx(400, 900, 1.5f);
            AppDimensAmbient.Set(ctx);
            Assert.Equal(320f, DimenPhysicalUnits.ToPxFromInch(1f));
            Assert.Equal(DimenPhysicalUnits.ToSpFromMm(4f, ctx), DimenPhysicalUnits.ToSpFromMm(4f));
            AppDimensAmbient.Set(null);
            Assert.Equal(160f, DimenPhysicalUnits.ToPxFromInch(1f));
        }
        finally { AppDimensAmbient.Set(before); }
    }
}
