# Changelog — AppDimens.Net

All `AppDimens.Net.*` packages share one version. [Português abaixo.](#português)

## 3.7.0 — not published yet

AppDimens.Net now gives the same results as the other AppDimens libraries: all 15,976 cases of the
[shared conformance kit](https://github.com/bodenberg/appdimens/tree/main/conformance) pass, and CI runs them on every
change (`scripts/conformance.sh`).

### Changes you may see in your app

| Code | Before | Now |
|---|---|---|
| `Ssp`, `Sspa`, `Sspi`, `Sspia`, `Hsp`, `Hspa`, `Wsp`, `Wspa`, `DimenSsp.Ssp`, `SpaceWSp` when the font scale of the context is not 1 | divided by the font scale: text **shrank** when the user asked for larger text | multiplied by it: text grows |
| `SdpPh` in portrait | smallest width | height |
| `SdpLh` in landscape | smallest width | height |
| `SdpPw` in portrait | smallest width (same number unless the window is smaller than the device, as in split screen) | width |
| `HdpLw`, `HdpLwa/i/ia` in landscape | height | width |
| `WdpLh`, `WdpLha/i/ia` in landscape | width | height |
| `ToDpFromInch`, `ToPxFromInch`, `ToSpFromInch`, `RadiusFromDiameter(…, UnitType.Inch)` | 25.4 times too small | 1 inch = 160 dp at the nominal density |
| `DimenPhysicalUnits.ToPxFrom*`, `ToSpFrom*` without a context | density and font scale 1 | those of the ambient window, as documented |
| `AutoResizeTextPx` | ignored the font scale; returned pixels for an empty text | result includes the font scale and still fits the box; always sp |
| `AutoResize*`, `ResizeRangePx` with a fractional step | the step was added again and again, so long ranges drifted (up to 0.1 dp measured) | each candidate is `min + i × step` |
| `ResolveFixed(…, asSp: true)` | divided by the font scale | multiplied by it |
| `ToFitDp`, `FitScaledDp` | same factor as `Sdp` | `min(shorter / 300, longer / 533)` |
| `Interpolated`, `Logarithmic`, `Power` on the height and width axes (`IHdp`, `LOGWdp`, `PWHdp`…) | smallest width | the axis in the name |
| Any size, in a window with a fraction (411.43 DIPs) | the window was rounded to 411 | the fraction is used, as in the other libraries: sizes move by up to 1/600 of the value (0.03 in `16.Sdp()`) |

The font scale of the context is **1 by default in every adapter**, so text only changes in apps that set
`HostDimensScope.FontScale` or `WindowDimensScope.FontScaleOverride`, or that write their own `IAppDimensContext`.
If yours does, check two things:

- Remove any correction for the old behaviour, such as `14.Ssp() * scale * scale` or an inverted scale.
- The scale must be applied once. MAUI and WinUI 3 already multiply `FontSize` by the system setting. Keep 1 in the
  context there, or turn the automatic scaling of the control off. WPF and Windows Forms do not multiply it.

### Fixed

- MAUI: a window on a second monitor used the density of the main one. `WindowDimensScope` now takes the density of the monitor
  that shows the window and follows it when the window moves.
- Custom strategies: formulas and JSON documents nested without end are refused with the normal error (more than 64 levels, or 300 operators in a formula). They ended
  the process with a stack overflow, which .NET cannot catch, so a bad remote configuration could close the app.

### Added

- `WidthDp`, `HeightDp` and `SmallestWidthDp` (`float`) in `ScreenConfiguration`, `WidthDp` and `HeightDp` in `DimenMetrics`, and
  `ScreenConfiguration.OfWindow(…)` for your own host. `ScreenWidthDp`, `ScreenHeightDp` and `SmallestScreenWidthDp` are still `int`.
- Every short name for every strategy: `dp`, `sp` and `em`, on the three axes, with the orientation tokens
  (`Ph`, `Lh`, `Pw`, `Lw`), the flags `a`, `i`, `ia` and `Px`, for `int` and `double`, with or without a context.
  Examples: `16.PWHdpLw()`, `14.FSsp()`, `12.5.SdpPhaPx(ctx)`. Fit has short names for the first time (`FTSdp`).
- `DimenPhysicalUnits.RadiusFromCircumference`, `SpaceSwDp(double)`, `TextScale.Of(ctx)`, and `Ssp()`, `Hsp()`, `Wsp()` at
  the end of the `ScaledDp()` / `ScaledSp()` builder.
- Decimal design values in XAML and in `DimenFunction` (`{ad:Sdp 10.5}`).
- Sample apps for WPF, Windows Forms and WinUI 3, and a full catalog page in the MAUI one (`samples/`).

### Compatibility

- No function was removed or renamed, and existing calls compile as before.
- The constructors of the WPF markup extensions take `double` instead of `int`, and `Value` of the WPF and WinUI
  extensions is `double`. XAML needs no change; C# that reads `Value` as `int` needs a cast, and a library compiled against an
  older version that creates these extensions must be recompiled.

## Português

### O que pode mudar no seu app

- **Texto**: `Ssp`, `Hsp`, `Wsp` (e variantes) eram divididos pela escala de fonte, então o texto diminuía quando a pessoa
  pedia letra maior. Agora são multiplicados. A escala do contexto é 1 por padrão em todos os adaptadores: só muda para quem
  define `HostDimensScope.FontScale`, `WindowDimensScope.FontScaleOverride` ou um contexto próprio. Remova correções feitas
  para o comportamento antigo. MAUI e WinUI 3 já aplicam a escala do sistema no `FontSize`: deixe 1 no contexto.
- **Orientação**: `SdpPh`, `SdpLh`, `SdpPw`, `HdpLw` e `WdpLh` passam a ler o eixo que o nome diz. Antes não tinham efeito.
- **Polegadas**: as conversões saíam 25,4 vezes menores; agora 1 polegada = 160 dp na densidade nominal.
- **Unidades físicas sem contexto**: px e sp usam a janela atual, como a documentação dizia.
- **`AutoResizeTextPx`**: o resultado inclui a escala de fonte e continua cabendo na caixa.
- **Fit, Interpolated, Logarithmic e Power**: Fit deixa de ser igual a `Sdp`; os nomes de altura e largura seguem o eixo.
- **Janela com fração** (411,43 DIPs): a janela era arredondada para 411; agora a fração é usada, como nas outras bibliotecas. Os
  tamanhos mudam em até 1/600 do valor (0,03 em `16.Sdp()`). `ScreenConfiguration` ganhou `WidthDp`, `HeightDp`, `SmallestWidthDp` e `OfWindow(…)`.

### Corrigido

- MAUI: uma janela em um segundo monitor usava a densidade do principal. `WindowDimensScope` agora usa a do monitor onde a
  janela está e acompanha quando ela muda de monitor.
- Estratégias custom: fórmulas e documentos JSON aninhados sem fim são recusados com o erro normal (mais de 64 níveis, ou 300 operadores
  numa fórmula). Antes encerravam o aplicativo por estouro de pilha.

### Novidades

- Todos os nomes curtos em todas as estratégias (`16.PWHdpLw()`, `14.FSsp()`, `12.5.SdpPhaPx(ctx)`), com ou sem contexto.
- `RadiusFromCircumference`, `SpaceSwDp(double)`, `TextScale.Of(ctx)`, `Ssp()`/`Hsp()`/`Wsp()` no builder e valores decimais no XAML.
- Aplicativos de exemplo para WPF, Windows Forms e WinUI 3, e uma página com o catálogo completo no de MAUI (`samples/`).
- Passos fracionários do auto-resize não acumulam mais erro: cada candidato é `mínimo + i × passo`.
- Nenhuma função foi removida ou renomeada. Os construtores das extensões XAML do WPF recebem `double` no lugar de `int`:
  o XAML não muda, mas C# que lê `Value` como `int` precisa de conversão.
