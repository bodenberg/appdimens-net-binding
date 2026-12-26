using AppDimens.Net.Common;
using AppDimens.Net.Core;

namespace AppDimens.Net.Code.Units;

/// <summary>
/// Physical units (mm / cm / inch) — approximate real-world size on screen,
/// density-based: <c>mm / 25.4 = cm / 2.54 = inches</c>, <c>dp = inches × ppi / density</c>.
/// </summary>
public static class DimenPhysicalUnits
{
    private const float MmToInchFactor = 25.4f;

    // Without a context: the ambient window, or 160 dpi before there is one.
    private static float DensityOf(IAppDimensContext? ctx) => (ctx ?? AppDimensAmbient.Current)?.Density ?? 1f;
    private static float XdpiOf(IAppDimensContext? ctx) => (ctx ?? AppDimensAmbient.Current)?.Xdpi ?? 160f;
    private static float FontScaleOf(IAppDimensContext? ctx) =>
        (ctx ?? AppDimensAmbient.Current) is { } window ? TextScale.Of(window) : 1f;

    public static float ToDpFromMm(float mm, IAppDimensContext? ctx = null) =>
        mm * XdpiOf(ctx) / MmToInchFactor / DensityOf(ctx);

    public static float ToDpFromCm(float cm, IAppDimensContext? ctx = null) =>
        ToDpFromMm(cm * 10f, ctx);

    public static float ToDpFromInch(float inch, IAppDimensContext? ctx = null) =>
        inch * XdpiOf(ctx) / DensityOf(ctx);

    public static float ToPxFromMm(float mm, IAppDimensContext? ctx = null) =>
        ToDpFromMm(mm, ctx) * DensityOf(ctx);

    public static float ToPxFromCm(float cm, IAppDimensContext? ctx = null) =>
        ToPxFromMm(cm * 10f, ctx);

    public static float ToPxFromInch(float inch, IAppDimensContext? ctx = null) =>
        ToDpFromInch(inch, ctx) * DensityOf(ctx);

    // sp = dp / font scale: a toolkit that multiplies text by the font scale draws the exact physical size.
    public static float ToSpFromMm(float mm, IAppDimensContext? ctx = null) =>
        ToPxFromMm(mm, ctx) / (DensityOf(ctx) * FontScaleOf(ctx));

    public static float ToSpFromCm(float cm, IAppDimensContext? ctx = null) =>
        ToPxFromCm(cm, ctx) / (DensityOf(ctx) * FontScaleOf(ctx));

    public static float ToSpFromInch(float inch, IAppDimensContext? ctx = null) =>
        ToPxFromInch(inch, ctx) / (DensityOf(ctx) * FontScaleOf(ctx));

    /// <summary>Radius in dp of a circle with this diameter.</summary>
    public static float RadiusFromDiameter(float diameter, UnitType unitType, IAppDimensContext? ctx = null) =>
        ToDp(diameter, unitType, ctx) / 2f;

    /// <summary>Radius in dp of a circle with this circumference.</summary>
    public static float RadiusFromCircumference(float circumference, UnitType unitType, IAppDimensContext? ctx = null) =>
        ToDp(circumference, unitType, ctx) / (2f * MathF.PI);

    private static float ToDp(float value, UnitType unitType, IAppDimensContext? ctx) => unitType switch
    {
        UnitType.Mm => ToDpFromMm(value, ctx),
        UnitType.Cm => ToDpFromCm(value, ctx),
        UnitType.Inch => ToDpFromInch(value, ctx),
        UnitType.Sp => value * FontScaleOf(ctx),
        UnitType.Px => value / DensityOf(ctx),
        _ => value,
    };
}
