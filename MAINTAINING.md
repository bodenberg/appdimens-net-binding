# Maintaining AppDimens .NET

Maintainer guide for this monorepo: layout, architecture, build/test/pack, CI/release and conventions.
For **using** the libraries in an app, see [docs/](docs/README.md) and the per-library agent skills in
[skills/](skills/README.md).

Responsive-dimension ecosystem for .NET. **26 NuGet packages**, all versioned in lockstep (currently **3.6.1**):

* **SDPS family** (`appdimens-sdps-net/`) — Android SDP parity, native .NET: `Bodenberg.AppDimens.Maui.Sdps` (MAUI meta-package)
  + `Bodenberg.AppDimens.Sdps.Wpf` / `.WinForms` / `.WinUI` (desktop adapters, self-contained, no MAUI).
* **AppDimens.Net family** (`appdimens-net/`) — bit-for-bit C# port of appdimens-kmp: core `AppDimens.Net`, 13 strategy
  satellites, `AppDimens.Net.Sdk` meta-package, integrations `.Maui` / `.Wpf` / `.WinForms` / `.WinUI`.
* **Android bindings** — `Bodenberg.AppDimens.Sdps` / `.Ssps` / `.Dynamic` (`net10.0-android36.0`, AARs **3.2.0**).

## Layout

| Folder | What it is | NuGet |
|--------|-----------|-------|
| `appdimens-sdps-net/src/AppDimens.Maui*` | SDPS engine + MAUI layers. `AppDimens.Maui` (resolver) and `Core/Inverters/Responsive/Builders/Helpers/Resources` are **MAUI-free**; MAUI-only code lives in `AppDimens.Maui.Hosting` (UseAppDimensSdps, AppDimensSdpsWindow, MauiDisplayMetricsSource), `Extensions`, `Markup`, `Xaml`, `Converters` | `Bodenberg.AppDimens.Maui.Sdps` (packed from `AppDimens.Maui.Sdk`) |
| `appdimens-sdps-net/src/AppDimens.Sdps.{Wpf,WinForms,WinUI}` | Desktop adapters (shared settings in `src/AppDimens.Sdps.Desktop.props`) | `Bodenberg.AppDimens.Sdps.{Wpf,WinForms,WinUI}` |
| `appdimens-net/src/AppDimens.Net*` | Core, strategies, Sdk, Maui, Wpf, WinForms, WinUI (desktop settings in `src/AppDimens.Net.Desktop.props`) | `AppDimens.Net.*` |
| `appdimens-{sdps,ssps,dynamic}-net-binding/` | `<X>.Binding/` (csproj + `Jars/*.aar` + `Maven/` pom/module/javadoc + `Transforms/` + `Additions/`), `<X>.SmokeTest/`, `scripts/sync-aar-from-maven.sh` | `Bodenberg.AppDimens.{Sdps,Ssps,Dynamic}` |
| `docs/<PackageId>/` | `README.md` guide + generated `API.md` for every package; index `docs/README.md` | — |
| `tools/` | `ApiDocGen` (MetadataLoadContext API docs), `aar-api-doc.py` (javap → C# names), `sync-guides.py` | — |
| `skills/<name>/` | Agent skills for **using** each library set (`SKILL.md`, one per set) | — |

## Architecture notes

- **SDPS host abstraction**: `AppDimensResolver` reads metrics from an `IDisplayMetricsSource` (`AppDimens.Maui.Core`).
  Default = `MauiDisplayMetricsSource`, resolved **by name** from `AppDimens.Maui.Hosting` (DynamicDependency keeps it under
  trimming); non-MAUI hosts call `AppDimensResolver.Instance.UseDisplaySource(...)` before `Initialize` (adapters do it).
  Never add a MAUI type reference to `AppDimens.Maui` — the WPF XAML compiler fails (MC1000) on referenced assemblies that
  expose MAUI types.
- **Self-contained packing**: projects with `AppDimensEmbedReferences=true` (and `AppDimens.Maui.Sdk`) embed all project
  references via `Directory.Pack.targets`, imported from `Directory.Build.targets` (must be evaluated after the project body).
- **AppDimens.Net hosts**: `HostDimensScope` (core) is the base of every window scope; `AppDimensHost.Activate(scope)` wires
  the cache watcher + ambient context.
- **Desktop markup**: WPF returns a live `Binding` to `DimenLiveSource.Version` through `DimenConverter`; WinUI keeps a weak
  registry and re-applies values on resize. Unhook window events on the window's own UI thread (Dispatcher/DispatcherQueue).
- **WinUI projects** reference `Microsoft.WindowsAppSDK` with `ExcludeAssets="build;buildTransitive"` (PRI/AppX tasks need
  Visual Studio's MSBuild; libraries only need the reference assemblies).
- **Changelog**: `appdimens-net/CHANGELOG.md`; add to *Unreleased* whatever changes a result or the API, and name the version on release.
- **Conformance**: `appdimens-net/scripts/conformance.sh` answers the shared cases of the AppDimens family (kit in the hub,
  pinned by `KIT_COMMIT`; adapter in `tests/conformance`). It must stay at 0 failed and 0 not supported.
- **Short names** of AppDimens.Net: `appdimens-net/scripts/generate-short-names.py` writes every `ShortNames.g.cs`.
- **Generated code**: `scripts/generate-desktop-api.py` in each family regenerates `DimenFunction`, markup extensions and int
  extensions — edit the script, not the `*.g.cs`/`DimenFunction.cs` output.

## Build, test, pack

```bash
cd appdimens-sdps-net
python3 scripts/generate-dimens.py                  # REQUIRED before build/test (Generated/ buckets)
./scripts/publish-nuget.sh                          # tests + pack + checks: Maui.Sdps + Sdps.Wpf/WinForms/WinUI (--push to publish)

cd ../appdimens-net
./scripts/pack-nuget.sh                             # tests + pack every AppDimens.Net.* (--push to publish)

dotnet test appdimens-sdps-net/tests/AppDimens.Sdps.Desktop.Tests   # Windows only
dotnet test appdimens-net/tests/AppDimens.Net.Desktop.Tests         # Windows only

./build-bindings.sh                                 # 3 bindings, Release, net10.0-android36.0
./scripts/generate-docs.sh                          # docs/*/API.md + mirrored guides
```

Requirements: .NET 10 SDK (`global.json` per folder), runtimes 8/9 for multi-target tests; desktop libraries compile on any OS
(`EnableWindowsTargeting`), desktop tests run on Windows; bindings need the Android workload, JDK 17/21 and Android SDK 36+.

## CI / Release

- `ci.yml` (push to main, every PR, manual): SDPS tests/pack, AppDimens.Net tests/pack, AppDimens.Net conformance, Windows desktop tests + WinUI build,
  every sample, demo and benchmark project,
  bindings matrix net8/9/10-android (verifies the versioned AARs; does not re-download them).
- `bindings-device.yml` (changes in the bindings, manual): opens the smoke test app of each binding on an emulator in 4 screens and
  checks the values; Dynamic is compared with AppDimens.Net in every strategy. Each binding also runs with AARs built from
  the `main` branch of its Android library, to find what the next Maven version needs before it is published. The Ssps checks
  expect the double font scale of the AAR 3.2.0 from that version only. Locally, with an
  emulator open: `scripts/run-binding-smoke.sh <sdps|ssps|dynamic>`.
- `release.yml` (manual `workflow_dispatch`, can be dispatched on any branch): packs **all 26 packages** into the
  `nuget-packages` artifact; `push_nuget=true` pushes to NuGet.org by trusted publishing, with no stored key (setup in the workflow); `commit_packages=true` commits
  the `.nupkg`/`.snupkg` files to `nupkgs/<version>/` on the dispatched branch (pull before pushing again). Bindings are packed for
  `net10.0-android36.0` (same as previous releases).

## Conventions

- **Versioning**: `<Version>` in the three Binding `.csproj` + `appdimens-sdps-net/Directory.Build.props` +
  `appdimens-net/Directory.Build.props` (+ SmokeTest/Sample `ApplicationDisplayVersion`). Keep everything in lockstep;
  bump the patch (+0.0.1) for maintenance releases.
- **AAR sync**: `./scripts/sync-aar-from-maven.sh <sdps|ssps|dynamic> <version>` (`MAVEN_REPO=https://maven-central.storage-download.googleapis.com/maven2`
  on HTTP 429). It checks the SHA-1 of every file and changes `Jars/`, `Maven/` and `<AppDimensAarVersion>`, the only place
  with the version in the project and in CI. Then: README "Package version vs embedded AAR" → compare the public API
  (`javap -public` diff) and the POM dependencies against the Kotlin/AndroidX pins → bump the NuGet version.
- **AndroidX/Kotlin pins**: each target framework uses packages that support it, so net8 and net9 stay on older Kotlin versions
  than the POM. That is safe while every Kotlin method the AARs call exists there, which was checked for 3.2.0 with Kotlin 2.2.21
  and 2.3.21; check it again for a new AAR.
- **Binding code**: never hand-edit generated JNI wrappers; use `Transforms/Metadata.xml` and `Additions/*.cs`.
- **Docs**: package READMEs are what NuGet shows — keep them beginner-friendly (install → initialize → use → cheat sheet →
  Portuguese summary) and link to `docs/<PackageId>/`. `docs/AppDimens.Net*` guides are hand-written; `docs/Bodenberg.*`
  guides are mirrors of the package READMEs (`tools/sync-guides.py`); every `API.md` is generated. Run
  `./scripts/generate-docs.sh` after API or README changes. C# samples must compile (verify by extracting the code blocks
  into a scratch project referencing the packages).
- **Skills** (`skills/<name>/SKILL.md`) describe how to *use* each library set (SDPS native, AppDimens.Net, Android
  Sdps/Ssps, Android Dynamic). Update the matching skill whenever a public API, setup call or version changes.
- **Historical docs** (`appdimens-sdps-net/docs/AUDIT-*`, `appdimens-net/AUDIT_REPORT.md`, `appdimens-net/PLAN.md`) are dated
  snapshots — do not rewrite them; only living docs (READMEs, LLMS.txt, docs/, DOCUMENTATION/) are updated.

## Common tasks

- **Bump package version**: the `<Version>` locations above + install snippets in README.md / LLMS.txt / package READMEs /
  `skills/*/SKILL.md`.
- **New upstream Maven release**: see AAR sync above; rebuild + `./scripts/generate-docs.sh` (refreshes binding API.md).
- **New public API**: XML-doc it (shows up in `API.md`), regenerate docs, add a sample to the package guide.
- **Publish**: dispatch `release.yml` with `push_nuget=true`, or run the two pack scripts with `--push` plus the bindings
  (`dotnet pack <X>.Binding -c Release -p:BindingTargetFrameworks=net10.0-android36.0`).
