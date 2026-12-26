using AppDimens.Net;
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
using AppDimens.Net.Custom;

namespace AppDimens.Samples;

/// <summary>One way of calculating sizes: its name, when to use it and its short name in C#.</summary>
/// <param name="Text">Text size, for a strategy with its own rule for the font scale.</param>
public sealed record SampleStrategy(string Name, string ShortName, SampleText When, Func<int, IAppDimensContext, float> Dp,
    Func<int, IAppDimensContext, float>? Text = null)
{
    /// <summary>Text size: by default, the scaled value times the font scale of the context.</summary>
    public float Sp(int value, IAppDimensContext context) =>
        Text?.Invoke(value, context) ?? Dp(value, context) * TextScale.Of(context);
}

/// <summary>Every strategy of the library, custom included.</summary>
public static class SampleStrategies
{
    public static readonly IReadOnlyList<SampleStrategy> All =
    [
        new("Scaled", "Sdp", ("the default: grows with the smallest width", "o padrão: cresce com a menor largura"),
            (v, c) => v.Sdp(c)),
        new("Percent", "PSdp", ("the same share of the screen everywhere", "a mesma fração da tela em todo lugar"),
            (v, c) => v.PSdp(c)),
        new("Power", "PWSdp", ("grows less on large screens", "cresce menos em telas grandes"),
            (v, c) => v.PWSdp(c)),
        new("Fluid", "FSdp", ("between a minimum and a maximum; good for windows", "entre um mínimo e um máximo; bom para janelas"),
            (v, c) => v.FSdp(c)),
        new("Auto", "ASdp", ("linear on phones, slower above", "linear em celulares, mais lento acima"),
            (v, c) => v.ASdp(c)),
        new("Logarithmic", "LOGSdp", ("fast at first, then almost still", "rápido no começo, depois quase parado"),
            (v, c) => v.LOGSdp(c)),
        new("Interpolated", "ISdp", ("half way between fixed and scaled", "meio caminho entre fixo e escalado"),
            (v, c) => v.ISdp(c)),
        new("Diagonal", "DGSdp", ("follows the diagonal", "acompanha a diagonal"),
            (v, c) => v.DGSdp(c)),
        new("Perimeter", "PRSdp", ("follows width plus height", "acompanha largura mais altura"),
            (v, c) => v.PRSdp(c)),
        new("Fit", "FTSdp", ("a design that must fit whole (games)", "um desenho que precisa caber inteiro (jogos)"),
            (v, c) => v.FTSdp(c)),
        new("Fill", "FLSdp", ("a design that must cover the screen", "um desenho que precisa cobrir a tela"),
            (v, c) => v.FLSdp(c)),
        new("Density", "DSdp", ("follows the pixel density", "acompanha a densidade de pixels"),
            (v, c) => v.DSdp(c)),
        new("Custom", "Cdp", ("your own rule, here the one of the JSON file", "a sua regra, aqui a do arquivo JSON"),
            (v, c) => v.Cdp(SampleCustom.Brand, c), (v, c) => v.CspDp(SampleCustom.Brand, c)),
    ];

    /// <summary>Strategy the apps start with: windows change size a lot, and Fluid never gets out of hand.</summary>
    public static int DefaultIndex { get; } = All.TakeWhile(s => s.Name != "Fluid").Count();
}
