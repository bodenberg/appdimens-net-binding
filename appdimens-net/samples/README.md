# AppDimens.Net samples

One complete app per toolkit. All of them show the same things, because the content lives in one place
(`AppDimens.Samples.Shared`) and each app only draws it.

| App | Toolkit | Runs on |
|---|---|---|
| [`AppDimens.Sample`](AppDimens.Sample) | .NET MAUI | Android, iOS, Mac Catalyst, Windows |
| [`AppDimens.Wpf.Sample`](AppDimens.Wpf.Sample) | WPF | Windows |
| [`AppDimens.WinForms.Sample`](AppDimens.WinForms.Sample) | Windows Forms | Windows |
| [`AppDimens.WinUI.Sample`](AppDimens.WinUI.Sample) | WinUI 3 | Windows |
| [`AppDimens.WebDemo`](AppDimens.WebDemo) | Blazor WebAssembly | browser (self-tests, not a tour) |

## Run

You need the .NET 10 SDK.

```bash
dotnet run --project samples/AppDimens.Wpf.Sample
dotnet run --project samples/AppDimens.WinForms.Sample
dotnet run --project samples/AppDimens.WinUI.Sample

# MAUI on Android, with a device or an emulator connected
dotnet workload install maui-android
dotnet build samples/AppDimens.Sample/AppDimens.Sample -t:Run -f net10.0-android36.1
```

## What to look at

| Feature | Where |
|---|---|
| All 13 strategies, side by side and on a real card | "Strategy" list; first section of the catalog |
| Custom strategies in code | [`SampleCustom.cs`](AppDimens.Samples.Shared/SampleCustom.cs) |
| Custom strategies from JSON | [`appdimens-strategies.json`](AppDimens.Samples.Shared/appdimens-strategies.json) |
| Auto-resize | drag the slider of the box |
| Physical units, percent of the window, conditions per screen | sections of the catalog |
| Font scale | the "Font scale" slider |
| Orientation and window changes | make the window taller than wide, or pick another screen in the list |
| Live XAML (WPF, WinUI 3) | `MainWindow.xaml` |

The code next to each value is the code that calculates it: the compiler copies the text from
[`SampleCatalog.cs`](AppDimens.Samples.Shared/SampleCatalog.cs). The rows pass a context (`c`) only to be able to simulate
other screens; in an app, write `16.Sdp()`.

### Font scale, per toolkit

MAUI and WinUI 3 already multiply `FontSize` by the text size of the system: a normal app does nothing. WPF and Windows
Forms ignore it, so the samples read it (`SystemTextSize` in
[`SampleState.cs`](AppDimens.Samples.Shared/SampleState.cs)) and put it in `Scope.FontScale`.

## Checked in CI

- `tests/AppDimens.Net.Tests/SampleCatalogTests.cs` calculates every row on every screen, and fails when a strategy
  package is missing from the samples.
- The three desktop apps run on Windows with `--snapshot FOLDER`: they open at several sizes, check that the sizes followed
  the window and save pictures (artifact `sample-snapshots` of each run).
- The MAUI app is built for Android.

## Português

Um aplicativo completo por tecnologia: MAUI, WPF, Windows Forms e WinUI 3. Todos mostram o mesmo catálogo: as 13
estratégias, o custom por código e por JSON, o auto-resize, as unidades físicas, a escala de fonte, a orientação e telas
simuladas. Marque **Português** no aplicativo para ver os textos em português. Os comandos para executar estão em
[Run](#run); é preciso ter o SDK do .NET 10.
