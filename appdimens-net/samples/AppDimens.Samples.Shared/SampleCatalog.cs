using System.Runtime.CompilerServices;
using AppDimens.Net;
using AppDimens.Net.Code.Fit;
using AppDimens.Net.Code.Fluid;
using AppDimens.Net.Code.Percent;
using AppDimens.Net.Code.Power;
using AppDimens.Net.Code.Resize;
using AppDimens.Net.Code.Scaled;
using AppDimens.Net.Code.Units;
using AppDimens.Net.Common;
using AppDimens.Net.Core;
using AppDimens.Net.Custom;
using static AppDimens.Samples.SampleCustom;

namespace AppDimens.Samples;

/// <summary>One line of the catalog: the C# as written, and its value for a screen.</summary>
public sealed record SampleRow(string Code, string Unit, SampleText Note, Func<IAppDimensContext, float> Value)
{
    public string Format(IAppDimensContext context) => $"{Value(context):0.##} {Unit}";
}

/// <param name="Source">Code or JSON to show under the title, when the rows are not enough.</param>
public sealed record SampleSection(SampleText Title, SampleText Text, IReadOnlyList<SampleRow> Rows, string? Source = null);

/// <summary>
/// Everything the library does, as data. The text of each row is taken by the compiler from the code that calculates it,
/// so what the app shows is always what it runs.
/// </summary>
/// <remarks>
/// The rows pass the context (<c>c</c>) so that they can be calculated for any screen. In an app the context of the window
/// is the default: write <c>16.Sdp()</c>.
/// </remarks>
public static class SampleCatalog
{
    public static readonly IReadOnlyList<SampleSection> Sections =
    [
        new(("Strategies", "Estratégias"),
            ("The same 16 in every strategy.", "O mesmo 16 em cada estratégia."),
            [.. SampleStrategies.All.Select(s => new SampleRow(
                s.Name == "Custom" ? "16.Cdp(Brand, c)" : $"16.{s.ShortName}(c)", "dp",
                ($"{s.Name}: {s.When.En}", $"{s.Name}: {s.When.Pt}"), c => s.Dp(16, c)))]),

        new(("Axes and variants", "Eixos e variantes"),
            ("Which side of the screen the value follows. The same names exist in every strategy.",
             "Qual lado da tela o valor acompanha. Os mesmos nomes existem em todas as estratégias."),
            [
                Dp(c => 16.Sdp(c), ("smallest side", "menor lado")),
                Dp(c => 16.Hdp(c), ("height", "altura")),
                Dp(c => 16.Wdp(c), ("width", "largura")),
                Dp(c => 16.Sdpa(c), ("a: corrects long or square screens", "a: corrige telas compridas ou quadradas")),
                Dp(c => 16.Sdpi(c), ("i: does not scale in split screen", "i: não escala em tela dividida")),
                Dp(c => 16.Sdpia(c), ("i and a together", "i e a juntos")),
                Dp(c => 10.5.Sdp(c), ("decimal design value", "valor decimal do design")),
                Px(c => 16.SdpPx(c), ("in pixels", "em pixels")),
            ]),

        new(("Orientation", "Orientação"),
            ("Turn the screen, or make the window wider than tall, and see which side each name follows.",
             "Vire a tela, ou deixe a janela mais larga que alta, e veja qual lado cada nome acompanha."),
            [
                Dp(c => 16.SdpPh(c), ("height in portrait, smallest side in landscape", "altura em retrato, menor lado em paisagem")),
                Dp(c => 16.SdpLw(c), ("width in landscape, smallest side in portrait", "largura em paisagem, menor lado em retrato")),
                Dp(c => 16.HdpLw(c), ("always the long side of a phone", "sempre o lado comprido do celular")),
                Dp(c => 16.WdpLh(c), ("always the short side of a phone", "sempre o lado curto do celular")),
                Dp(c => 16.PWHdpLw(c), ("the long side, with Power", "o lado comprido, com Power")),
                Dp(c => 16.SdpRotate(c, 28), ("28 instead of 16 in landscape", "28 no lugar de 16 em paisagem")),
            ]),

        new(("Conditions", "Condições"),
            ("Another design value for some screens.", "Outro valor de design para algumas telas."),
            [
                Dp(c => 16.SdpMode(c, 40, UiModeType.Television), ("40 on TV", "40 na TV")),
                Dp(c => 16.SdpQualifier(c, DpQualifier.SmallWidth, 600, 24), ("24 from 600 dp", "24 a partir de 600 dp")),
                Dp(c => 16.ScaledDp()
                        .Screen(UiModeType.Television, 40)
                        .Screen(DpQualifier.SmallWidth, 600, 24)
                        .Screen(Orientation.Landscape, 20)
                        .Resolve(c), ("several rules: the most specific wins", "várias regras: vence a mais específica")),
                Px(c => 16.FitScaledDp()
                        .Screen(DpQualifier.SmallWidth, 600, 24)
                        .Ftsdp(c), ("the builder of Fit answers in pixels", "o builder do Fit responde em pixels")),
            ]),

        new(("Text and font scale", "Texto e escala de fonte"),
            ("Sp names grow with the text size the user chose; Em names do not. Move the font scale.",
             "Os nomes Sp crescem com o tamanho de letra que a pessoa escolheu; os Em, não. Mova a escala de fonte."),
            [
                Sp(c => 14.Ssp(c), ("text", "texto")),
                Sp(c => 14.Hsp(c), ("text by height", "texto pela altura")),
                Sp(c => 14.FSsp(c), ("text with Fluid", "texto com Fluid")),
                Sp(c => 14.Sem(c), ("ignores the font scale", "ignora a escala de fonte")),
                Px(c => 14.SspPx(c), ("text in pixels", "texto em pixels")),
            ]),

        new(("Custom, in code", "Custom, em código"),
            ("Write the rule once and use it everywhere.", "Escreva a regra uma vez e use em todo lugar."),
            [
                Dp(c => 16.Cdp(Product, c), ("factor", "fator")),
                Dp(c => 16.Cdp(Hud, c), ("formula", "fórmula")),
                Dp(c => 16.Cdp(Reading, c), ("curve, limits and rules", "curva, limites e regras")),
                Dp(c => 16.Cdp("base * pow(sw / 360, 0.8)", c), ("formula as text", "fórmula em texto")),
                Px(c => 16.CdpPx(Product, c), ("in pixels", "em pixels")),
            ],
            CodeSource),

        new(("Custom, from JSON", "Custom, por JSON"),
            ("The same file gives the same numbers on every AppDimens platform. Load it with ScalingStrategies.LoadJson(json).",
             "O mesmo arquivo dá os mesmos números em todas as plataformas AppDimens. Carregue com ScalingStrategies.LoadJson(json)."),
            [
                Dp(c => 16.Cdp(Brand, c), ("sample-brand", "sample-brand")),
                Dp(c => 16.Cdp(BrandText, c), ("sample-brand-text: 12 to 32", "sample-brand-text: de 12 a 32")),
                Dp(c => 16.Cdp(JsonHud, c), ("sample-hud: formula", "sample-hud: fórmula")),
                Sp(c => 14.CspDp(BrandText, c),
                    ("text: the file limits the font scale to 1.3", "texto: o arquivo limita a escala de fonte a 1,3")),
            ],
            JsonSource),

        new(("Auto-resize", "Auto-resize"),
            ("The largest size that fits a box, between a minimum and a maximum.",
             "O maior tamanho que cabe em uma caixa, entre um mínimo e um máximo."),
            [
                Sp(c => DimenResize.AutoResizeTextPx("This sentence always fits", 200 * c.Density, 6, 40, 0.5f, 1, c),
                    ("text in one line of 200 dp", "texto em uma linha de 200 dp")),
                Sp(c => DimenResize.AutoResizeTextPx("This sentence always fits", 200 * c.Density, 6, 40, 0.5f, 2, c),
                    ("text in two lines", "texto em duas linhas")),
                Dp(c => DimenResize.AutoResizeSquarePx(200 * c.Density, 90 * c.Density, 24, 128, 4, c),
                    ("square in a box of 200 × 90 dp", "quadrado em uma caixa de 200 × 90 dp")),
                Unit("dp", c => new ResizeRangePx(10, 50, 4).ResolveFitting(side => side <= 33),
                    ("your own rule: steps of 4, at most 33", "a sua regra: passos de 4, no máximo 33")),
            ]),

        new(("Physical units", "Unidades físicas"),
            ("Real millimetres, centimetres and inches, at the nominal density of the screen.",
             "Milímetros, centímetros e polegadas reais, na densidade nominal da tela."),
            [
                Dp(c => DimenPhysicalUnits.ToDpFromMm(10, c), ("10 mm", "10 mm")),
                Dp(c => DimenPhysicalUnits.ToDpFromCm(1, c), ("1 cm", "1 cm")),
                Dp(c => DimenPhysicalUnits.ToDpFromInch(1, c), ("1 inch", "1 polegada")),
                Px(c => DimenPhysicalUnits.ToPxFromInch(0.5f, c), ("half an inch in pixels", "meia polegada em pixels")),
                Dp(c => DimenPhysicalUnits.RadiusFromDiameter(5, UnitType.Mm, c), ("radius of a 5 mm circle", "raio de um círculo de 5 mm")),
            ]),

        new(("Percent of the window", "Porcentagem da janela"),
            ("A literal share of the window, without a design value.", "Uma fração literal da janela, sem valor de design."),
            [
                Dp(c => 50.SpaceWDp(c), ("half the width", "metade da largura")),
                Dp(c => 25.SpaceHDp(c), ("a quarter of the height", "um quarto da altura")),
                Dp(c => 10.SpaceSwDp(c), ("10% of the smallest side", "10% do menor lado")),
            ]),
    ];

    /// <summary>One line about the screen: size, orientation, density, font scale.</summary>
    public static string Describe(IAppDimensContext context, bool portuguese)
    {
        var c = context.Configuration;
        var orientation = (c.IsLandscape ? SampleLabels.Landscape : SampleLabels.Portrait).Get(portuguese);
        return $"{c.ScreenWidthDp} × {c.ScreenHeightDp} dp · sw {c.SmallestScreenWidthDp} · {orientation} · " +
               $"{context.Density:0.##} px/dp · {SampleLabels.FontScale.Get(portuguese)} {TextScale.Of(context):0.0#}";
    }

    private static SampleRow Dp(Func<IAppDimensContext, float> value, SampleText note,
        [CallerArgumentExpression(nameof(value))] string code = "") => Unit("dp", value, note, code);

    private static SampleRow Sp(Func<IAppDimensContext, float> value, SampleText note,
        [CallerArgumentExpression(nameof(value))] string code = "") => Unit("sp", value, note, code);

    private static SampleRow Px(Func<IAppDimensContext, float> value, SampleText note,
        [CallerArgumentExpression(nameof(value))] string code = "") => Unit("px", value, note, code);

    private static SampleRow Unit(string unit, Func<IAppDimensContext, float> value, SampleText note,
        [CallerArgumentExpression(nameof(value))] string code = "")
    {
        // "c => 16.Sdp(c)" → "16.Sdp(c)", with the lines of a builder chain indented by two spaces.
        var lines = code[(code.IndexOf("=>", StringComparison.Ordinal) + 2)..].Split('\n');
        return new SampleRow(string.Join('\n', lines.Select((l, i) => i == 0 ? l.Trim() : "  " + l.Trim())), unit, note, value);
    }
}
