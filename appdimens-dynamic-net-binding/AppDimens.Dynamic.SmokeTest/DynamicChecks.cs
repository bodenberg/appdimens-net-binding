using Android.Content;
using Android.Content.Res;
using AppDimens.Binding.Smoke;
using Com.Appdimens.Dynamic.Code;
using Com.Appdimens.Dynamic.Code.Auto;
using Com.Appdimens.Dynamic.Code.Density;
using Com.Appdimens.Dynamic.Code.Diagonal;
using Com.Appdimens.Dynamic.Code.Fill;
using Com.Appdimens.Dynamic.Code.Fit;
using Com.Appdimens.Dynamic.Code.Fluid;
using Com.Appdimens.Dynamic.Code.Interpolated;
using Com.Appdimens.Dynamic.Code.Logarithmic;
using Com.Appdimens.Dynamic.Code.Percent;
using Com.Appdimens.Dynamic.Code.Perimeter;
using Com.Appdimens.Dynamic.Code.Power;
using DimenSdp = Com.Appdimens.Dynamic.Code.DimenSdp;
using DimenSsp = Com.Appdimens.Dynamic.Code.DimenSsp;
using BoundRange = Com.Appdimens.Dynamic.Core.ResizeRangePx;
using BoundUnits = Com.Appdimens.Dynamic.Code.Units.DimenPhysicalUnits;
#if COMPARE_WITH_APPDIMENS_NET
using AppDimens.Net.Code.Auto;
using AppDimens.Net.Code.Density;
using AppDimens.Net.Code.Diagonal;
using AppDimens.Net.Code.Fill;
using AppDimens.Net.Code.Fit;
using AppDimens.Net.Code.Fluid;
using AppDimens.Net.Code.Interpolated;
using AppDimens.Net.Code.Logarithmic;
using AppDimens.Net.Code.Percent;
using AppDimens.Net.Code.Perimeter;
using AppDimens.Net.Code.Power;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Core;
#endif

namespace AppDimens.Dynamic.SmokeTest;

/// <summary>Calls every bound module on the device and checks the answers.</summary>
static class DynamicChecks
{
    public static void Run(Activity activity, string reason)
    {
        Context c = activity;
        var config = activity.Resources!.Configuration!;
        var density = (int)config.DensityDpi / 160f;
        var check = new SelfCheck(reason);

        check.Equal("sdp(100)", () => DimenSdp.Sdp(c, 100), 100 * config.SmallestScreenWidthDp / 300f * density);
        check.Equal("wdp(100)", () => DimenSdp.Wdp(c, 100), 100 * config.ScreenWidthDp / 300f * density);
        check.Equal("toPxFromInch(1)", () => BoundUnits.ToPxFromInch(1f, activity.Resources), activity.Resources.DisplayMetrics!.Xdpi);
        check.Equal("resize fits", () => new BoundRange(10f, 40f, 0.5f).GetSteps()!.Where(x => x <= 25.2f).Max(), 25f);

#if COMPARE_WITH_APPDIMENS_NET
        var net = new NetContext(config, activity.IsInMultiWindowMode, activity.Resources.DisplayMetrics.Xdpi);
        foreach (var v in new[] { 1, 16, 48, 100, 333 })
        {
            Compare(check, $"scaled {v}",
                [() => DimenSdp.Sdp(c, v), () => DimenSdp.Hdp(c, v), () => DimenSdp.Wdp(c, v), () => DimenSdp.Sdpa(c, v), () => DimenSsp.Ssp(c, v)],
                [v.SdpPx(net), v.HdpPx(net), v.WdpPx(net), v.SdpaPx(net), v.SspPx(net)]);
            Compare(check, $"auto {v}",
                [() => DimenAutoDp.Asdp(c, v), () => DimenAutoDp.Ahdp(c, v), () => DimenAutoDp.Awdp(c, v), () => DimenAutoDp.Asdpa(c, v), () => DimenAutoSp.Assp(c, v)],
                [v.ASdpPx(net), v.AHdpPx(net), v.AWdpPx(net), v.ASdpaPx(net), v.ASspPx(net)]);
            Compare(check, $"percent {v}",
                [() => DimenPercentDp.Psdp(c, v), () => DimenPercentDp.Phdp(c, v), () => DimenPercentDp.Pwdp(c, v), () => DimenPercentDp.Psdpa(c, v), () => DimenPercentSp.Pssp(c, v)],
                [v.PSdpPx(net), v.PHdpPx(net), v.PWdpPx(net), v.PSdpaPx(net), v.PSspPx(net)]);
            Compare(check, $"power {v}",
                [() => DimenPowerDp.Pwsdp(c, v), () => DimenPowerDp.Pwhdp(c, v), () => DimenPowerDp.Pwwdp(c, v), () => DimenPowerDp.Pwsdpa(c, v), () => DimenPowerSp.Pwssp(c, v)],
                [v.PWSdpPx(net), v.PWHdpPx(net), v.PWWdpPx(net), v.PWSdpaPx(net), v.PWSspPx(net)]);
            Compare(check, $"fluid {v}",
                [() => DimenFluidDp.Fsdp(c, v), () => DimenFluidDp.Fhdp(c, v), () => DimenFluidDp.Fwdp(c, v), () => DimenFluidDp.Fsdpa(c, v), () => DimenFluidSp.Fssp(c, v)],
                [v.FSdpPx(net), v.FHdpPx(net), v.FWdpPx(net), v.FSdpaPx(net), v.FSspPx(net)]);
            Compare(check, $"interpolated {v}",
                [() => DimenInterpolatedDp.Isdp(c, v), () => DimenInterpolatedDp.Ihdp(c, v), () => DimenInterpolatedDp.Iwdp(c, v), () => DimenInterpolatedDp.Isdpa(c, v), () => DimenInterpolatedSp.Issp(c, v)],
                [v.ISdpPx(net), v.IHdpPx(net), v.IWdpPx(net), v.ISdpaPx(net), v.ISspPx(net)]);
            Compare(check, $"logarithmic {v}",
                [() => DimenLogarithmicDp.Logsdp(c, v), () => DimenLogarithmicDp.Loghdp(c, v), () => DimenLogarithmicDp.Logwdp(c, v), () => DimenLogarithmicDp.Logsdpa(c, v), () => DimenLogarithmicSp.Logssp(c, v)],
                [v.LOGSdpPx(net), v.LOGHdpPx(net), v.LOGWdpPx(net), v.LOGSdpaPx(net), v.LOGSspPx(net)]);
            Compare(check, $"diagonal {v}",
                [() => DimenDiagonalDp.Dgsdp(c, v), () => DimenDiagonalDp.Dghdp(c, v), () => DimenDiagonalDp.Dgwdp(c, v), () => DimenDiagonalDp.Dgsdpa(c, v), () => DimenDiagonalSp.Dgssp(c, v)],
                [v.DGSdpPx(net), v.DGHdpPx(net), v.DGWdpPx(net), v.DGSdpaPx(net), v.DGSspPx(net)]);
            Compare(check, $"perimeter {v}",
                [() => DimenPerimeterDp.Prsdp(c, v), () => DimenPerimeterDp.Prhdp(c, v), () => DimenPerimeterDp.Prwdp(c, v), () => DimenPerimeterDp.Prsdpa(c, v), () => DimenPerimeterSp.Prssp(c, v)],
                [v.PRSdpPx(net), v.PRHdpPx(net), v.PRWdpPx(net), v.PRSdpaPx(net), v.PRSspPx(net)]);
            Compare(check, $"fit {v}",
                [() => DimenFitDp.Ftsdp(c, v), () => DimenFitDp.Fthdp(c, v), () => DimenFitDp.Ftwdp(c, v), () => DimenFitDp.Ftsdpa(c, v), () => DimenFitSp.Ftssp(c, v)],
                [v.FTSdpPx(net), v.FTHdpPx(net), v.FTWdpPx(net), v.FTSdpaPx(net), v.FTSspPx(net)]);
            Compare(check, $"fill {v}",
                [() => DimenFillDp.Flsdp(c, v), () => DimenFillDp.Flhdp(c, v), () => DimenFillDp.Flwdp(c, v), () => DimenFillDp.Flsdpa(c, v), () => DimenFillSp.Flssp(c, v)],
                [v.FLSdpPx(net), v.FLHdpPx(net), v.FLWdpPx(net), v.FLSdpaPx(net), v.FLSspPx(net)]);
            Compare(check, $"density {v}",
                [() => DimenDensityDp.Dsdp(c, v), () => DimenDensityDp.Dhdp(c, v), () => DimenDensityDp.Dwdp(c, v), () => DimenDensityDp.Dsdpa(c, v), () => DimenDensitySp.Dssp(c, v)],
                [v.DSdpPx(net), v.DHdpPx(net), v.DWdpPx(net), v.DSdpaPx(net), v.DSspPx(net)]);
        }
#endif

#if CUSTOM_MODULE
        // The first steps of a long range: a running sum of 0.1f ends away from 99.9 (fixed after 3.2.0).
        check.Check("resize without drift", () => new BoundRange(0f, 100f, 0.1f).GetSteps()![999], v => MathF.Abs(v - 99.9f) < 0.00002f, "99.9");
        CustomModule(check, c, config, density);
#endif

        check.Done($"{config.ScreenWidthDp}x{config.ScreenHeightDp}dp sw{config.SmallestScreenWidthDp} {(int)config.DensityDpi}dpi font {config.FontScale}");
    }

#if CUSTOM_MODULE
    static void CustomModule(SelfCheck check, Context c, Configuration config, float density)
    {
        const string Formula = "base * pow(sw / 360, 0.8)";
        var factor = MathF.Pow(config.SmallestScreenWidthDp / 360f, 0.8f);
        check.Equal("custom formula px",
            () => Com.Appdimens.Dynamic.Code.Custom.DimenCustom.Cdp(c, 16f, Com.Appdimens.Dynamic.Code.Custom.DimenCustom.Formula(Formula)!),
            16f * factor * density);
        check.Equal("custom formula dp",
            () => Com.Appdimens.Dynamic.Code.Custom.DimenCustom.CdpDp(c, 16f, Com.Appdimens.Dynamic.Code.Custom.DimenCustom.Formula(Formula)!),
            16f * factor);
        check.Check("custom formula sp",
            () => Com.Appdimens.Dynamic.Code.Custom.DimenCustom.Csp(c, 16f, Com.Appdimens.Dynamic.Code.Custom.DimenCustom.Formula(Formula)!),
            v => v > 0f, "a positive value");
        check.Check("custom default strategy",
            () => Com.Appdimens.Dynamic.Code.Custom.DimenCustom.Cdp(c, 16f), v => v > 0f, "a positive value");
    }
#endif

#if COMPARE_WITH_APPDIMENS_NET
    static void Compare(SelfCheck check, string name, Func<float>[] bound, float[] expected)
    {
        string[] kinds = ["sdp", "hdp", "wdp", "sdpa", "ssp"];
        for (var i = 0; i < kinds.Length; i++) check.Equal($"{name} {kinds[i]}", bound[i], expected[i]);
    }

    /// <summary>The device's window, as AppDimens.Net sees it.</summary>
    sealed class NetContext(Configuration c, bool multiWindow, float xdpi) : IAppDimensContext
    {
        public ScreenConfiguration Configuration { get; } = new(c.ScreenWidthDp, c.ScreenHeightDp, c.SmallestScreenWidthDp,
            (int)c.DensityDpi, c.FontScale, (int)c.Orientation, 0);
        public float Density => Configuration.DensityDpi / 160f;
        public float Xdpi => xdpi;
        public bool IsInMultiWindowMode => multiWindow;
        public AppDimens.Net.Common.UiModeType UiModeType => AppDimens.Net.Common.UiModeType.Normal;
    }
#endif
}
