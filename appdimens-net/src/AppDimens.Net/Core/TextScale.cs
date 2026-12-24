namespace AppDimens.Net.Core;

/// <summary>
/// The text size the user chose in the system, as the library applies it to the <c>sp</c> names (<c>14.Ssp()</c>).
/// </summary>
/// <remarks>
/// It must be applied only once. WPF and Windows Forms do not apply it, so the context has to carry it
/// (<see cref="HostDimensScope.FontScale"/>). MAUI (<c>FontAutoScalingEnabled</c>) and WinUI 3
/// (<c>IsTextScaleFactorEnabled</c>) multiply <c>FontSize</c> themselves by default: leave the scale of the context at 1 there.
/// </remarks>
public static class TextScale
{
    /// <summary>Font scale of the context; 1 when it is zero, negative or not a number.</summary>
    public static float Of(IAppDimensContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var scale = context.Configuration.FontScale;
        return float.IsFinite(scale) && scale > 0f ? scale : 1f;
    }
}
