# Bodenberg.AppDimens.Ssps

📖 **Documentation:** [Bodenberg.AppDimens.Ssps guide](https://github.com/bodenberg/appdimens-net-binding/blob/main/docs/Bodenberg.AppDimens.Ssps/README.md) · [complete API reference](https://github.com/bodenberg/appdimens-net-binding/blob/main/docs/Bodenberg.AppDimens.Ssps/API.md) · [all AppDimens .NET packages](https://github.com/bodenberg/appdimens-net-binding/blob/main/docs/README.md)

**.NET 10 binding for Android** (`net10.0-android`) that wraps **[AppDimens SSPS](https://github.com/bodenberg/appdimens-ssps)** — responsive **typography and `sp`** scaling via thousands of pre-generated **`@dimen`** resources (**SSP / HSP / WSP**), plus imperative APIs, **conditional facilitators**, **aspect-ratio** variants, **accessibility** modes, and **foldable-aware** overloads.

Kotlin/Java sources, XML resource naming, and Android-focused docs live upstream:

**→ [bodenberg/appdimens-ssps](https://github.com/bodenberg/appdimens-ssps)**

Maven artifact embedded in this package: **`io.github.bodenberg:appdimens-ssps`** [`3.2.0`](https://repo1.maven.org/maven2/io/github/bodenberg/appdimens-ssps/3.2.0/).

---

## Install

```bash
dotnet add package Bodenberg.AppDimens.Ssps --version 3.6.1
```

---

## Getting started (step by step)

New to AppDimens? Follow these steps in order — each one is copy-and-paste.

### Step 1 — Is this the right package?

| Your app | Use |
|----------|-----|
| .NET for Android (`net10.0-android`) or **.NET MAUI targeting Android** | ✅ **Bodenberg.AppDimens.Ssps** (this package) |
| .NET MAUI on **iOS / Windows / macOS** too | [`Bodenberg.AppDimens.Maui.Sdps`](https://www.nuget.org/packages/Bodenberg.AppDimens.Maui.Sdps) or [`AppDimens.Net.Sdk`](https://www.nuget.org/packages/AppDimens.Net.Sdk) (pure C#, all platforms) |
| **WPF**, **Windows Forms** or **WinUI 3** | [`Bodenberg.AppDimens.Sdps.Wpf`](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.Wpf) / [`.WinForms`](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.WinForms) / [`.WinUI`](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.WinUI), or [`AppDimens.Net.Wpf`](https://www.nuget.org/packages/AppDimens.Net.Wpf) / [`.WinForms`](https://www.nuget.org/packages/AppDimens.Net.WinForms) / [`.WinUI`](https://www.nuget.org/packages/AppDimens.Net.WinUI) |

This package wraps a native **Android** library, so it only runs on Android.

### Step 2 — Install

**Visual Studio:** right-click the project → *Manage NuGet Packages…* → search **Bodenberg.AppDimens.Ssps** → *Install*.

**Command line:**

```bash
dotnet add package Bodenberg.AppDimens.Ssps --version 3.6.1
```

In a MAUI app the package only affects the Android target — wrap Android-only code in `#if ANDROID`.

### Step 3 — Use it in Android XML layouts (easiest)

The package ships ready-made `@dimen` resources. Just replace fixed `dp` / `sp` values:

```xml
<!-- BEFORE: fixed sizes, too small on tablets, too big on small phones -->
<TextView android:textSize="14sp" />

<!-- AFTER: sizes scale with the screen -->
<TextView
    android:textSize="@dimen/_14ssp" />
```

Name pattern: `@dimen/_<number><unit>` — e.g. `_14ssp` (smallest width), `_32hsp` (height), `_24wsp` (width). Numbers go from **1 to 600**.

### Step 4 — Use it from C#

All `DimenSsp` methods return **pixels** (`float`). Android views expect pixels, so you can apply them directly:

```csharp
using Android.Util;          // ComplexUnitType
using Com.Appdimens.Ssps.Code;

// In an Activity (this = Context)
SspsConfig.Warmup(this);   // optional, makes the first calls faster

// Text: tell Android the value is already in pixels
myTitle.SetTextSize(ComplexUnitType.Px, DimenSsp.Ssp(this, 18));
myBody.SetTextSize(ComplexUnitType.Px, DimenSsp.Ssp(this, 14));
```

> Need margins/padding too? Use [`Bodenberg.AppDimens.Sdps`](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps) (layout + text).

> ⚠️ **Common mistake:** `myTitle.TextSize = value;` interprets the number as **sp** and scales it a second time. Always use `SetTextSize(ComplexUnitType.Px, value)` with AppDimens values.

### Step 5 — Use it in a .NET MAUI app (Android)

MAUI sizes are device-independent units, so divide the pixel value by the screen density:

```csharp
#if ANDROID
using Com.Appdimens.Ssps.Code;
using Microsoft.Maui.Devices;

var context = Platform.CurrentActivity ?? Android.App.Application.Context;
var density = DeviceDisplay.MainDisplayInfo.Density;

titleLabel.FontSize = DimenSsp.Ssp(context, 18) / density;
bodyLabel.FontSize = DimenSsp.Ssp(context, 14) / density;
#endif
```

### Step 6 — Keep sizes right after rotation / fold / resize

```csharp
using Com.Appdimens.Ssps;

public override void OnConfigurationChanged(Android.Content.Res.Configuration newConfig)
{
    base.OnConfigurationChanged(newConfig);
    SspsConfig.OnConfigurationChanged(this, newConfig);   // recalculates factors
}

// Anywhere (e.g. OnCreate): re-apply sizes when they change
SspsConfig.DimensionsShouldRefresh += (_, _) => ApplySizes();
```

### Cheat sheet — which function do I use?

| I want to size… | Use | Example |
|-----------------|-----|---------|
| Normal text (most cases) | **`Ssp`** — follows the *smallest* screen side, respects the user's font-size setting | `DimenSsp.Ssp(this, 14)` |
| Text that should follow the screen **height** (big hero titles) | **`Hsp`** | `DimenSsp.Hsp(this, 32)` |
| Text that should follow the screen **width** (banners) | **`Wsp`** | `DimenSsp.Wsp(this, 24)` |
| Text that must **ignore** the user's font-size setting | **`Sem`** | `DimenSsp.Sem(this, 14)` |
| Same as above but slightly bigger on very wide/tall screens | add **`a`**: `Sspa` | `DimenSsp.Sspa(this, 16)` |

**Rule of thumb:** write the same numbers you would normally use in `dp`/`sp`. AppDimens treats them as sizes on a **300 dp-wide reference phone** and scales them proportionally: `16` becomes ~19 dp on a 360 dp phone and ~32 dp on a 600 dp tablet.

---

## Requirements

| Requirement | Notes |
|-------------|--------|
| **Target framework** | `net10.0-android` (.NET for Android / .NET MAUI Android) |
| **Minimum Android API** | **24** |
| **Workload** | Android or MAUI |
| **JDK** | **17 or 21** on .NET 10 |
| **Android SDK** | Platform **36+** for local binding builds on .NET 10 |

The AAR bundles **`values-sw*`** / **`values-w*`** / **`values-h*`** dimen XML (sizes **1–600**) — usable from Android XML layouts and from code.

---

## What this library provides

| Capability | Summary |
|------------|---------|
| **SSP / HSP / WSP** | Scale **text** by **smallest width**, **height**, or **width** |
| **SEM / HEM / WEM** | Same axes but **ignore system font scale** (accessibility-fixed curves) |
| **XML `@dimen`** | e.g. `@dimen/_16ssp`, `@dimen/_32hsp`, `@dimen/_100wsp` in layouts |
| **Code API** | **`DimenSsp`** static methods → **pixel** values for `TextView`, custom drawing, MAUI labels |
| **Aspect ratio** | **`Sspa`**, **`Hspa`**, **`Wspa`**, **`Sema`**, … — extra geometry multiplier on top of XML bucket |
| **Inverters** | **`SspPh`**, **`SspLw`**, **`HspLw`**, **`WspLh`**, … — orientation-aware axis switch |
| **Facilitators** | **`SspRotate`**, **`SspMode`**, **`SspQualifier`**, **`SspScreen`** (+ **HSP** / **WSP** twins) |
| **`ScaledSp` builder** | Multi-condition chains with **priority-based** rule matching |
| **Prefetch** | **`WarmupSspsFactors`** — optional AR factor warmup |
| **Low-level** | **`GetDimensionInSpPx`**, **`GetResourceId`** — custom qualifier/inverter paths |

SSPS is **typography-focused** (companion to **AppDimens SDPS** for general **dp** layout, and **AppDimens Dynamic** for code-only multi-strategy scaling).

---

## C# namespaces (binding layout)

| Area | Namespace |
|------|-----------|
| **Views / imperative (recommended)** | `Com.Appdimens.Ssps.Code` — `DimenSsp`, `ScaledSp`, `CustomSpEntry` |
| **Shared types** | `Com.Appdimens.Ssps.Common` — `DpQualifier`, `DpQualifierEntry`, `Inverter`, `Orientation`, `UiModeType` |
| **Factors / internals** | `Com.Appdimens.Ssps.Core` — `AppDimensSspsFactors` |
| **Compose (limited)** | `Com.Appdimens.Ssps.Compose` — see **Jetpack Compose** below |

Foldable overloads accept **`AndroidX.Window.Layout.IFoldingFeature`**.

---

## Quick start (Activity / Views)

```csharp
using Android.App;
using Android.OS;
using Com.Appdimens.Ssps.Code;

[Activity(Label = "My App", MainLauncher = true)]
public class MainActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        DimenSsp.WarmupSspsFactors(this);

        float titlePx = DimenSsp.Ssp(this, 18);
        float bodyPx  = DimenSsp.Ssp(this, 14);
        float bannerPx = DimenSsp.Hsp(this, 32);
    }
}
```

Apply **`titlePx`** to `TextView.TextSize` (pixels) or convert as needed for your UI stack.

---

## Core methods (`DimenSsp`)

All return **pixels** (`float`) for a nominal **sp** integer (e.g. `16` → `_16ssp` resource bucket).

### Primary axes

| Method | Scales by |
|--------|-----------|
| **`Ssp` / `Sspa` / `Sspi` / `Sspia`** | Smallest width (+ AR / multi-window variants) |
| **`Hsp` / `Hspa` / …** | Screen height |
| **`Wsp` / `Wspa` / …** | Screen width |

### Font scale in the embedded AAR 3.2.0

When the user asks for larger text, the embedded AAR **3.2.0** applies the font scale **twice** in `Ssp`, `Hsp`, `Wsp` and their
variants, and once in `Sem`, `Hem`, `Wem`, which should ignore it. With the default font scale (1.0) every value is right.
It is fixed in the Android library after 3.2.0 and arrives here with the next AAR. Until then, read the resource directly to
apply it once:

```csharp
float px = Resources!.GetDimension(DimenSsp.GetResourceId(this,
    Com.Appdimens.Ssps.Common.DpQualifier.SmallWidth, 16));
```

Android converts the `sp` resources itself, and since Android 14 it makes large text grow less than small text.
`Bodenberg.AppDimens.Dynamic` and `AppDimens.Net` calculate in code and multiply every size by the font scale, so with a font
scale above 1 their text can differ from this package.

### Accessibility (ignore font scale)

| Method | Behavior |
|--------|----------|
| **`Sem` / `Sema` / …** | Smallest width, **no** user font-scale factor |
| **`Hem` / `Hema` / …** | Height axis, fixed scale |
| **`Wem` / `Wema` / …** | Width axis, fixed scale |

Use when typography must stay on the library curve regardless of system **font scale** settings.

### Inverter shortcuts

Switch which axis drives the value depending on orientation:

| Example | Meaning (simplified) |
|---------|----------------------|
| **`SspPh` / `SspPha`** | SSP by smallest width → **height** in portrait |
| **`SspLw` / `SspLwa`** | SSP → **width** in landscape |
| **`HspLw` / `HspLwa`** | Height-based → **width** in landscape |
| **`WspLh` / `WspLha`** | Width-based → **height** in landscape |

Each has **`a`** / **`i`** / **`ia`** variants matching the base API.

### Resource IDs

```csharp
int resId = DimenSsp.GetResourceId(this,
    Com.Appdimens.Ssps.Common.DpQualifier.SmallWidth, 16,
    Com.Appdimens.Ssps.Common.Inverter.Default);
// Use with Resources.GetDimension(resId) if needed
```

### Low-level resolution

```csharp
float px = DimenSsp.GetDimensionInSpPx(this,
    Com.Appdimens.Ssps.Common.DpQualifier.SmallWidth,
    16,
    Com.Appdimens.Ssps.Common.Inverter.Default,
    true); // true: with the user's font scale
```

---

## Facilitators (conditional typography)

Same concepts as **AppDimens Dynamic**, resolved through XML buckets:

```csharp
using Com.Appdimens.Ssps.Code;
using Com.Appdimens.Ssps.Common;

// 16 sp default, 24 sp in landscape
float rotated = DimenSsp.SspRotate(this, 16, 24);
float rotatedLandscape = DimenSsp.SspRotate(this, 16, 24, Orientation.Landscape);

// UI mode (e.g. TV)
float tv = DimenSsp.SspMode(this, 16, 40, UiModeType.Television);

// Qualifier bucket (e.g. sw600)
float tablet = DimenSsp.SspQualifier(this, 16, 22, DpQualifier.SmallWidth, 600);

// Combined rules (+ optional FoldingFeature)
float fold = DimenSsp.SspScreen(this, 16, 28,
    UiModeType.Television, DpQualifier.SmallWidth, 600);
```

**`HspRotate`**, **`WspMode`**, **`HspScreen`**, etc. mirror the **HSP** / **WSP** families.

Kotlin-style extension facilitators (`sspRotatePlain`, nested chains) appear as **`DimenSspExtensionsKt`** when generated; for C#, prefer **two-argument plain overloads** documented upstream to avoid double resource resolution.

---

## `ScaledSp` builder

Priority-ordered rules (first match wins — **not** the same as nested extensions):

```csharp
using Com.Appdimens.Ssps.Code;
using Com.Appdimens.Ssps.Common;

var chain = DimenSsp.Scaled(16)
    .Screen(UiModeType.Television, DpQualifier.SmallWidth, 600, 40)
    .Screen(UiModeType.Television, 32)
    .Screen(Orientation.Landscape, 20);

float px = chain.Ssp(this);           // smallest-width fallback
float pxNoFs = chain.Sem(this);      // ignore font scale
```

Explore generated members on **`ScaledSp`** for **`Hsp`**, **`Wsp`**, **`Resolve`**, and foldable parameters.

---

## XML layouts (Android resources in the AAR)

Use bundled dimens directly in AXAML/Android XML:

```xml
<TextView
    android:textSize="@dimen/_16ssp"
    android:lineSpacingExtra="@dimen/_4ssp" />

<TextView android:textSize="@dimen/_18wsp" />
<TextView android:textSize="@dimen/_20hsp" />
```

Naming: **`_<n>ssp`**, **`_<n>hsp`**, **`_<n>wsp`** (and related variants). Resources ship inside the embedded AAR; no extra Gradle dependency beyond this NuGet for .NET consumers.

---

## Aspect ratio (`*a` / `*ia`)

**`Sspa`**, **`Hspa`**, **`Wspa`**, **`Sema`**, … apply an **aspect-ratio multiplier** on top of the XML-resolved size (parity with **appdimens-dynamic** when the same bucket is selected).

```csharp
DimenSsp.WarmupSspsFactors(this);
float normal = DimenSsp.Ssp(this, 32);
float withAr = DimenSsp.Sspa(this, 32);
```

Factors invalidate when **`smallestScreenWidthDp`**, **`screenWidthDp`**, **`screenHeightDp`**, or **`densityDpi`** change.

---

## Shared types (`Com.Appdimens.Ssps.Common`)

| Type | Purpose |
|------|---------|
| **`DpQualifier`** | `SmallWidth`, `Width`, `Height`, … |
| **`DpQualifierEntry`** | Qualifier + threshold pairs for builders |
| **`Inverter`** | Axis inversion mode for `GetDimensionInSpPx` |
| **`Orientation`** | Portrait / landscape facilitators |
| **`UiModeType`** | TV, car, watch, etc. |
| **`EffectiveDpQualifierKt`** | Effective qualifier helpers |

---

## Jetpack Compose (`com.appdimens.ssps.compose`)

The AAR includes Compose extensions (`16.ssp`, `scaledSp()`, `sspRotate`, …) requiring **`Composer`**. The current binding pipeline **does not produce fully usable C# Compose wrappers** for most of these APIs.

**Recommended for .NET:**

- **`Com.Appdimens.Ssps.Code.DimenSsp`** in Activities, Fragments, custom views  
- **XML `@dimen/_Nssp`** in Android layout resources  
- **`ScaledSp`** builder from C# where generated  

---

## Dependencies brought in by this package

| NuGet | Role |
|-------|------|
| **Xamarin.Kotlin.StdLib** | Kotlin runtime |
| **Xamarin.AndroidX.Core** | Core / resources |
| **Xamarin.AndroidX.Window** | Foldables |
| **Xamarin.AndroidX.Lifecycle.Runtime** | Lifecycle alignment |

---

## Package version vs embedded AAR

| Layer | Version |
|-------|---------|
| **Maven / embedded `.aar`** | **`appdimens-ssps` 3.2.0** |
| **NuGet** | **`3.6.1`** — `net10.0-android` and updated Xamarin AndroidX; Android binary **3.2.0** |

**3.2.0** is the newest version on Maven Central (checked on 2026-12-26). When a newer one is published, `./scripts/sync-aar-from-maven.sh <maven-version>` replaces the files (after checking their SHA-1) and the version in the project; then bump the NuGet version.

---

## Build this binding locally

```bash
cd appdimens-ssps-net-binding
dotnet build AppDimens.Ssps.sln -c Release
```

Smoke test: **`AppDimens.Ssps.SmokeTest`** — produce an APK with:

```bash
dotnet publish AppDimens.Ssps.SmokeTest/AppDimens.Ssps.SmokeTest.csproj -c Release -f net10.0-android -p:AndroidPackageFormat=apk
```

Sync the upstream AAR:

```bash
./scripts/sync-aar-from-maven.sh 3.2.0
```

---

## Related packages

| Package | Focus |
|---------|--------|
| **[Bodenberg.AppDimens.Sdps](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps)** | **SDP/HDP/WDP** layout dimensions (companion layout library) |
| **[Bodenberg.AppDimens.Dynamic](https://www.nuget.org/packages/Bodenberg.AppDimens.Dynamic)** | Code-only **multi-strategy** dp/sp (no XML grids) |
| **[Bodenberg.AppDimens.Maui.Sdps](https://www.nuget.org/packages/Bodenberg.AppDimens.Maui.Sdps)** | **.NET MAUI on every platform** (Android, iOS, Windows, macOS) — same SDP math, native C# |
| **[Bodenberg.AppDimens.Sdps.Wpf](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.Wpf)** · **[.WinForms](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.WinForms)** · **[.WinUI](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.WinUI)** | **Windows desktop** — WPF, Windows Forms, WinUI 3 |
| **[AppDimens.Net.Sdk](https://www.nuget.org/packages/AppDimens.Net.Sdk)** | C# port of AppDimens KMP — 12+ strategies, MAUI / WPF / WinForms / WinUI integrations |

---

## Links

| Resource | URL |
|----------|-----|
| AppDimens (main project — NuGet **Project website**) | https://github.com/bodenberg/appdimens |
| Android library (NuGet **Source repository**; implementation &amp; issues) | https://github.com/bodenberg/appdimens-ssps |
| Maven Central | https://repo1.maven.org/maven2/io/github/bodenberg/appdimens-ssps/3.2.0/ |
| .NET binding monorepo | https://github.com/bodenberg/appdimens-net-binding |

---

## License

**Apache 2.0**, consistent with the upstream library.
