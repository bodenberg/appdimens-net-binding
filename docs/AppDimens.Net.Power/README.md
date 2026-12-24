# AppDimens.Net.Power

**Power-law scaling — tunable growth with a sensitivity exponent `k`.**

Part of **AppDimens for .NET** — a bit-for-bit C# port of [appdimens-kmp](https://github.com/bodenberg/appdimens-kmp).
Requires the core package [`AppDimens.Net`](../AppDimens.Net/README.md) (installed automatically).

| | |
|---|---|
| **NuGet** | [`AppDimens.Net.Power`](https://www.nuget.org/packages/AppDimens.Net.Power) |
| **Namespace** | `AppDimens.Net.Code.Power` |
| **Method prefix** | `PW` → `PWSdp`, `PWHdp`, `PWWdp` |
| **Frameworks** | `net8.0`, `net9.0`, `net10.0` (+ `net11.0` with SDK 11) — MAUI, WPF, Windows Forms, WinUI 3, console, tests |
| **API reference** | [API.md](API.md) (every public type and member) |

---

## Table of contents

1. [What it does](#what-it-does)
2. [What values to expect](#what-values-to-expect)
3. [Install](#install)
4. [Setup (once per app)](#setup-once-per-app)
5. [Everyday usage](#everyday-usage)
6. [All variants: `a`, `i`, `ia`, `Px`](#all-variants-a-i-ia-px)
7. [Explicit context (no ambient window)](#explicit-context-no-ambient-window)
8. [Full control: `PWSdpCustom`](#full-control-pwsdpcustom)
9. [Different value in landscape: `RotateRaw`](#different-value-in-landscape-rotateraw)
10. [Generic kernel: `ToPowerDp` / `ToPowerPx`](#generic-kernel-topowerdp--topowerpx)
11. [Using it in each UI framework](#using-it-in-each-ui-framework)
13. [Testing](#testing)
14. [Performance](#performance)
15. [Português (resumo)](#português-resumo)

---

## What it does

The **Power** strategy applies a power-law curve to the screen-relative scale. With the default sensitivity it grows a little slower than Scaled; pass a custom `k` (`PWSdpCustom(..., k: 1.4f)`) to make big screens grow faster or `k < 1` to flatten the curve — dashboards, media grids and map canvases.

| Scenario | Recommendation |
|----------|----------------|
| Tunable large-screen emphasis (media, dashboards) | ✅ Power |
| Strict proportions | Scaled (core) / Percent |
| Conservative growth | Logarithmic / Fluid |

## What values to expect

`16` scaled with this strategy (density 1.0, default font scale), compared with the core **Scaled** strategy:

| Call | Phone 360×800 | Tablet 800×1280 | Desktop 1280×800 |
|------|--------------:|----------------:|-----------------:|
| `16.PWSdp()` | 18.3 | 33.4 | 33.4 |
| `16.PWHdp()` | 33.4 | 47.5 | 33.4 |
| `16.PWWdp()` | 18.3 | 33.4 | 47.5 |
| `16.Sdp()` (Scaled, for comparison) | 19.2 | 42.7 | 42.7 |

## Install

```bash
dotnet add package AppDimens.Net.Power
```

or install everything at once with [`AppDimens.Net.Sdk`](../AppDimens.Net.Sdk/README.md).

## Setup (once per app)

Parameterless calls such as `16.PWSdp()` use the **ambient window context**. Create it once, before building UI:

| Framework | Package | Call |
|-----------|---------|------|
| .NET MAUI | `AppDimens.Net.Maui` | `AppDimensMaui.AttachWindow(window)` in `CreateWindow` |
| WPF | `AppDimens.Net.Wpf` | `AppDimensWpf.Initialize(this)` before `InitializeComponent()` |
| Windows Forms | `AppDimens.Net.WinForms` | `AppDimensWinForms.Initialize(this)` |
| WinUI 3 | `AppDimens.Net.WinUI` | `AppDimensWinUI.Initialize(window)` in `OnLaunched` |
| Anything else | `AppDimens.Net` | `AppDimensHost.Activate(new HostDimensScope())` + `scope.Update(w, h, density)` |

See the [beginner's guide](https://github.com/bodenberg/appdimens-net-binding/blob/main/appdimens-net/DOCUMENTATION/GUIDE-FOR-BEGINNERS.md) for complete per-framework examples.

## Everyday usage

```csharp
using AppDimens.Net.Code.Power;

float padding = 16.PWSdp();    // follows the smaller side of the window (default choice)
float header  = 56.PWHdp();    // follows the window height
float sidebar = 200.PWWdp();   // follows the window width
```

All calls return `float` **dp** (device-independent units): use them directly for MAUI `WidthRequest`, WPF/WinUI
`Width`, `Margin`, `FontSize`…

## All variants: `a`, `i`, `ia`, `Px`

| Suffix | Meaning | Example |
|--------|---------|---------|
| *(none)* | default curve | `16.PWSdp()` |
| `a` | adds the **aspect-ratio** correction (very tall/wide screens) | `16.PWSdpa()` |
| `i` | **ignores multi-window / split-screen** shrinking | `16.PWSdpi()` |
| `ia` | both | `16.PWSdpia()` |
| `Px` | same value in **physical pixels** | `16.PWSdpPx(ctx)` |

Every axis has every suffix: `PWSdp`, `PWSdpa`, `PWSdpi`, `PWSdpia`, `PWHdp`, `PWHdpa`, `PWHdpi`, `PWHdpia`,
`PWWdp`, `PWWdpa`, `PWWdpi`, `PWWdpia`, and the `Px` forms `PWSdpPx`, `PWSdpaPx`, `PWSdpiPx`, `PWSdpiaPx` (same for `H`/`W`).

Text: `PWSsp`, `PWHsp`, `PWWsp` multiply by the font scale of the context, `PWSem`, `PWHem`, `PWWem` do not. Another axis in
one orientation: `PWSdpPh`, `PWSdpLh`, `PWSdpPw`, `PWSdpLw`, `PWHdpLw`, `PWHdpPw`, `PWWdpLh`, `PWWdpPh`
([how to read them](../AppDimens.Net/README.md#orientation-inverters)). They take the same suffixes, whole or decimal values,
and an optional context.

```csharp
using AppDimens.Net;
using AppDimens.Net.Code.Power;

var ctx = AppDimensAmbient.Require();

float tall       = 16.PWSdpa();
float splitSafe  = 16.PWSdpi();
float both       = 16.PWSdpia();
float pixels     = 16.PWSdpPx(ctx);       // e.g. for SkiaSharp / Android canvas / WinForms
float heightPx   = 48.PWHdpaPx(ctx);
```

## Explicit context (no ambient window)

Every lane accepts an `IAppDimensContext`, and the static class `DimenPower` offers the same lanes:

```csharp
using AppDimens.Net.Core;
using AppDimens.Net.Testing;
using AppDimens.Net.Code.Power;

IAppDimensContext ctx = new FakeAppDimensContext();   // or your window scope

float a = 16.PWSdp(ctx);
float b = DimenPower.PWSdp(ctx, 16);       // static form
float c = DimenPower.PWWdpia(ctx, 120);

DimenPower.WarmupCache(ctx);               // optional: pre-computes the factors for this window
```

## Full control: `PWSdpCustom`

```csharp
using AppDimens.Net.Common;
using AppDimens.Net.Code.Power;

float custom = 16.PWSdpCustom(
    qualifier: DpQualifier.SmallWidth,  // axis: SmallWidth, Height or Width
    inverter: Inverter.SwToLh,          // swap axis by orientation (see core docs)
    imw: false,                         // ignore multi-window
    ar: true,                           // aspect-ratio correction
    k: 0.8f);                           // custom sensitivity (null = library default)

float customH = 48.PWHdpCustom(DpQualifier.Height, Inverter.Default, imw: false, ar: false);
float customW = 120.PWWdpCustom(DpQualifier.Width, Inverter.Default, imw: true, ar: false);
```

## Different value in landscape: `RotateRaw`

Returns the scaled base value, or the **raw** alternate value when the screen is in the given orientation:

```csharp
using AppDimens.Net;
using AppDimens.Net.Common;
using AppDimens.Net.Code.Power;

var ctx = AppDimensAmbient.Require();

float columnWidth = 120.PWSdpRotateRaw(ctx, rawAlternate: 180f);                     // landscape → 180
float barHeight   = 56.PWHdpRotateRaw(ctx, rawAlternate: 48f, Orientation.Portrait);  // portrait  → 48
```

## Generic kernel: `ToPowerDp` / `ToPowerPx`

One method with named options — useful when the axis or flags come from data:

```csharp
using AppDimens.Net;
using AppDimens.Net.Common;
using AppDimens.Net.Code.Power;

var ctx = AppDimensAmbient.Require();

float dp = 24.ToPowerDp(ctx, qualifier: DpQualifier.Width, ignoreMultiWindows: true);
float px = 24.ToPowerPx(ctx, qualifier: DpQualifier.Height, applyAspectRatio: true);
float fromFloat = 12.5f.ToPowerDp(ctx);
```

## Using it in each UI framework

### .NET MAUI

```csharp
using AppDimens.Net.Code.Power;

card.Padding         = new Thickness(16.PWSdp());
titleLabel.FontSize  = 20.PWSdp();
banner.HeightRequest = 120.PWHdp();
```

### WPF / WinUI 3

```csharp
using AppDimens.Net.Code.Power;

card.Padding  = new Thickness(16.PWSdp());
banner.Height = 120.PWHdp();
// re-apply after resizes:  AppDimensWpf.Changed += (_, _) => banner.Height = 120.PWHdp();
```

### Windows Forms

```csharp
using AppDimens.Net.WinForms;
using AppDimens.Net.Code.Power;

AppDimensWinForms.Apply(this, () =>
{
    panel1.Padding = DimenPx.Padding(16.PWSdp());
    banner.Height  = DimenPx.ToPx(120.PWHdp());
});
```

### XAML

There is no dedicated markup extension for this strategy: set the values from C# (as above) and re-apply
them in the framework's change event (`AppDimensWpf.Changed`, `AppDimensWinUI.Changed`,
`AppDimensWinForms.Apply`, or MAUI `SizeChanged`).

## Testing

```csharp
using AppDimens.Net.Testing;
using AppDimens.Net.Code.Power;

var ctx = new FakeAppDimensContext();
ctx.SetConfig(360, 800);                // phone
float phone = 16.PWSdp(ctx);
ctx.SetConfig(800, 1280);               // tablet
ctx.NotifyChange();                     // fire watchers like a real resize
float tablet = 16.PWSdp(ctx);
```

## Performance

Same engine as the core: snapshot-partitioned cache, allocation-free fast lanes for the parameterless calls, and
automatic invalidation when the window changes. Custom sensitivity (`k`) values bypass the cache by design.

---

## Português (resumo)

* **O que é:** Power-law scaling — tunable growth with a sensitivity exponent `k`.
* **Instalar:** `dotnet add package AppDimens.Net.Power` (ou `AppDimens.Net.Sdk` com todas as estratégias).
* **Inicializar uma vez** (MAUI `AppDimensMaui.AttachWindow`, WPF `AppDimensWpf.Initialize`, WinForms
  `AppDimensWinForms.Initialize`, WinUI `AppDimensWinUI.Initialize`).
* **Usar:** `using AppDimens.Net.Code.Power;` → `16.PWSdp()` (tamanhos), `56.PWHdp()` (altura), `200.PWWdp()` (largura);
  sufixos `a` (proporção da tela), `i` (ignora multi-janela) e `Px` (pixels).
* **Referência completa:** [API.md](API.md).
