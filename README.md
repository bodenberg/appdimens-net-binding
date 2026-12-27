# AppDimens .NET

Monorepo of the **AppDimens** responsive-dimension ecosystem for .NET: **.NET MAUI**, **WPF**, **Windows Forms**,
**WinUI 3** and **.NET for Android**. Write `16` the way you always do — AppDimens scales it to every phone, tablet,
foldable, TV and desktop window.

* **Native .NET libraries** (any OS, any UI framework): the **SDPS family** (`Bodenberg.AppDimens.Maui.Sdps` and its
  WPF / WinForms / WinUI adapters — Android SDP parity) and the **AppDimens.Net family** (complete C# port of
  appdimens-kmp, 12+ strategies, with MAUI / WPF / WinForms / WinUI integrations).
* **Android bindings** (`net10.0-android`) embedding the upstream Kotlin AARs **3.3.0**: `Bodenberg.AppDimens.Sdps`,
  `.Ssps`, `.Dynamic`.

📖 **Documentation for every package (guides + complete API reference): [docs/](docs/README.md)** ·
🤖 [Agent skills](#agent-skills) · 🇧🇷 [Resumo em português](#resumo-em-português)

---

## Which package do I need?

| I am building… | Install | Docs |
|----------------|---------|------|
| **.NET MAUI** app with `{sdp:16}` XAML and Android-style buckets | `Bodenberg.AppDimens.Maui.Sdps` | [guide](docs/Bodenberg.AppDimens.Maui.Sdps/README.md) |
| **.NET MAUI** app with the KMP strategies (fluid, percent, auto…) | `AppDimens.Net.Maui` (+ `AppDimens.Net.Sdk`) | [guide](docs/AppDimens.Net.Maui/README.md) |
| **WPF** app | `Bodenberg.AppDimens.Sdps.Wpf` or `AppDimens.Net.Wpf` | [SDPS](docs/Bodenberg.AppDimens.Sdps.Wpf/README.md) · [AppDimens.Net](docs/AppDimens.Net.Wpf/README.md) |
| **Windows Forms** app | `Bodenberg.AppDimens.Sdps.WinForms` or `AppDimens.Net.WinForms` | [SDPS](docs/Bodenberg.AppDimens.Sdps.WinForms/README.md) · [AppDimens.Net](docs/AppDimens.Net.WinForms/README.md) |
| **WinUI 3** app | `Bodenberg.AppDimens.Sdps.WinUI` or `AppDimens.Net.WinUI` | [SDPS](docs/Bodenberg.AppDimens.Sdps.WinUI/README.md) · [AppDimens.Net](docs/AppDimens.Net.WinUI/README.md) |
| Native **.NET for Android** app, XML `@dimen/_16sdp` (layout + text) | `Bodenberg.AppDimens.Sdps` | [guide](docs/Bodenberg.AppDimens.Sdps/README.md) |
| Native **.NET for Android**, text only `@dimen/_14ssp` | `Bodenberg.AppDimens.Ssps` | [guide](docs/Bodenberg.AppDimens.Ssps/README.md) |
| Native **.NET for Android**, code-only, 15 strategies | `Bodenberg.AppDimens.Dynamic` | [guide](docs/Bodenberg.AppDimens.Dynamic/README.md) |
| Console / Avalonia / Uno / game / tests | `AppDimens.Net` (`HostDimensScope`) | [guide](docs/AppDimens.Net/README.md) |

**SDPS or AppDimens.Net?** Both give the same `Sdp`/`Ssp` results. **SDPS** = Android SDP parity (pre-computed buckets,
`{sdp:16}` short markup, frozen `*i` values). **AppDimens.Net** = KMP parity with 12+ strategies.

## Framework compatibility

| Package | MAUI | WPF | WinForms | WinUI 3 | .NET Android | Target frameworks |
|---------|:----:|:---:|:--------:|:-------:|:------------:|-------------------|
| `Bodenberg.AppDimens.Maui.Sdps` | ✅ | — | — | — | ✅ (via MAUI) | `net8.0`, `net9.0`, `net10.0` (+`net11.0`) |
| `Bodenberg.AppDimens.Sdps.Wpf` | — | ✅ | — | — | — | `net8.0/9.0/10.0-windows` |
| `Bodenberg.AppDimens.Sdps.WinForms` | — | — | ✅ | — | — | `net8.0/9.0/10.0-windows` |
| `Bodenberg.AppDimens.Sdps.WinUI` | — | — | — | ✅ | — | `net8.0/9.0/10.0-windows10.0.19041.0` |
| `AppDimens.Net` + strategies | ✅ | ✅ | ✅ | ✅ | ✅ | `net8.0`, `net9.0`, `net10.0` (+`net11.0`) |
| `AppDimens.Net.Maui` | ✅ | — | — | — | ✅ (via MAUI) | `net8.0`, `net9.0`, `net10.0` |
| `AppDimens.Net.Wpf` / `.WinForms` / `.WinUI` | — | ✅ (`.Wpf`) | ✅ (`.WinForms`) | ✅ (`.WinUI`) | — | `-windows` / `-windows10.0.19041.0` |
| `Bodenberg.AppDimens.Sdps` / `.Ssps` / `.Dynamic` | Android head only | — | — | — | ✅ | `net10.0-android36.0` |

> The Android bindings wrap native Kotlin libraries, so they can only run on Android. For Windows desktop use the
> native packages.

---

## Packages and versions

All packages ship as **3.7.0**.

| NuGet package | Folder | Notes |
|---------------|--------|-------|
| [Bodenberg.AppDimens.Maui.Sdps](https://www.nuget.org/packages/Bodenberg.AppDimens.Maui.Sdps) | [`appdimens-sdps-net/`](appdimens-sdps-net/) | MAUI meta-package (engine is MAUI-free since 3.6.1) |
| [Bodenberg.AppDimens.Sdps.Wpf](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.Wpf) · [.WinForms](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.WinForms) · [.WinUI](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps.WinUI) | [`appdimens-sdps-net/src/`](appdimens-sdps-net/src/) | **new in 3.6.1** — same engine, no MAUI dependency |
| [AppDimens.Net.Sdk](https://www.nuget.org/packages/AppDimens.Net.Sdk) (+ core and 13 satellites) | [`appdimens-net/`](appdimens-net/) | C# port of [appdimens-kmp](https://github.com/bodenberg/appdimens-kmp) |
| [AppDimens.Net.Wpf](https://www.nuget.org/packages/AppDimens.Net.Wpf) · [.WinForms](https://www.nuget.org/packages/AppDimens.Net.WinForms) · [.WinUI](https://www.nuget.org/packages/AppDimens.Net.WinUI) | [`appdimens-net/src/`](appdimens-net/src/) | **new in 3.6.1** |
| [Bodenberg.AppDimens.Sdps](https://www.nuget.org/packages/Bodenberg.AppDimens.Sdps) | [`appdimens-sdps-net-binding/`](appdimens-sdps-net-binding/) | AAR `appdimens-sdps` **3.3.0** |
| [Bodenberg.AppDimens.Ssps](https://www.nuget.org/packages/Bodenberg.AppDimens.Ssps) | [`appdimens-ssps-net-binding/`](appdimens-ssps-net-binding/) | AAR `appdimens-ssps` **3.3.0** |
| [Bodenberg.AppDimens.Dynamic](https://www.nuget.org/packages/Bodenberg.AppDimens.Dynamic) | [`appdimens-dynamic-net-binding/`](appdimens-dynamic-net-binding/) | AARs `appdimens-dynamic` + 14 modules **3.3.0** |

```bash
dotnet add package Bodenberg.AppDimens.Maui.Sdps --version 3.7.0   # MAUI
dotnet add package Bodenberg.AppDimens.Sdps.Wpf --version 3.7.0    # WPF
dotnet add package AppDimens.Net.Sdk --version 3.7.0               # all AppDimens.Net strategies
dotnet add package Bodenberg.AppDimens.Sdps --version 3.7.0        # Android binding
```

### What's new in 3.7.0

* **Same numbers as the other AppDimens libraries**: text grows with the font scale of the user, and orientation names, inches and
  Fit follow what their names say. Some layouts change: read
  [what you may see in your app](appdimens-net/CHANGELOG.md#changes-you-may-see-in-your-app) before you update.
* **`AppDimens.Net.Custom`**: your own scaling strategies, in C#, as a text formula or as JSON shared with the other platforms.
* Every short name for every strategy (`16.PWHdpLw()`, `14.FSsp()`), and decimal values in XAML.
* The window is followed by itself on a second monitor too.
* Android bindings embed the upstream AARs **3.3.0**: `Ssp` applies the font scale once (it was applied twice), and
  `Bodenberg.AppDimens.Dynamic` includes the custom strategies.

### What's new in 3.6.1

* **WPF, Windows Forms and WinUI 3 support** for both native families (6 new packages).
* `Bodenberg.AppDimens.Maui.Sdps`: host-agnostic resolver (`IDisplayMetricsSource`, `UseDisplaySource`), MAUI glue moved
  to `AppDimens.Maui.Hosting` (same namespace), `DimenFunction` enum.
* `AppDimens.Net`: `HostDimensScope` / `AppDimensHost` for any UI host.
* Android bindings embed the upstream AARs **3.2.0** (public API identical to 3.1.x).
* Complete per-package documentation in [`docs/`](docs/README.md), with compile-checked samples.

---

## 30-second tour

```csharp
// .NET MAUI (Bodenberg.AppDimens.Maui.Sdps)
builder.UseAppDimensSdps();                    // MauiProgram.cs
// XAML: Padding="{sdp:16}" FontSize="{ssp:14}"   C#: 16.Sdp(), 14.Ssp()

// WPF (Bodenberg.AppDimens.Sdps.Wpf)
AppDimensWpf.Initialize(this);                 // MainWindow constructor
// XAML: Margin="{sdps:Sdp 16}" FontSize="{sdps:Ssp 14}"  (live on resize)

// Windows Forms (Bodenberg.AppDimens.Sdps.WinForms)
AppDimensWinForms.Initialize(this);
AppDimensWinForms.Apply(this, () => button1.Width = 120.SdpPx());

// WinUI 3 (Bodenberg.AppDimens.Sdps.WinUI)
AppDimensWinUI.Initialize(m_window);           // App.OnLaunched
// XAML: Margin="{sdps:Sdp Value=16}"

// .NET for Android (Bodenberg.AppDimens.Sdps)
// XML: android:padding="@dimen/_16sdp"     C#: DimenSdp.Sdp(this, 16) → pixels
```

---

## Repository layout

```
appdimens-net-binding/
├── docs/                              # Per-package guides + generated API references
├── nupkgs/<version>/                  # Ready-to-publish .nupkg + .snupkg of each release (committed by CI)
├── appdimens-sdps-net/                # SDPS native: MAUI + WPF/WinForms/WinUI adapters (src/ tests/ samples/ scripts/)
├── appdimens-net/                     # AppDimens.Net (KMP port): core, strategies, MAUI/WPF/WinForms/WinUI
├── appdimens-sdps-net-binding/        # Android binding (Binding/, SmokeTest/, scripts/sync-aar-from-maven.sh)
├── appdimens-ssps-net-binding/        # same structure
├── appdimens-dynamic-net-binding/     # same structure
├── tools/                             # ApiDocGen (.NET API docs), aar-api-doc.py, sync-guides.py
├── scripts/generate-docs.sh           # Regenerates docs/*/API.md and mirrored guides
├── build-bindings.sh                  # Builds the three bindings (Release, net10.0-android36.0)
├── skills/<name>/SKILL.md             # Agent skills: how to USE each library set (one per set)
└── MAINTAINING.md                     # Maintainer guide (build, pack, AAR sync, release, conventions)
```

---

## Requirements (to build this repository)

| Requirement | Notes |
|-------------|-------|
| **.NET SDK** | **10** (`global.json` per folder); SDK 8/9 runtimes to run the multi-target tests |
| **Native libraries** | build on Windows, Linux or macOS (`EnableWindowsTargeting` compiles WPF/WinForms/WinUI everywhere; desktop tests run on Windows) |
| **Android bindings** | Android workload (`dotnet workload install android`), JDK **17 or 21**, Android SDK platform **36+**, minimum API **24** |
| **Python 3** | `appdimens-sdps-net/scripts/generate-dimens.py` (bucket tables) and doc tools |

## Build, test and pack

```bash
# SDPS native (MAUI meta-package + WPF/WinForms/WinUI adapters): tests + pack + checks
cd appdimens-sdps-net && python3 scripts/generate-dimens.py && ./scripts/publish-nuget.sh

# AppDimens.Net family: tests + pack every package
cd appdimens-net && ./scripts/pack-nuget.sh

# Desktop adapter tests (Windows only)
dotnet test appdimens-sdps-net/tests/AppDimens.Sdps.Desktop.Tests
dotnet test appdimens-net/tests/AppDimens.Net.Desktop.Tests

# Android bindings
./build-bindings.sh
./scripts/sync-aar-from-maven.sh sdps 3.3.0   # refresh AAR + .pom/.module/-javadoc.jar (sdps, ssps or dynamic)

# Documentation
./scripts/generate-docs.sh
```

Local builds land in `*/artifacts/nuget/` (ignored by git). The official packages of each release are committed by the
Release workflow to [`nupkgs/<version>/`](nupkgs/).

## CI / Release

* **CI** (`.github/workflows/ci.yml`, push/PR to `main` or manual): SDPS tests + pack verification, AppDimens.Net
  tests + pack, desktop tests on `windows-latest`, Android bindings for `net8/9/10-android`.
* **Release** (`.github/workflows/release.yml`, manual `workflow_dispatch`): builds, tests and packs **every** package,
  uploads them as the `nuget-packages` artifact and, with `push_nuget = true`, pushes them to NuGet.org
  (no stored key: NuGet trusted publishing); with `commit_packages = true` it commits the `.nupkg`/`.snupkg` files to `nupkgs/<version>/`.

Full maintainer guide (layout, architecture, versioning, AAR sync, docs conventions): [MAINTAINING.md](MAINTAINING.md).

---

## Agent skills

[`skills/`](skills/README.md) has one **Agent Skill** per library set, so AI coding agents (Claude Code and others)
know how to install, initialize and use the libraries in *your* app. Copy the folder into `.claude/skills/`:

| Skill | For |
|-------|-----|
| [`appdimens-sdps-net`](skills/appdimens-sdps-net/SKILL.md) | `Bodenberg.AppDimens.Maui.Sdps` + `Bodenberg.AppDimens.Sdps.Wpf` / `.WinForms` / `.WinUI` |
| [`appdimens-net`](skills/appdimens-net/SKILL.md) | `AppDimens.Net` core, `AppDimens.Net.Sdk`, strategies, `.Maui` / `.Wpf` / `.WinForms` / `.WinUI` |
| [`appdimens-android-sdps-ssps`](skills/appdimens-android-sdps-ssps/SKILL.md) | `Bodenberg.AppDimens.Sdps`, `Bodenberg.AppDimens.Ssps` (Android, `@dimen/_16sdp`) |
| [`appdimens-android-dynamic`](skills/appdimens-android-dynamic/SKILL.md) | `Bodenberg.AppDimens.Dynamic` (Android, code-only strategies) |

---

## Links

| Resource | URL |
|----------|-----|
| AppDimens (main project) | https://github.com/bodenberg/appdimens |
| Android SDPS / SSPS / Dynamic | https://github.com/bodenberg/appdimens-sdps · https://github.com/bodenberg/appdimens-ssps · https://github.com/bodenberg/appdimens-dynamic |
| KMP (reference for the AppDimens.Net port) | https://github.com/bodenberg/appdimens-kmp |
| This repository | https://github.com/bodenberg/appdimens-net-binding |

---

<!-- appdimens-family:begin (maintained in bodenberg/appdimens tools/family_block.py) -->
## 🌍 AppDimens family

Same token names and the same math on every platform — [hub](https://github.com/bodenberg/appdimens) · [AI agent skills](https://github.com/bodenberg/appdimens-skills) · [custom strategies](https://github.com/bodenberg/appdimens/blob/main/DOCS/CUSTOM.md) (one JSON for every platform).

| Platform | Library | Scaled `16` |
|---|---|---|
| Android — Jetpack Compose, Views, Java | [appdimens-dynamic](https://github.com/bodenberg/appdimens-dynamic) | `16.sdp` · `16.sdp(context)` |
| Android — XML resources | [appdimens-sdps](https://github.com/bodenberg/appdimens-sdps) | `@dimen/_16sdp` |
| Android — XML text sizes | [appdimens-ssps](https://github.com/bodenberg/appdimens-ssps) | `@dimen/_16ssp` |
| Kotlin / Compose Multiplatform | [appdimens-kmp](https://github.com/bodenberg/appdimens-kmp) | `16.sdp` |
| iOS · macOS — SwiftUI, UIKit, AppKit, Metal | [appdimens-ios](https://github.com/bodenberg/appdimens-ios) | `16.sdp` |
| Flutter | [appdimens-flutter](https://github.com/bodenberg/appdimens-flutter) | `16.sdp` |
| React Native / Expo | [appdimens-react-native](https://github.com/bodenberg/appdimens-react-native) | `sdp(16)` |
| Web — HTML/CSS, React, Vue, Svelte, Angular | [appdimens-web](https://github.com/bodenberg/appdimens-web) | `sdp(16)` · `16sdp` |
| .NET — MAUI, WPF, WinForms, WinUI, Android | **appdimens-net-binding** (this repository) | `16.Sdp()` · `{sdp:16}` |
| Qt 5/6 — QML, Widgets | [appdimens-qt](https://github.com/bodenberg/appdimens-qt) | `AppDimens.sdp(16)` · `16_sdp` |
| GTK 3/4 and portable C99 | [appdimens-gtk](https://github.com/bodenberg/appdimens-gtk) | `16sdp` (CSS) · `ad_sdp(&m, 16)` |
| LVGL 8/9 — MCUs, embedded Linux | [appdimens-lvgl](https://github.com/bodenberg/appdimens-lvgl) | `lv_ad_sdp(16)` |
| Roku — BrightScript / SceneGraph | [appdimens-roku](https://github.com/bodenberg/appdimens-roku) | `sdp(16)` · `ad.sdp(16)` |
| Python — Tkinter, Qt, Kivy, pygame, Blender | [appdimens-py](https://github.com/bodenberg/appdimens-py) | `ad.sdp(16)` |
| PHP — Laravel, Symfony, WordPress | [appdimens-php](https://github.com/bodenberg/appdimens-php) | `$d->sdp(16)` · `16sdp` |
| Rust — egui, iced, Slint, Bevy, embedded | [appdimens-rust](https://github.com/bodenberg/appdimens-rust) | `d.sdp(16.0)` |
| HarmonyOS — ArkTS, ArkUI | [appdimens-harmonyos](https://github.com/bodenberg/appdimens-harmonyos) | `sdp(16)` |
| Go — Fyne, Gio, Ebitengine | [appdimens-go](https://github.com/bodenberg/appdimens-go) | `d.Sdp(16)` |
| Games — Unity, Unreal, Godot, C/C++, .NET, Android | [appdimens-games](https://github.com/bodenberg/appdimens-games) | `64f.ASdp()` · `AppDimens.asdp(64)` · `appdimens::asdp(64)` |

<!-- appdimens-family:end -->

## Resumo em português

Este repositório contém o ecossistema **AppDimens para .NET** — dimensões responsivas para **MAUI, WPF, Windows Forms,
WinUI 3 e Android**:

* **Família SDPS** (`Bodenberg.AppDimens.Maui.Sdps` + adaptadores `.Sdps.Wpf`, `.Sdps.WinForms`, `.Sdps.WinUI`):
  paridade com o SDP do Android, `{sdp:16}` no MAUI, `{sdps:Sdp 16}` no WPF/WinUI, `120.SdpPx()` no WinForms.
* **Família AppDimens.Net** (port do appdimens-kmp, 12+ estratégias) com integrações para MAUI, WPF, WinForms e WinUI.
* **Bindings Android** (`Bodenberg.AppDimens.Sdps`, `.Ssps`, `.Dynamic`) com as AARs **3.3.0**.

Todos os pacotes estão na versão **3.7.0**. Para começar, veja a tabela [Which package do I need?](#which-package-do-i-need)
e abra o guia do seu framework em [docs/](docs/README.md) — cada guia é passo a passo, com exemplos completos para cada
caso, e tem a referência completa da API.

Para agentes de IA, [`skills/`](skills/README.md) traz **uma skill por conjunto de bibliotecas** (SDPS nativo,
AppDimens.Net, bindings Android Sdps/Ssps e Dynamic) — copie a pasta para `.claude/skills/` do seu projeto. O guia de
manutenção do repositório está em [MAINTAINING.md](MAINTAINING.md).

## License

**Apache 2.0**, consistent with the upstream AppDimens libraries.
