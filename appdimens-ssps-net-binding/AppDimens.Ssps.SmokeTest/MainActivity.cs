using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AppDimens.Binding.Smoke;
using Com.Appdimens.Ssps;
using Com.Appdimens.Ssps.Code;

namespace AppDimens.Ssps.SmokeTest;

[Activity(
    Label = "@string/app_name",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation
        | ConfigChanges.ScreenSize
        | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize
        | ConfigChanges.UiMode
        | ConfigChanges.Density)]
public class MainActivity : Activity
{
    TextView? _result;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        SetContentView(Resource.Layout.activity_main);
        _result = FindViewById<TextView>(Resource.Id.smoke_result);

        SspsConfig.Warmup(this);
        SspsConfig.DimensionsShouldRefresh += OnDimensionsShouldRefresh;
        ApplyDimens("OnCreate");
    }

    protected override void OnDestroy()
    {
        SspsConfig.DimensionsShouldRefresh -= OnDimensionsShouldRefresh;
        base.OnDestroy();
    }

    void OnDimensionsShouldRefresh(object? sender, Configuration? e)
    {
        Android.Util.Log.Info("SmokeTest", "SspsConfig.DimensionsShouldRefresh fired");
    }

    public override void OnConfigurationChanged(Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);
        SspsConfig.OnConfigurationChanged(this, newConfig);
        ApplyDimens("OnConfigurationChanged");
    }

    void ApplyDimens(string reason)
    {
        float sspPx = DimenSsp.Ssp(this, 100);
        float sspaPx = DimenSsp.Sspa(this, 100);
        float rotatePx = DimenSsp.SspRotate(this, 16, 24);
        float modePx = DimenSsp.SspMode(this, 16, 28, Com.Appdimens.Ssps.Common.UiModeType.Normal);
        // Novo: sobrecarga com FoldingFeature (dobráveis) — null = sem dobra
        float modeFoldPx = DimenSsp.SspMode(this, 16, 28, Com.Appdimens.Ssps.Common.UiModeType.Normal, null);

        Android.Util.Log.Info(
            "SmokeTest",
            "{0}: DimenSsp.Ssp(100)={1}px Sspa(100)={2}px Rotate={3}px Mode={4}px ModeFold={5}px",
            reason, sspPx, sspaPx, rotatePx, modePx, modeFoldPx);

        if (_result != null)
        {
            _result.Text =
                $"{GetString(Resource.String.smoke_hint)}\n" +
                $"{reason}\n" +
                $"ssp(100) = {sspPx}px\n" +
                $"sspa(100) = {sspaPx}px (aspect-ratio)\n" +
                $"sspRotate(16/24) = {rotatePx}px\n" +
                $"sspMode(16/28) = {modePx}px\n" +
                $"(binding OK · {reason})";
        }

        var config = Resources!.Configuration!;
        var unit = Android.Util.ComplexUnitType.Sp;
        var screen = Resources.DisplayMetrics!;
        var dp = Android.Util.ComplexUnitType.Dip;
        var smallWidth = Com.Appdimens.Ssps.Common.DpQualifier.SmallWidth!;
#if AAR_3_2_0
        const bool fontScaleTwice = true;
#else
        const bool fontScaleTwice = false;
#endif
        var check = new SelfCheck(reason);
        foreach (var v in new[] { 1, 16, 100, 600 })
        {
            check.ResourceStep($"ssp({v})", () => DimenSsp.Ssp(this, v), v, config.SmallestScreenWidthDp, unit, screen, fontScaleTwice);
            check.ResourceStep($"hsp({v})", () => DimenSsp.Hsp(this, v), v, config.ScreenHeightDp, unit, screen, fontScaleTwice);
            check.ResourceStep($"wsp({v})", () => DimenSsp.Wsp(this, v), v, config.ScreenWidthDp, unit, screen, fontScaleTwice);
            // Without the font scale. The same defect leaves it applied once here.
            check.ResourceStep($"sem({v})", () => DimenSsp.Sem(this, v), v, config.SmallestScreenWidthDp, fontScaleTwice ? unit : dp, screen);
            // The way around the defect that the README gives: right with every version.
            check.ResourceStep($"resource({v})", () => Resources.GetDimension(DimenSsp.GetResourceId(this, smallWidth, v)), v,
                config.SmallestScreenWidthDp, unit, screen);
        }
        check.Equal("mode without a fold", () => modeFoldPx, modePx);
        check.Equal("low-level call", () => DimenSsp.GetDimensionInSpPx(this, smallWidth, 16, Com.Appdimens.Ssps.Common.Inverter.Default!, true),
            DimenSsp.Ssp(this, 16));
        check.Done($"{config.ScreenWidthDp}x{config.ScreenHeightDp}dp sw{config.SmallestScreenWidthDp} {(int)config.DensityDpi}dpi font {config.FontScale}");
    }
}
