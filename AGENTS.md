# Repository Guidelines

## Recent Tooling Mistakes To Avoid

These are recurring issues observed when using AI coding agents and shell wrappers. Follow these guidelines even if the commands appear syntactically correct.

- Do not combine `cmd.exe` variable assignment and use in the same command line. `%VAR%` is expanded before `set` takes effect, which created a stash named `"%STASH_MSG%"`. Correct example: `git stash push -m "3493-followup" -- .`
- Do not pass complex PowerShell through `cmd.exe` with unescaped `$variables`; `cmd.exe` can strip or alter the command before PowerShell sees it. Correct example: run PowerShell directly with `$path = Join-Path (Get-Location) 'AGENTS.md'; Get-Content -LiteralPath $path -Raw`.
- Do not build long `git commit -m` commands when the body contains tokens such as `--check`; argument parsing can treat body text as options. Correct example: write the message to a temp file and run `git commit -F <message-file>`.
- Do not rely on shell quotes for `gh` arguments with spaces when the wrapper has already mishandled them. Correct example: use a JSON input file with `gh api ... --input <json-file>` or a PowerShell argument array.
- Do not try to rename an existing stash with `git stash store -m`; stash display names may still come from the original stash commit. Correct example: re-apply the stash, then create a fresh `git stash push -m "3493-followup" -- .` if the label matters.
- Do not over-escape regex patterns for `rg`. A pattern like `msbuild\\.exe` can search for the wrong text. Correct example in PowerShell: `$pattern = 'msbuild\.exe'; $root = 'Scripts'; rg -n $pattern $root --glob '*.cmd'`.
- Do not use `findstr` quoted path experiments for ordinary file reads or searches. Correct example: `$path = 'Scripts\VS2022\rebuild-build-nightly.cmd'; Select-String -LiteralPath $path -Pattern 'nightly.proj'`.
- Do not `git clone` [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) when `..\Standard-Toolkit-Demos` already exists. Reuse that working tree: switch to `alpha` if not already on it, then create a new `alpha-…` branch from `alpha`. Clone only when the parent folder is missing (see **Standard-Toolkit-Demos**).
- Do not pack extra nupkg files as `lib\$(TargetFramework)\` for `netX.0-windows` (NU5128: extra `net8.0-windows` folder vs nuspec `net8.0-windows7.0`). Use `_KryptonPackageLibFolder` (see **WinForms Designer Extensibility SDK**).
- Do not `dotnet pack` after a VS 2026 build that skipped net11 without `-p:ExcludeNet11=true` on **both** restore and pack (or pack with a rebuild so net11 compiles). Otherwise NU5128 asks for `net11.0-windows7.0` lib assemblies that were never built.
- Do not capture PR screenshots with bare `Graphics.CopyFromScreen` after only `$form.Show()` / `$form.Activate()`. Cursor, Visual Studio, or the terminal often stays on top, so the PNG shows the IDE instead of the demo. Correct example: call `Save-UnitTestWindowPng` from `Scripts/UnitTests/UnitTestCommon.ps1` (PrintWindow of the HWND; see **UI Screenshots / GIFs**).
- Do not finish a [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) example with only code (or only a Toolkit `Documents/PR/` shot). Save the gallery PNG/GIF **inside the example project folder** and wire it into that category’s `README.md` (see **Standard-Toolkit-Demos** → **Category README entry and screenshot / GIF**).
- Do not add a WinForms `.resx` whose generated `obj` path reaches 260 characters. `GenerateResource` names that file from the folder path and fails with `MSB3554` when Windows long paths are off. Keep the class name and shorten the manifest name (see **Generated .resx path length**).
- Do not `dotnet build` suite projects with `-o` / `--output` into a temporary folder under `Bin\` (for example `net472-snapcheck`) and then delete that folder. `-o` overrides the shared per-TFM `OutputPath` (`UseCommonOutputDirectory=true` in `Directory.Build.targets`), so dependency outputs such as `Krypton.Toolkit.Utilities.dll` land in the temp folder and `FileListAbsolute` keeps pointing there. After the folder is removed, dependents fail with CS0006 (metadata file could not be found). Prefer the default `Bin\<Configuration>\<tfm>\` path, or an isolated worktree / output outside the shared Bin tree. If this already happened: delete the poisoned project’s `obj\Debug` (and Dialogs if needed), then rebuild without `-o`.

## Always

Before considering a task complete:

- For every code change, build the complete suite in the Visual Studio IDE using `Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.slnx` (Debug by default). Open the solution in Visual Studio 2022 or Visual Studio 2026 and run **Build > Build Solution** (`Ctrl+Shift+B`). Record the result; a command-line or project-only build does not replace this IDE validation. If Visual Studio is unavailable, report that the required IDE build was not run.
- Build the affected project if instructed.
- Fix any compiler or analyzer warnings introduced by the change; treat new warnings as part of the build (do not leave them for later). Prefer fixing pre-existing warnings in files you already touch when the fix is small and local; do not expand into a repo-wide warning cleanup unless asked.
- Check files you create or edit for UTF-8 BOM encoding issues and fix them (see **Coding Style & Naming Conventions**). Do not leave UTF-8-without-BOM or wrong-encoding files when the repo expects UTF-8 with BOM; do not expand into a repo-wide encoding cleanup unless asked.
- Update TestForm when adding a feature.
- When adding a feature, also add or append a comprehensive consumer demo in [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) (see **Standard-Toolkit-Demos**). Reuse `..\Standard-Toolkit-Demos` if it already exists (do **not** clone again); clone into the parent only if that folder is missing. Then switch to `alpha` (if not already on it) and create a new `alpha-…` branch from `alpha`. It is not part of this repository. If an example already exists, do not overwrite it; append. Always capture a gallery screenshot or GIF **into the example project folder** and register or refresh it in that category’s `README.md` (required for every **new** example project; also required when an **append** changes the visible default look — see **Standard-Toolkit-Demos** → **Category README entry and screenshot / GIF**).
- Update Changelog.md for completed features and bug fixes.
- When a change is **breaking** for consumers, also update `README.md` under **Breaking Changes** (see **Breaking Changes (README)**). The entry must follow the existing pattern in that section.
- Add developer documentation for substantial new features (see **Feature Developer Documentation**). Keep `Documents/Development/` files **out of pull requests**.
- Write a PR description in `Documents/PR/` for completed features and bug fixes. Do **not** include the PR description file in the pull request. Do **not** open, create, or push a GitHub pull request unless the user explicitly asks (see **Pull Request Descriptions**). When a PR is opened with consent, use that file as the GitHub PR body.
- For completed features and bug fixes, capture a screenshot of the successful local **build log** into the local `Documents/PR/` description. Do not leave **Build log** as a placeholder, and do **not** upload or attach the image to the GitHub pull request (see **Build Log Screenshot**).
- For UI-visible changes, capture screenshots (or a short GIF when motion is the point) into the local `Documents/PR/` description. Do not leave **Screenshots / GIFs** as a placeholder, and do **not** upload or attach the images to the GitHub pull request (see **UI Screenshots / GIFs**).
- When UI behaviour is verified with ad-hoc PowerShell / UI Automation (mouse synthesise, screenshots, hosted `TestForm` demos), **keep those scripts under `Scripts/UnitTests/`** instead of leaving them only under `Bin/` or deleting them after the session. Prefer reusable, named scripts with a short note in `Scripts/UnitTests/README.md` (see **Unit Test Scripts**).
- When adding or changing library-owned localisable strings, put them on that library’s translation catalog (see **Translation Catalogs**). Do not add a second persistence stack or hardcode new user-visible chrome that the catalog cannot override.

## Shell Guidelines

- Prefer PowerShell for shell commands.
- Use cmd.exe only when reproducing Windows batch behavior.
- Use PowerShell cmdlets instead of findstr where possible.
- Avoid relying on cmd.exe variable expansion for complex commands.
- For complex Git operations, prefer temporary files or PowerShell arrays over long quoted command lines.

## Environment

- OS: Windows
- Tools: Visual Studio 2022 (v17) or Visual Studio 2026 (v18) and appropriate .NET SDKs starting with `net472`
- Build scripts are Windows `.cmd` files under `Scripts/`; do not run them unless explicitly instructed (see **Build, Test, and Development Commands**)

## Project Structure & Module Organization

- `Source/Krypton Components`: Visual Studio solution `Krypton Toolkit Suite 2022 - VS2022.slnx`, with library projects in three folders. `Core` holds Docking, Navigator, Ribbon, Toolkit, Workspace, Interop, Resources, Shared, and Themes. `Utilities` holds Toolkit.Utilities, Navigator.Utilities, UpdateHelper, JumpList, Charting, Gauges, Drawing, Dialogs, and Graphs. `Design` holds every `Krypton.*.Design` project, including `Krypton.Graphs.Design`, plus Design.Client and Design.Protocol. `Krypton.Standard.Toolkit` stays beside those three folders. New library projects go in `Core`, `Design`, or `Utilities`.
- `Krypton.Translations` lives in `Source/Krypton Components/Shared`. It is the WinForms-free catalog engine, `IsPackable=false`, and is packed beside other bundled DLLs (see **Translation Catalogs**).
- Design-time projects (`Krypton.*.Design`, `Krypton.Toolkit.Design.Client`, `Krypton.Toolkit.Design.Protocol`) live in `Source/Krypton Components/Design` and the **Design** solution folder. They are not packable on their own; pack copies them into consumer nupkgs (see **WinForms Designer Extensibility SDK**).
- `Krypton.Standard.Toolkit` is the aggregate NuGet project: it bundles referenced binaries (including `Krypton.Themes.dll` and `lib\{tfm}\Design\WinForms`) into one nupkg.
- `Source/TestHarnesses/TestForm`: WinForms sample app used to validate changes; add or extend demos here when features or bugs are completed (see **TestForm Demos**). Library folders omit `.` from assembly names (`KryptonToolkit`, `KryptonToolkitUtilities`, not `Krypton.Toolkit`); new feature demos sit under that folder’s `Feature` subfolder and issue repros under `Bugs`.
- [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) is a **separate** repo in the directory above this project (`..\Standard-Toolkit-Demos`), not a folder inside Standard-Toolkit. Reuse that folder if it exists (do **not** clone again); clone there only if missing. When completing a feature, add a consumer example (or **append** if one exists; do not overwrite) on a new `alpha-…` branch from `alpha` (see **Standard-Toolkit-Demos**)
- `Source/TestHarnesses`: `TestForm` and smaller repro harnesses (for example `ThemeSwapRepro`). New samples and harnesses go here, not under `Source/Krypton Components`.
- `Scripts/`: Build and packaging scripts; `run.cmd` (root) launches an interactive menu; scripts live under `Scripts/VS2022/`, `Scripts/Current/`, `Scripts/Build/` (e.g., `build-stable.cmd`, `build-canary.cmd`, `build-nightly.cmd`, `build-release-candidate.cmd`, `build.proj`)
- `Scripts/UnitTests/`: Reusable PowerShell UI-automation helpers for interactive validation of `TestForm` scenarios (see **Unit Test Scripts**)
- `Bin/`: Build outputs by configuration (e.g., `Bin/Debug`)
- `Documents/`, `Assets/`, `Logs/`: Docs, images, and build logs
- `README.md`: Consumer-facing project overview; **Breaking Changes** lists migration notes for each major version (see **Breaking Changes (README)**)
- `Documents/Changelog/Changelog.md`: User-facing release notes for completed bugs and features
- `Documents/Development/`: In-depth developer guides for completed features (APIs, architecture, usage); may be a single `.md` or a folder with `README.md` index plus chapters; not listed in `Documents/Changelog/Changelog.md` or `Scripts/ModernBuild/README.md`; **do not include these files in new or existing PRs**
- `Documents/PR/`: One Markdown PR description per completed bug fix or feature, drafted locally and used as the GitHub PR body **only when the user explicitly asks to open a PR**; **do not include that description file in new or existing PRs** (see **Pull Request Descriptions**)

## Architecture

- `Krypton.Toolkit` contains the shared infrastructure.
- `Krypton.Interop` holds shared internal Win32/P/Invoke and net472 nullable polyfills; referenced by `Krypton.Toolkit` and consumed transitively by sibling assemblies.
- `Krypton.Resources` holds the shared image/string resource bank (`ResourceFiles` / theme bitmaps); `IsPackable=false` and bundled into `Krypton.Toolkit` / sibling / `Krypton.Standard.Toolkit` nupkgs via `Krypton.Resources.Package.targets` (same pattern as Interop). Typed accessors stay under `Krypton.Toolkit.ResourceFiles.*` namespaces. If the DLL is missing at runtime, Toolkit loads an embedded placeholder with the same assembly identity: the process still starts, control text stays visible, and string resources (palette schemas, Outlook grid) still resolve. Theme images are drawn fallbacks (checks, arrows, window buttons) at the original size, on the magenta colour key, until `Krypton.Resources.dll` is deployed beside `Krypton.Toolkit.dll`.
- `Krypton.Themes` holds **extra** builtin palettes (optional assembly, auto-discovered). Toolkit must **not** project-reference Themes (cycle). `Krypton.Standard.Toolkit` **does** reference Themes and must pack `Krypton.Themes.dll` into `lib\{tfm}\` so extra palettes auto-discover. Individual `Krypton.Toolkit` packages do not include Themes.
- `Krypton.Drawing` is `IsPackable=false`. It is referenced only by `Krypton.Standard.Toolkit` and samples. Toolkit must **not** reference it. SVG is rasterized with Direct2D on Windows 10 version 1703 and later. The aggregate package does not ship Svg.Skia, SkiaSharp, or HarfBuzzSharp.
- `Krypton.Graphs` is `IsPackable=false` and has no NuGet package id of its own. `Krypton.Standard.Toolkit` references it and packs `Krypton.Graphs.dll` (plus XML docs and PDB) into `lib\{tfm}\`, and packs `Krypton.Graphs.Design.dll` into `lib\{tfm}\Design\WinForms\Server\`. Do not publish `Krypton.Graphs` as its own package.
- Out-of-process designers for modern Windows TFMs live in `Krypton.*.Design` (issue [#593](https://github.com/Krypton-Suite/Standard-Toolkit/issues/593)). Runtime libraries must not reference `Microsoft.WinForms.Designer.SDK` or ProjectReference a Design project (cycle). See **WinForms Designer Extensibility SDK**.
- `Krypton.Ribbon` depends on `Krypton.Toolkit`.
- `Krypton.Navigator` depends on `Krypton.Toolkit`.
- `Krypton.Translations` is the shared catalog engine (`IsPackable=false`, no WinForms). Libraries own strings and defaults; the engine owns load, save, validate, merge, discover, and culture fallback. Toolkit must not take a cycle on sibling catalogs. See **Translation Catalogs**.
- Rendering flows through the palette and renderer abstractions.
- New controls should integrate with the palette system rather than hardcoding appearance.
- New library-owned localisable strings go on that library’s translation catalog rather than hardcoded UI text.

## Translation Catalogs

Issue [#4996](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4996). Each Standard Toolkit assembly that owns localisable strings has an independent catalog. `Krypton.Translations` is the shared engine. Existing `KryptonManager` ToolkitTranslations APIs, `ToolkitTranslations.*` files, Ribbon instance files, and `KryptonCustomStrings` files stay in place.

### Placement

| Layer | Role |
| ----- | ---- |
| `Krypton.Translations` | WinForms-free engine: registry, XML/JSON, file store, culture fallback, validation, merge, security checks. `UseWindowsForms=false`. TFMs follow the suite so restore and pack stay aligned. |
| Owning library | Strings type, English defaults, `Reset`, and a `*TranslationCatalog.Ensure()` adapter. |
| `Krypton.Toolkit` / `KryptonManager` | Facade for Toolkit strings and designer verbs. Existing load/save/discover/switch APIs stay. |

`Krypton.Translations` cannot reference `Krypton.Shared`. Engine throws use the local internal `ThrowHelper` in that assembly. Pack `Krypton.Translations.dll` with `Krypton.Translations.Package.targets` and `_KryptonPackageLibFolder`. Do not publish it as its own NuGet package. Framework packs also bundle `System.Text.Json` and its dependencies.

### Catalog identifiers

| Catalog | Owner | Legacy basename |
| ------- | ----- | --------------- |
| `Krypton.Toolkit` | `KryptonManager.Strings` | `ToolkitTranslations` |
| `Krypton.Docking` | `DockingTranslationCatalog.Strings` | `DockingTranslations` |
| `Krypton.Workspace` | `WorkspaceTranslationCatalog.Strings` | `WorkspaceTranslations` |
| `Krypton.Navigator` | `NavigatorTranslationCatalog.Strings` | `NavigatorTranslations` |
| `Krypton.Ribbon` | Toolkit `GeneralRibbonStrings` | `RibbonChromeTranslations` |
| `Krypton.Navigator.Utilities` | Toolkit `NavigatorFormIntegrationStrings` | `NavigatorUtilitiesTranslations` |
| `Krypton.Toolkit.Utilities` | Utilities component strings | `UtilitiesTranslations` |
| `Krypton.CustomStrings` | Application custom strings | `CustomTranslations` |
| `Krypton.Dialogs` | Dialogs strings | `DialogsTranslations` |
| `Krypton.Drawing` | Screen colour picker strings | `DrawingTranslations` |
| `Krypton.Gauges` | Gauge default chrome | `GaugesTranslations` |
| `Krypton.Graphs` | Graph label formats | `GraphsTranslations` |
| `Krypton.Resources` | Outlook grid strings | `ResourcesTranslations` |

Toolkit-hosted strings such as `GeneralRibbonStrings` and `NavigatorFormIntegrationStrings` stay on `KryptonManager.Strings`. Sibling catalogs adapt those objects; they do not move the types.

No catalog: JumpList, UpdateHelper, Charting (caller text only), Themes (display names), Design assemblies, `Krypton.Standard.Toolkit`.

### When adding or changing localisable strings

1. Put the English default on the **owning library’s** strings type. New files go under that project’s `Translations\` folder. Follow the neighbouring `*Strings` / `*TranslationCatalog` layout.
2. If the library already has a catalog, add the property (or nested strings object) and include it in `Reset`. Call `Ensure()` on the path that reads the string.
3. If the library has no catalog yet, add one:
   - `ProjectReference` `Krypton.Translations` with `PrivateAssets=all`.
   - Catalog id is the assembly name (`Krypton.Docking`).
   - Prefer `TranslationCatalogBootstrap.EnsureObjectGraphCatalog` over an existing strings object. Use `EnsureDictionaryCatalog` only when there is no strings type.
   - Pass a legacy basename (`DockingTranslations`) and the strings `Reset` method.
   - Register on first use. Do not load unrelated catalogs, Themes, or scan every assembly at startup.
4. Read chrome through the catalog strings object. Per-instance values such as Navigator page `Text`, Gauge `Caption` / `Units`, and Graph instance labels stay control data. Catalogs cover library defaults only.
5. Keep existing Toolkit / Ribbon / custom-strings import and export. New generic files (`TranslationCatalog` XML, `catalogId` JSON) are additional. Schemas: `Documents/Assets/TranslationCatalog.xsd`, `Documents/Assets/TranslationCatalog.schema.json`.
6. Catalog culture changes must not change `CurrentCulture` or `CurrentUICulture`. `KryptonManager.TrySwitchTranslationsCulture` keeps today’s UI-culture behaviour.
7. Designer load/save/culture must swallow missing or invalid files. Toolkit designer verbs call `KryptonManager` facade methods because Toolkit uses `PrivateAssets=all` on Translations.
8. Extend NUnit coverage (`Krypton.Translations.Tests`, `LibraryTranslationCatalogTests`, or the owning library fixture) and append the TestForm catalogs demo when the new strings are user-visible.

File layouts: hierarchical `Translations/{id}/{culture}.xml|json` and flat `{id}.{culture}.xml|json`. Culture fallback is exact, parent, catalog default, application fallback, then built-in defaults, per key. Auto-discovery failures are swallowed.

### Validation

- TestForm: **Library Translation Catalogs (#4996)**
- NUnit: `Source/Unit Tests/Shared/Krypton.Translations.Tests`, `LibraryTranslationCatalogTests`
- After pack, Toolkit and Standard.Toolkit nupkgs contain `Krypton.Translations.dll` in each `lib\{tfm}\` folder. The Translations assembly must not reference WinForms.

### Do not

- Hardcode new library-owned user-visible chrome that a catalog cannot override.
- Add a second XML/JSON persistence stack beside `Krypton.Translations`.
- Move Toolkit-hosted strings into another assembly (that would break `KryptonManager.Strings.*`).
- Change a catalog culture and also set `CurrentCulture` / `CurrentUICulture`, except through the existing `KryptonManager.TrySwitchTranslationsCulture` path.
- Register Toolkit catalog auto-discovery in a way that replaces `ToolkitTranslations.*` discovery.
- Treat Gauges / Graphs instance captions or Navigator page text as a process-wide catalog.
- Invent catalogs for JumpList, UpdateHelper, Charting, Themes, or Design.
- Add `UseWindowsForms=true` or a WinForms reference to `Krypton.Translations`.
- Call catalog discovery from the `KryptonManager` static constructor, or load Themes while resolving strings.

## WinForms Designer Extensibility SDK

Issue [#593](https://github.com/Krypton-Suite/Standard-Toolkit/issues/593). Modern Windows TFMs (`net8.0-windows` and later) load designers out-of-process via the WinForms Designer Extensibility SDK. .NET Framework still uses in-process designers inside the runtime assemblies.

| Layer | TFMs | Role |
| ------- | ------ | ------ |
| Runtime (`Krypton.Toolkit`, Ribbon, Navigator, …) | net4x + modern Windows | Controls. **No** `Microsoft.WinForms.Designer.SDK` package reference. |
| `Krypton.*.Design` (Server) | modern Windows only | Dual-compiled designers / action lists / glyphs. SDK version is only `KryptonWinFormsDesignerSdkVersion` in `Source/Krypton Components/Directory.Build.props` (currently **1.6.0**). |
| `Krypton.Toolkit.Design.Client` | **net472 only** | VS-hosted editors (image / folder). |
| `Krypton.Toolkit.Design.Protocol` | Directory.Build.props TFMs, always including `net472` | Shared DTOs and editor/endpoint name constants. `Design.Client` is net472-only; lite/stable graphs omit `net472` unless `TFMs=all`, so this project must still offer it or Pack restore fails NU1201. |

### When adding a designer (or `[Designer]` / `[Editor]` on a control)

1. Dual-compile the designer `.cs` into the matching `Krypton.*.Design` project (same sources as Framework). Do **not** clone the catalogue into a `*.Server` tree or add a second copy of the designer.
2. On the control, use `[Designer("Type, " + KryptonWinFormsDesignerSdk.AssemblyName)]` — `Krypton.Toolkit` (or the sibling runtime) on NETFRAMEWORK, `Krypton.*.Design` otherwise. Image/folder editors use `KryptonWinFormsDesignerSdk.ImageEditor` / `FolderNameEditor` / `InitialDirectoryEditor` (must stay in sync with `KryptonDesignerEditorNames`). Do **not** use `typeof(SomeDesigner)` on modern TFMs.
3. New designers stay **internal**. `InternalsVisibleTo` (Krypton SNK) already covers Design assemblies.
4. Modern TFMs `Compile Remove` designer sources from the runtime csproj (already patterned in Toolkit / Ribbon / Navigator / Workspace). Keep that exclude when adding files under `Designers\`.
5. Server MEF type routing is the linked `KryptonDesignerTypeRoutingProvider.cs` (registers `ComponentDesigner` by name and full name). Do not hand-maintain a type catalogue.
6. Design.Server assemblies are `[assembly: CLSCompliant(false)]` (SDK bases are not CLS-compliant). Do not “fix” CS3009 by making runtime types non-compliant.
7. Keep designer code inside the C# 7.3 ceiling (**Public API → Compatibility**). SDK forks stay behind `#if KRYPTON_WINFORMS_DESIGNER_SDK` / `KryptonDesignerSdkCompat`.
8. Set `KryptonWinFormsDesignerSdkDesignAssembly` on the runtime csproj that packs the Server DLL (Toolkit, Ribbon, Navigator, Workspace). Utilities Design assemblies are packed by `Krypton.Standard.Toolkit` only (`IsPackable=false` on Utilities). There is no `Krypton.Docking.Design` or `Krypton.Themes.Design`.

### Pack layout

Microsoft convention: `lib\{tfm}\Design\WinForms\Server\` (Server + Protocol) and `lib\{tfm}\Design\WinForms\` (Client + Protocol). `{tfm}` must be `_KryptonPackageLibFolder` (`netX.0-windows7.0`), defined in `Directory.Build.targets`. Packing as `netX.0-windows` raises NU5128 and puts Design assemblies where Visual Studio will not load them.

`Krypton.WinFormsDesignerSdk.Package.targets` (imported by Toolkit / Ribbon / Navigator / Workspace) and `Krypton.Standard.Toolkit`’s `AddReferencedAssembliesToPackage` both copy with `Exists()`. Orchestrated pack runs `KryptonBuildDesign` first; skipping it silently omits Design/WinForms from nupkgs.

`Krypton.Standard.Toolkit` must also pack `Krypton.Themes.dll` (and `.xml` / `.pdb`) into `lib\{tfm}\` next to the other suite binaries.

### Validation

- After packing, `Scripts/CI/Test-KryptonDesignerSdkInPackages.ps1` — modern lib folders contain Design/WinForms assemblies and must **not** contain `Microsoft.WinForms.Designer.SDK.dll`.
- TestForm `WinFormsDesignerSdkDemo` is a **runtime** host. `ProjectReference` does not populate `designer.deps.json`; OOP designer checks need a packed nupkg (local feed or CI).

### Do not

- Add `Microsoft.WinForms.Designer.SDK` to a runtime csproj, or a runtime → Design `ProjectReference` (cycle).
- Bump `KryptonWinFormsDesignerSdkVersion` to a preview (for example 1.13.0-preview) unless a required API is missing from 1.6.0.
- Put `*.Design.dll` in the `lib\{tfm}\` root. VS loads them only from `Design\WinForms\` and `Design\WinForms\Server\`.
- Pack extra files with `PackagePath=lib\$(TargetFramework)\` on `netX.0-windows` (use `_KryptonPackageLibFolder`).
- Alias `Microsoft.DotNet.DesignTools.Designers.SnapLine` — that type does not exist in SDK 1.6. Custom `SnapLines` stay Framework-only until an SDK bump provides the API.
- Add Client `Microsoft.DotNet.DesignTools.TypeRouting` on net472 (SDK 1.6 Client does not have it). Keep assembly-qualified `[Editor]` strings.
- Treat TestForm `ProjectReference` as proof that OOP designers load in Visual Studio.

## Built-in Palettes (Theme Catalog)

When adding a new **builtin** palette (not a custom XML/`KryptonCustomPaletteBase` theme), follow this checklist. Prefer **extra** placement in `Krypton.Themes` unless the user explicitly asks for a **core** Toolkit palette. Full walkthrough: `Documents/Development/KryptonThemesCatalog.md`.

### Placement

| Kind | Assembly | Register in | `KryptonManager.Palette*` return type |
| ------ | ---------- | ------------- | ---------------------------------------- |
| **Extra** (default) | `Krypton.Themes` | `KryptonExtendedThemeProvider` | `PaletteBase` via `GetPaletteForMode` |
| **Core** (explicit only) | `Krypton.Toolkit` | `KryptonCoreThemeProvider` | Concrete typed property + lazy field |

**Core today (do not expand casually):** Professional System / Office 2003; Office 2007 / 2010 / Microsoft 365 **Blue, Silver, Black**; Sparkle **Blue, Orange, Purple**.

Concrete palette types always use namespace `Krypton.Toolkit`, even when the file lives in `Krypton.Themes`.

### Required steps (every new builtin)

1. **`PaletteMode`** — Add the enum member in `Palette Base/PaletteMode.cs`. Keep **the same order** as `PaletteModeStrings.SupportedThemes`. **`Custom` must remain last.**
2. **`PaletteModeStrings`** — Add display-name constant, property, `SupportedThemes` dictionary entry, and `Reset` / equality helpers so enum ↔ string stay in sync.
3. **Palette class** — Implement `PaletteXxx` reusing an existing base/renderer (Office, Sparkle, Material, Visual Studio, …). Match surrounding file layout under `Palette Builtin\…`. New files: current Standard Toolkit BSD header only (current-year range; see **Coding Style & Naming Conventions**); UTF-8 with BOM; CRLF.
4. **Catalog registration**
   - Extra: add `Extra(PaletteMode.…, KryptonThemeFamilies.…, KryptonThemeChromeKind.…, typeof(PaletteXxx), () => new PaletteXxx())` in `Krypton.Themes\KryptonExtendedThemeProvider.cs`. Pass `KryptonThemeShieldIconStyle` only when it is not `KryptonThemeChrome.DefaultShieldIconStyle(chrome)`. Add a `KryptonThemeFamilies` constant when introducing a new family key.
   - Core: add `Core(…)` in `KryptonCoreThemeProvider` with family and chrome kind. `KryptonThemeCatalog.CorePaletteCount` reflects registered core descriptors (expected 14 today).
5. **`KryptonManager` accessor**
   - Extra: do **not** add a `Palette*` singleton unless a consumer still needs a named property. Use `GetPaletteForMode`. Existing extra accessors stay `PaletteBase`.
   - Core: typed property with a private static lazy field (same pattern as `PaletteSparkleBlue`).
   - Do **not** add `PaletteMode` arms to toolbar or shield switches; those read `KryptonThemeChromeKind` / `KryptonThemeShieldIconStyle` from the descriptor.
6. **Converters** — `PaletteModeConverter` picks up `SupportedThemes` automatically. For **core** types only, also map the type in `PaletteClassTypeConverter`’s core dictionary. Extras resolve via `KryptonThemeCatalog.TryGetMode`.
7. **Resources** — Add/update palette schema or image resources only when the palette needs them (follow neighbouring Official/Extra themes).
8. **Validation** — Exercise via theme combo / `ThemeCatalogDemo` (TestForm). After Themes is loaded, `KryptonThemeCatalog.GetUnimplementedBuiltinModes()` must not include the new mode. Prefer extending `Scripts/UnitTests/UnitTest-ThemeCatalog.ps1` when the change is structural.
9. **Docs / release** — Changelog entry; update `Documents/Development/KryptonThemesCatalog.md` if architecture or placement rules change; PR description under `Documents/PR/`.

### Do not

- Add a Toolkit → Themes project reference or type-forward extras from Toolkit.
- Leave `PaletteMode` / `SupportedThemes` order mismatched, or insert values after `Custom`.
- Put new optional themes in Toolkit “for convenience” (keeps the core package large).
- Forget family keys used by `KryptonThemeAvailability.SetFamilyEnabled` (use `extraOnly: true` when hiding Sparkle extras must not hide core Sparkle Blue/Orange/Purple).
- Assume a missing extra palette throws at runtime — it falls back to Microsoft 365 Blue (`KryptonThemeCatalog.MissingThemeFallback`).
- Infer family or chrome from the enum name in `KryptonExtendedThemeProvider` — pass them explicitly.
- Add new `PaletteMode` values after `Custom`, or invent a second theme-id system without a dedicated design (string ids on `Custom` are a future feature, not a shortcut).

### Third-party / sample providers

Extra assemblies can advertise `[assembly: KryptonThemeProvider(typeof(…))]`. They cannot invent new `PaletteMode` values without a Toolkit change; they may only implement modes not already registered. Pass family and `KryptonThemeChromeKind` on the descriptor (the five-argument constructor guesses both). Sample: `Source/TestHarnesses/ThemeProviderSample`.

## Editing Philosophy

- Make the smallest change that correctly solves the task.
- Keep code clean, simple, and maintainable.
- Preserve existing formatting and coding style.
- Do not refactor unrelated code.
- Do not rename identifiers unless requested.
- When adding or changing public/protected API, include scoped documentation per **Code Documentation Guidelines**; do not turn a feature or bug fix into a repo-wide documentation pass unless asked.
- Keep accompanying artefacts (changelog, developer guide, PR description, TestForm demo, UI screenshots / GIFs, build log screenshot) consistent with the implementation; do not leave placeholder text from templates.

## Public API

### Compatibility

- New code must remain compatible with `net472`.
- Do not use language features newer than C# 7.3 unless the project already conditionally supports them.

### Stability

- Preserve binary compatibility unless explicitly instructed otherwise.
- Avoid changing public or protected member signatures unless explicitly requested.
- Do not rename public types or namespaces.
- Preserve designer serialization compatibility (see **Designer Serialization Defaults**).

### Designer Serialization Defaults

A freshly constructed Toolbox control must look untouched in the Visual Studio property grid. This covers every public parameterless Toolbox component in Toolkit, Ribbon, Navigator, Workspace, Docking, and Utilities (issues [#4325](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4325) and [#4559](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4559)).

The grid has two signals:

- Nested objects that inherit `Storage` show **Modified** when `IsDefault` is false (`Storage.ToString()` is empty when `IsDefault` is true).
- A leaf property is bold when `ShouldSerialize*` returns true, or when the live value differs from a `[DefaultValue]` whose `Value` is non-null.

When a constructor (or a helper it calls) writes a real value that is that type’s factory default — combo `TextH = Near`, progress-bar green `Color1`, scrollbar border colours, stock images, `EnableToolTips = true` on `KryptonToolTip`, a navigator bar default, a dockable workspace compact-flag mask, and similar — record it as the designer default. Assigning inherit/empty/`DefaultValue` sentinels and then overwriting them in the constructor leaves the row bold unless `IsDefault` / `ShouldSerialize` / `Reset` use that factory value.

The designer prefers `[DefaultValue]` over `ShouldSerialize*` when the attribute’s `Value` is non-null. A `ShouldSerialize*` method on the same property is then ignored. `[DefaultValue(null)]` does not count as a match for a non-null value, so a menu or image created in the constructor still serializes until the attribute is removed and `ShouldSerialize*` compares against that factory instance.

#### How

Prefer the existing factory helpers on the shared palette/values types rather than inventing a second system:

| Situation | Pattern (already on the type) |
| ----------- | ------------------------------- |
| Palette back/border colour or style stamped in a ctor | `PaletteBack.SetFactoryColor1` / `SetFactoryColor2` / `SetFactoryColorStyle` / `SetFactoryColorAlign` / `SetFactoryColorAngle` / `SetFactoryImageAlign`; `PaletteBorder.SetFactoryColor1` / `SetFactoryDraw` / `SetFactoryDrawBorders` / `SetFactoryGraphicsHint` |
| Content text alignment, font, trim, multiline, adjacent gap | `PaletteContentText.SetDefaultTextH` / `SetDefaultTextV` / `SetDefaultFont` / `SetDefaultTrim` / `SetDefaultMultiLine` / `SetDefaultMultiLineH`; `PaletteContent.SetDefaultAdjacentGap`; `PaletteInputControlContentStates.SetDefaultTextH` |
| Label/button text or image that is not `"Label"` / `null` | `LabelValues` ctor default-text argument or `SetFactoryText`; `ButtonValues.SetFactoryText` / `SetFactoryImage`; color-button stock image: `ResetImage()` (resource getters return a new `Bitmap` each time — do not compare a captured static instance) |
| Theme colours copied into element storage at construct time | `PaletteElementColor.CaptureFactoryDefaults()` after `PopulateFromBase`, or skip `PopulateFromBase` in the constructor and inherit |
| Empty colour whose factory really is `Color.Empty` | `[KryptonDefaultColor]` (stores a real empty colour). `[DefaultValue(typeof(Color), "Empty")]` stores null and the designer then serializes every empty colour |
| Non-empty factory colour (`Green`, scrollbar blue, `WhiteSmoke`, a transparent ribbon gradient) | Remove `[KryptonDefaultColor]` / `[DefaultValue]` from that property and `ShouldSerialize*` against the factory field. Those attributes force a comparison with `Color.Empty` |
| Optional image, font, or command whose factory really is null | `ShouldSerializeX() => _x != null` and `ResetX()` assigns null (notification-bar images and commands) |
| Constructor builds a non-null factory (context menu, `"Root"`, `"Update now"`, drop-down width) | Remember that instance or value and `ShouldSerialize*` only when the property differs from it. A derived constructor that stamps a different width, flag, or `true` must update the same factory (`SetFactory…` / `Capture…`), because a base `[DefaultValue]` keeps winning |
| Inherited pulsing-border getters vs `[DefaultValue]` | Public `ShouldSerialize*` that tests a local override only (`InputPulsingBorderValues`) |
| `decimal` property | `[DefaultValue(typeof(decimal), "1")]`. `[DefaultValue(1.0d)]` stores a `double`, so `1m` always serializes |
| Initial theme list follows the global palette | Keep `DefaultPalette` at `Global`. Selecting the current global theme in the constructor must not store that mode as a local default |

`ShouldSerializeXxx` / `ResetXxx` must use the **property name** (`MaximumBadgeValue`, not `MaxBadgeValue`). `[DefaultValue]` must match the runtime type (`Color?` needs `[DefaultValue(null)]` and a public `ShouldSerialize`; `[DefaultValue(typeof(Color), "Empty")]` does not match `Color?`). A leaf with neither a parsing `[DefaultValue]` nor `ShouldSerialize*` is bold on a fresh drop. `IsDefault` on `Storage` subclasses must be a real getter (`=> …`); `public override bool IsDefault { get; }` defaults to **false** and always shows **Modified**. Parent `IsDefault` is true only when every child `ShouldSerialize*` is false and every child `IsDefault` is true.

#### Validate

After adding or changing a Toolbox `Component`, a `Storage` subclass, or constructor palette/values stamping, run the NUnit fixture:

```powershell
dotnet test ".\Source\Unit Tests\Core\Krypton.Toolkit.Tests\Krypton.Toolkit.Tests.csproj" -c Debug -f net472 --filter "FullyQualifiedName~DesignerSerializationDefaultsTests"
```

`DesignerSerializationDefaultsTests` fails when **any** instantiated toolbox component has a Content node with `IsDefault == false`. There is no core-control whitelist. Focused checks also cover easy factory mistakes: ribbon empty back colours, progress-bar green, scrollbar border colour, menu-bar background, and a fresh notification bar that becomes **Modified** only after an edit. Leaf noise (`DataBindings`, `Owner`, `Capacity`, and the rest of `SkipLeaf`) is skipped. Do not add `Font`, `Orientation`, or `RowMargin` to that list to hide a real Krypton property.

`Scripts/UnitTests/UnitTest-DesignerSerializationDefaults.ps1` is the retained manual audit against `Bin\`. Its marker is `exclude`. GitHub Actions runs the NUnit fixture on pull requests and pushes that touch toolbox source: `.github/workflows/designer-serialization-defaults.yml`.

WinForms base properties whose `[DefaultValue]` lives on `System.Windows.Forms` (tool-strip font, panel orientation, image lists, dialog icons) can stay bold when a Krypton constructor sets a different value. Do not shadow the public property to silence them. Fix Krypton-owned properties with the factory helpers above.

#### Do not

- Assign constructor factory values (`Color1 = Color.Green`, `TextH = Near`, `PopulateFromBase` in a ctor) and leave `IsDefault` comparing to Inherit/Empty/`"Label"`.
- Leave `[DefaultValue]` or `[KryptonDefaultColor]` on a property whose constructor factory is a different non-empty value and expect `ShouldSerialize*` to win.
- Comment out `[DefaultValue]` on a leaf that has no `ShouldSerialize*`.
- Poke private palette fields to bypass `ShouldSerialize` (for example `_shortTextH = Near` on combo content).
- Change `Color?` to `Color` (or other public signatures) to make `[DefaultValue]` line up.
- Implement `Storage.IsDefault` as an auto-property.
- Mass-edit `*.Designer.cs` lines such as `DropDownArrowColor = Color.Empty`; fixing serialization is enough — old lines load as unset and drop on the next designer save.

## Performance

Correctness, `net472` compatibility, binary compatibility, designer serialization, and readable code stay in force (**Editing Philosophy**, **Public API**). A faster path that changes colours, skips disposal, or breaks a public contract is not an improvement. Do not start a repo-wide performance rewrite unless asked. Optimize the path you are already changing.

- Avoid unnecessary allocations in paint paths.
- Avoid creating disposable GDI objects inside tight rendering loops.
- Reuse existing rendering infrastructure whenever possible.

### Startup (time to first form)

Touching `KryptonManager` runs static field initializers before the static constructor, including `CurrentGlobalPalette`. That path runs before the first form. Keep it on the core palette.

`KryptonManager.AutoDiscoverThemes` stays on by default. That is the auto-discovery feature for extra themes. It does not run while the default palette is created. Core palettes (Professional, Sparkle Blue/Orange/Purple, Office 2007/2010/Microsoft 365 Blue, Silver, and Black) must be creatable without loading `Krypton.Themes.dll`. The first `Application.Idle` calls `DiscoverThemes` once the UI thread is free, unless auto-discovery is off or the caller is the designer. An extra `PaletteMode`, a theme list, or the `PaletteMode` drop-down still calls `DiscoverThemes` immediately if idle has not run. Do not call it from the `KryptonManager` static constructor, and do not `Assembly.Load` or scan `AppDomain` assemblies while creating the default palette.

- Caption glyphs the first form paints may be created with the palette. Context-menu, toolbar, and other strips wait until a caller asks (`??=` on a cached field, not a `static readonly` initializer).
- Resource getters such as `Office2019ToolbarImageResources` return a new `Bitmap` on every get. Do not call them from static field initializers unless that image is needed before the first paint.
- Do not walk types, call `RunClassConstructor`, or use reflection on every colour or paint lookup. Cache the result and drop the cache when the value can change (`SetArrayColor`).

### Paint, layout, and input

These run per control, per state, per frame.

- Do not allocate per call: no LINQ, no string concatenation, no `new List` or event-args object that can be reused, and no closure allocated only to pass a resource getter. A cached field or a direct property is enough.
- Do not create `Pen`, `Brush`, `Font`, `GraphicsPath`, or `Bitmap` inside a loop. Reuse the renderer and palette objects that already exist. Dispose what you create. Do not dispose a static or shared image.
- Theme switches and system-colour changes must still refresh. A cache that ignores `UserPreferenceChanged` or a palette paint event is a bug.

### Measure, then change

When startup or a hot path is the task, time it before and after. Reuse `Scripts/UnitTests/UnitTest-StartupTiming.ps1` for time-to-first-form (`UnitTest-CI: exclude`). Record the numbers in the local PR description. Do not claim a speedup without a before/after on the same machine.

### Do not

- Trade a public behaviour change, a broken designer default, or a leaked GDI object for a smaller diff or a guessed speedup.
- Turn auto-discovery off, or load every extra theme before the first form is shown. Discovery runs on the first UI idle, or sooner when an extra theme or a theme list asks.
- Micro-optimize cold code, one-off dialogs, or designer-only paths.
- Mass-edit palette files to lazy-load images that are not on the path being changed.
- Cache a lookup without an invalidation point.
- Block startup on work that only an extra theme, a toolbar, or a menu needs.

## Build, Test, and Development Commands

- Script/CI builds use phased orchestration (`Scripts/Build/Krypton.Orchestration.targets`) with `msbuild /m` for parallel TFMs; do not build all `Krypton.*` projects in one parallel batch (shared `Bin/<Configuration>/<tfm>/` outputs).
- Required full-suite IDE build (Debug): open `.\Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.slnx` in Visual Studio 2022 or Visual Studio 2026 and run **Build > Build Solution** (`Ctrl+Shift+B`). A CLI build is supplemental and does not satisfy the IDE validation requirement.
- Optional command-line build for additional diagnostics:
  - `dotnet build ".\Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.slnx" -c Debug`
- Run sample app:
  - `dotnet run --project ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug`
- Build script entry points, only when explicitly instructed:
  - `.\run.cmd` launches the interactive menu and lets you choose `Scripts\VS2022` or `Scripts\Current` (VS 2026). **Run unit tests** runs the NUnit suite (`Krypton.UnitTests.slnx`, Debug, `net472`, including category filters) and, after a TestForm build, `Scripts\UnitTests\Invoke-AllUnitTests.ps1 -Strict`.
  - Direct VS2022 presets: `.\Scripts\VS2022\build-stable.cmd`, `.\Scripts\VS2022\build-canary.cmd`, `.\Scripts\VS2022\build-nightly.cmd`, `.\Scripts\VS2022\build-release-candidate.cmd`.
  - Direct VS2026 presets: `.\Scripts\Current\build-stable.cmd`, `.\Scripts\Current\build-canary.cmd`, `.\Scripts\Current\build-nightly.cmd`, `.\Scripts\Current\build-release-candidate.cmd`.
  - Build scripts locate MSBuild via `Scripts\Common\find-msbuild.cmd` (`vswhere.exe`, then standard install paths). Profiles: `2019`, `2022`, `current` (newest VS major 18+), or a pinned major (`18`, `19`, …). `Scripts\Current\` uses `current`. Override with `MSBUILDPATH` or `MSBUILD_PATH` pointing at `MSBuild\Current\Bin`.
- Outputs land under `Bin\<Configuration>\<TargetFramework>\` by default; with `UseArtifactsOutput=true`, outputs land under `artifacts\bin\<Configuration>\<TargetFramework>\`.
- Target frameworks are selected by MSBuild properties. VS2019/full MSBuild builds only .NET Framework 4.x TFMs; VS2022/full MSBuild excludes `net10.0-windows` and `net11.0-windows`; VS2026/full MSBuild excludes `net11.0-windows` unless explicitly enabled; CI or SDK-based builds can include `net472`, `net48`, `net481`, `net8.0-windows`, `net9.0-windows`, `net10.0-windows`, and `net11.0-windows` when the required SDKs are installed.
- Extra `TfmSpecificPackageFile` items must use `_KryptonPackageLibFolder` (`netX.0-windows7.0`), not `$(TargetFramework)` (NU5128). Orchestrated pack builds Design projects (`KryptonBuildDesign`) before Pack; `Exists()` packing omits Design/WinForms if that target did not run (see **WinForms Designer Extensibility SDK**).
- New files must use only the current Standard Toolkit BSD header. Do not add the original ComponentFactory BSD header unless the file is derived from original ComponentFactory source. Year range: see **Coding Style & Naming Conventions**.

## Generated .resx path length

`GenerateResource` writes each WinForms `.resx` to:

`$(MSBuildProjectDirectory)\obj\$(Configuration)\$(TargetFramework)\$(ManifestResourceName).resources`

The default manifest name is `$(RootNamespace)` plus the project-relative folder (`\` becomes `.`; spaces and other non-identifier characters become `_`) plus the file name. The full path must be under 260 characters. `MSB3554` / `MSB3560` are that limit (the message also cites a 248-character directory limit). The longest TFM folder in this repo is `net11.0-windows`. Enabling long paths does not remove this check for new resources (issue [#4636](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4636)).

Before adding a `.resx` under a deep folder, measure that path for `obj\Debug\net11.0-windows` on a checkout at least as long as `Z:\Development\Krypton\Standard-Toolkit`. When the path is 260 characters or more:

- Keep the class name and the source file name.
- Set `ManifestResourceName` to `$(RootNamespace).%(Filename)` (no `.resources` suffix). `GenerateResource` appends `.resources` to the `obj` file name.
- Set `LogicalName` to `$(RootNamespace).%(Filename).resources`. That is the name embedded in the assembly.
- Do this only when the type's namespace is `RootNamespace` and the file name matches the class name. Toast forms in `Krypton.Toolkit.Utilities.csproj` (`Components\Krypton Toast\Controls Visuals\**\*.resx`) are the pattern.
- Leave a strongly typed `.resx` on its path-derived name when the generated designer looks that name up. `ToastImageResources` uses `Krypton.Toolkit.Utilities.Components.Krypton_Toast.Resources.ToastImageResources`.

Do not rename a public type to get under the limit.

## Coding Style & Naming Conventions

- Line endings/encoding: CRLF, UTF-8 with BOM
- Always verify and fix UTF-8 BOM on files you create or edit. Source and text files in this repo use UTF-8 **with** BOM; if a tool or edit strips the BOM (or writes UTF-8 without BOM), restore it before finishing. Prefer fixing encoding on files already in scope; do not expand into a repo-wide BOM pass unless asked. In PowerShell, rewrite with BOM when needed, e.g. `$utf8Bom = New-Object System.Text.UTF8Encoding $true; [System.IO.File]::WriteAllText($path, $content, $utf8Bom)`.
- Follow `Source/.editorconfig` and project analyzers (`EnableNETAnalyzers=true`)
- Indentation: 4 spaces; line endings: CRLF
- Projects use `global using` like in GlobalDeclarations.cs, do not add new usings in other files
- Before adding new variables check for existing ones
- No variable aliasing
- New files must use only the current Standard Toolkit BSD header. Do not add the original ComponentFactory BSD header unless the file is derived from original ComponentFactory source. For a **new** file, the `Modifications by Peter Wagner` year range is the current calendar year on both sides (for example `2027 - 2027`). Do not copy a neighbour’s start year (`2026 - 2027` is wrong for a file created in 2027). When editing an **existing** file, keep that file’s start year; do not rewrite `2017`, `2026`, or any other original start year.

## C# Rules

- Preserve the existing nullable reference type annotations and context (`<Nullable>enable</Nullable>` is set at project level).
- Do not enable or disable nullable in individual files unless requested.
- **ThrowHelper (required for BCL throws):** For new and changed code, throw framework exceptions only through `Krypton.Interop.ThrowHelper` (`Source/Krypton Components/Core/Krypton.Interop/General/ThrowHelper.cs`). Prefer `ThrowIfNull` / `ThrowIfNullOrWhiteSpace` for guards, `value ?? ThrowHelper.ThrowArgumentNullException(value)` (or the generic `<T>` overloads) in expression contexts, and the matching `ThrowArgumentException` / `ThrowArgumentOutOfRangeException` / `ThrowInvalidOperationException` / `ThrowNotSupportedException` / `ThrowNotImplementedException` / `ThrowObjectDisposedException` / `ThrowInvalidCastException` / `ThrowWin32Exception` / `ThrowNullReferenceException` helpers when that is the contract. Do **not** write bare `throw new ArgumentNullException(...)`, `throw new ArgumentException(...)`, `throw new ArgumentOutOfRangeException(...)`, `throw new InvalidOperationException(...)`, and the other BCL types `ThrowHelper` already covers. `ThrowHelper` is `internal` in Interop and visible to sibling assemblies via `InternalsVisibleTo`; do not duplicate it, and do not add `ThrowHelper` APIs for product/domain exception types (for example `KryptonUpdateException`) into Interop. Domain or feature exceptions stay as typed `throw new …` (or a **local** cold-path helper next to that feature when the call sites are many). Apply to new and changed throw sites; do not mass-convert unrelated legacy `throw new` in files outside the task unless asked.
- No unneeded `try/catch` blocks if there's no catch handling
- Idioms: use null-propagation and object/collection initializers where consistent
- Prefer [switch expressions](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression) for simple value/type dispatch that only returns (or assigns) a value. Keep `switch` statements for complex control flow, multiple statements per arm, or side effects. Prefer a discard arm (`_ => ...`) when exhaustiveness matters. Use only pattern forms already common in this codebase (constant, type, discard, simple property/`when` guards as elsewhere); do not introduce newer pattern syntax that would fight **Public API → Compatibility**. Apply to new and changed code; do not mass-convert unrelated existing code unless asked.
- Prefer the conditional (ternary) operator (`condition ? whenTrue : whenFalse`) for simple value selection in place of an `if`/`else` that only assigns or returns. Keep `if`/`else` when either branch has multiple statements, side effects beyond the assigned value, or when nesting ternaries would hurt readability (prefer a local, `if`/`else`, or a [switch expression](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression) instead of deep nesting). Apply to new and changed code; do not mass-convert unrelated existing code unless asked.
- Prefer [expression-bodied members](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/statements-expressions-operators/expression-bodied-members) (`member => expression;`) when the body is a single expression — methods, properties/`get`/`set`, constructors, finalizers, and indexers. Stay within the C# 7.3 ceiling in **Public API → Compatibility** (do not pull in newer syntax from examples such as primary constructors, `required`, or collection expressions). Keep a block body when the member needs multiple statements, local variables, early returns with nontrivial branching, or when expression form would hurt readability. Apply this to new and changed members; do not mass-convert unrelated existing code unless asked.
- WinForms: `UseWindowsForms=true`; prefer designer-friendly patterns and keep partial classes tidy
- New WinForms forms, controls, and components should follow the standard Visual Studio partial-class pattern with separate `.cs`, `.Designer.cs`, and `.resx` files where appropriate. Prefer designer-backed types over single-file implementations unless explicitly requested otherwise.
- Do not place designer-generated initialization code in the main source file. Keep UI initialization in `InitializeComponent()` within the corresponding `.Designer.cs` file.
- WinForms designer: keep object declarations at file bottom; initialize in `*.Designer.cs` `InitializeComponent()`
- Do not manually edit generated `*.Designer.cs` files unless the task specifically requires it.
- Toolbox controls and `Storage` nested objects: a parameterless construct must not show **Modified** storage or bold Krypton-owned properties in the property grid (see **Designer Serialization Defaults**).
- Constraint: do not use `yield return` inside `catch` blocks

## Code Documentation Guidelines

Prefer **scoped meticulous documentation**: thorough XML and maintainer notes on the public/protected surface and on non-obvious implementation, without narrating boilerplate or rewriting unrelated files.

When asked to review or document code — or when adding/changing public API — document to this standard for the types and members in scope. Do not expand into large blocks of unchanged legacy code unrelated to the task (see **Editing Philosophy**).

### What to document

- **Public and protected API** — full `///` XML on types and members you add or change: `<summary>`, and `<param>` / `<returns>` / `<exception>` / `<remarks>` when they add real information (behavior, constraints, nullability contracts, thread affinity, designer impact). Prefer `<see cref="..."/>` and `<c>...</c>` for related types and values.
- **Class-level summaries** for every non-trivial type in scope, especially those in a larger model (composite trees, state machines, store/restore flows, drag hosts). Name sibling types and the role of the class in the hierarchy. Thin subclasses and adapters may use a one-line summary that points at the base or owning type.
- **Inline comments** at decision points for:
  - Multi-step algorithms (store-then-restore, orphan handling, greedy layout shrink)
  - Propagation (`PropogateAction`, `StartUpdate`/`EndUpdate`, reverse child iteration)
  - State machines and message-filter / focus edge cases
  - Drag-drop choreography (hidden float window reuse, target priority, placeholder pages)
  - XML persistence quirks (element order, attribute meaning, misnamed APIs, buffer length)
  - Geometry or ordering that is not obvious from property names (z-order, hot vs draw rects, remainder path parsing)
- **Brief region comments** above enum groups that act as a catalog for a subsystem (e.g. propagation actions).
- **Internal / private helpers** — document with `///` or a short `//` only when the name alone does not convey contracts, ordering requirements, or side effects.

### What not to document

- Obvious boilerplate (`// This constructor creates an instance of X`, `// Return the result`, restating parameter names or type names).
- Members whose existing XML already accurately describes intent; extend or correct rather than rewrite wholesale (see **Comment Style** and **Documentation Stability**).
- **Event Args**, **Resources**, **Designer** / **`.Designer.cs`**, and other thin property-bag or generated files unless logic is non-trivial (then document only that logic).
- Large blocks of unchanged legacy code unrelated to the task — do not “document the world” in a feature or bug PR unless the user explicitly requests a documentation pass.

### Comment Style

- Use `///` XML documentation for public and protected types and members.
- Use `//` comments for implementation notes, algorithms, and non-obvious decisions.
- Do not use C-style block comments (`/* ... */`) or banner comments (`/** ... */` / `/*** ... ***/`) for documentation unless matching existing surrounding code.
- Keep comments close to the code they describe.
- Prefer several short `//` comments over large comment blocks.
- Comments should explain *why* code exists or *why* an approach was chosen, not simply restate what the code does.
- Keep comments **clear and concise** — one or two sentences for inline notes; XML may be slightly longer when describing contracts or edge cases. Prefer plain language over jargon.
- Match surrounding voice (this codebase often uses short `//` notes inside `switch` arms and multi-step flows).
- For preservation, idempotence, and when to stop editing, follow **Documentation Stability**.

Prefer:

```csharp
// Restore orphaned pages before rebuilding the hierarchy.
// This ensures page references remain valid during layout reconstruction.
```

Avoid:

```csharp
/******************************************************************************
 * This method walks the docking tree and restores orphaned pages.
 ******************************************************************************/
```

And avoid restating the obvious (`// Increment the index.` before `index++;`). Prefer intent (`// Iterate in reverse because removing children invalidates forward indices.`).

### Documentation Stability

Documentation should be **deterministic** and converge toward a stable, maintainable state. Identical wording across every agent is not guaranteed; the objective is **substantively equivalent**, convergent documentation — stability over novelty.

For equivalent code, repeated documentation passes should produce the same or substantively equivalent documentation. Documentation passes should:

- Preserve accurate existing comments and XML documentation.
- Correct inaccurate or obsolete documentation.
- Improve incomplete documentation.
- Never reduce the accuracy or usefulness of existing documentation.
- Avoid stylistic rewrites when the existing documentation already satisfies these guidelines.

Documentation updates should be **idempotent**: running another documentation pass over already-compliant code should result in little or no change.

Do not rewrite documentation solely to change wording, sentence structure, or writing style. Only modify documentation when doing one or more of the following:

- Correcting inaccuracies
- Improving clarity where the existing text is unclear or ambiguous
- Documenting new behavior
- Removing obsolete information
- Completing missing contracts (`<param>`, `<returns>`, `<exception>`, nullability, threading, designer impact, and similar)

Preserve existing comments and XML documentation whenever they remain accurate and useful. Extend, clarify, or correct them surgically rather than replacing them wholesale. Remove or rewrite comments only when they are inaccurate, misleading, obsolete, or substantially incomplete — never rewrite solely for style. Historical and architectural notes in this codebase are often valuable; do not erase them casually.

When updating comments or XML documentation, ensure they remain consistent with the implementation after every change. Documentation is part of the code, not an afterthought. Remove or correct comments that are inaccurate, outdated, or misleading; do not leave documentation that contradicts the implementation.

Prefer improving existing documentation over inventing entirely new wording for the same facts.

Each documentation pass should converge toward a stable result. Once documentation satisfies these guidelines, future passes should make few or no changes unless the code changes.

Documentation is considered **complete** when it:

- Accurately describes current behavior
- Explains non-obvious design decisions
- Matches the implementation
- Follows repository conventions in this file
- Contains no redundant or contradictory information

Stop editing documentation that already meets this bar.

### Prioritization (large modules)

For substantial packages (e.g. `Krypton.Docking`) or an explicit documentation pass, work in this order:

1. Root orchestrator and base abstractions (manager, element base, definitions/enums).
2. Core implementation layers (space/edge/group elements, primary controls).
3. Specialized flows (auto-hidden slide, drag targets, persistence load/save).
4. Thin subclasses and adapters last — often a one-line class summary is enough.

Validate documentation-only changes with a targeted `dotnet build` of the affected project when practical.

## Feature Developer Documentation

When a **new feature** is completed (not bug fixes or refactors unless they introduce a substantial new capability), add a **comprehensive developer guide** under `Documents/Development/`.

### When to write

- New public APIs, components, designer support, build/packaging features, or user-facing subsystems.
- Skip for trivial fixes, comment-only changes, and internal refactors with no new surface area.

### What to include

Each guide should be **in-depth** and **maintainer-focused**, covering as applicable:

- **Overview** — problem solved, scope, and which package(s) own the feature.
- **Architecture** — key types, relationships, and data/control flow (diagrams welcome).
- **Public API** — classes, interfaces, enums, events, and extension points with signatures and behavior.
- **Usage** — minimal code or designer steps; common integration patterns.
- **Configuration / persistence** — settings, XML, flags, or MSBuild properties if relevant.
- **Edge cases** — threading, TFM differences, breaking changes, migration notes.
- **Validation** — how to exercise the feature in `TestForm` or a harness (link to the demo form registered in `StartScreen`), and in [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) (reuse `..\Standard-Toolkit-Demos` if present; clone into the parent only if missing).

### Single file vs multi-file guide

- Prefer **one Markdown file** for a cohesive subsystem (e.g. `KryptonThemesCatalog.md`, `Krypton-Docking-Developer-Guide.md`).
- When the feature is large (many formats, APIs, UI surfaces, and migration paths), **split** into a folder with an **index** `README.md` plus numbered or named chapters. Cross-link Previous / Index / Next at the top or bottom of each chapter.
- The index should list packages/owners, a document map, quick-start snippets when useful, and a source-file map so maintainers know what to update.
- Keep chapter titles stable; update the index table when adding or renaming chapters.
- Folder name: descriptive kebab title for the feature, e.g. `Documents/Development/Krypton-Some-Feature/`.

### TestForm demo

When the feature warrants user-visible validation, add or update a demo per **TestForm Demos** and reference it here. Also add a consumer example per **Standard-Toolkit-Demos** (reuse `..\Standard-Toolkit-Demos` if present; clone into the parent only if missing; **append** if an example already exists — do not overwrite).

### File conventions

- Location: `Documents/Development/` (single file) or `Documents/Development/<Feature-Folder>/` (multi-file with `README.md` index).
- Name: descriptive kebab or Pascal-style title, e.g. `Krypton-Docking-Developer-Guide.md` or `Visual-Studio-Templates-Developer-Guide.md`.
- One feature (or cohesive subsystem) per file **or** per folder; cross-link related guides when helpful.
- CRLF, UTF-8 with BOM; match tone and structure of existing repo docs.
- These guides are **local working files**. Do not include them in new or existing pull requests (see **Do not include in pull requests** below).

### Keeping guides current

When changing behaviour covered by an existing Development guide:

1. Update the matching chapter(s) or single file in the same change set as the code, or immediately after.
2. Keep public names and APIs aligned with source; mention renames or retired identifiers only as historical migration notes.
3. Refresh validation pointers in the guide (TestForm demos, unit-test scripts, Demos examples) when those change.
4. Respect package ownership already documented in the guide (e.g. Toolkit vs Utilities vs Themes); do not invent cross-project references that violate architecture rules.
5. Do **not** add a Changelog entry solely because a Development guide changed.
6. Still leave Development files **out of** the Standard-Toolkit PR.

### Do not list in these files

- **Do not** add changelog entries or release notes for these guides in `Documents/Changelog/Changelog.md`.
- **Do not** add references or index entries for these guides in `Scripts/ModernBuild/README.md`.

Changelog and ModernBuild README stay focused on user-facing release history and build tooling respectively. Developer guides are discovered via `Documents/Development/` and code cross-references only.

### Do not include in pull requests

Write developer guides under `Documents/Development/` as local working files. Do **not** stage, commit, or push them as part of a new or existing pull request. If an existing PR already contains `Documents/Development/` files, remove those paths from the PR so they are no longer in the diff.

## Changelog

When a **bug fix** or **feature** is completed, add an entry to `Documents/Changelog/Changelog.md` in the same change set (or immediately before merge).

### When to update

- **Resolved** — bug fixes, regressions, and defect corrections tied to an issue.
- **Implemented** — new features, enhancements, and new public capability.
- Skip changelog updates for comment-only work, internal refactors with no user-visible effect, and `Documents/Development/` guide files (those are separate from release notes).

### Where to add

- Append to the **current in-progress release** section at the top of the file (the first `##` heading after the table of contents), e.g. `## 2026-11-xx - Build 2611 (V110 Nightly) - November 2026`.
- Add new bullets **after** the section heading, before older entries in that section (newest first within the section).
- If no suitable section exists yet, follow the heading pattern used by adjacent releases and add a table-of-contents link.

### Entry format

Match existing style:

```markdown
* Resolved [#1234](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1234), Short user-facing summary of the fix.
* Implemented [#5678](https://github.com/Krypton-Suite/Standard-Toolkit/issues/5678), Short user-facing summary of the feature.
   * To use, you will need to download the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package, as this control is part of the `Krypton.Toolkit.Utilities` assembly.
* Implemented [#9012](https://github.com/Krypton-Suite/Standard-Toolkit/issues/9012), **[Breaking Change]** Summary of what broke and what consumers must update.
```

- Prefix with `Resolved` or `Implemented` (same verbs as existing entries).
- Link the GitHub issue when one exists (`[#NNNN](https://github.com/Krypton-Suite/Standard-Toolkit/issues/NNNN)`).
- If the change is **breaking** for consumers (API removal/rename, behavior change requiring migration, assembly/namespace moves), insert `**[Breaking Change]**` immediately after the issue link comma and before the summary. Also add a matching entry to `README.md` under **Breaking Changes** in the same change set (see **Breaking Changes (README)**). Do not leave a `**[Breaking Change]**` changelog item without a README counterpart.
- If the feature lives in `Krypton.Toolkit.Utilities.csproj` or `Krypton.Navigator.Utilities.csproj`, append the indented NuGet sub-bullet shown in the example above (`To use, you will need to download the Krypton.Standard.Toolkit NuGet package…`). Use the matching assembly name (`Krypton.Toolkit.Utilities` or `Krypton.Navigator.Utilities`).
- One line per item; use indented sub-bullets only when extra user-facing detail is needed (see existing entries).
- Write for **consumers** of the toolkit (what changed and why it matters), not implementation detail—that belongs in `Documents/Development/` or code comments.

### Do not add to the changelog

- Entries for developer guides under `Documents/Development/`.
- References to `Scripts/ModernBuild/README.md` or build-script internals unless the change is user-facing.

## Breaking Changes (README)

When a **bug fix** or **feature** is **breaking** for consumers (API removal/rename, behavior change requiring migration, assembly/namespace moves, TFM or runtime support drop), add a matching entry to `README.md` under **Breaking Changes** in the same change set as the changelog entry. Do not leave a `**[Breaking Change]**` changelog item without a README counterpart.

### When to update

- Same trigger as the changelog `**[Breaking Change]**` marker (see **Changelog** above).
- Skip when the change is not breaking for consumers (comment-only work, internal refactors, additive APIs with no migration).

### Where to add

- File: `README.md`, section **Breaking Changes** (after **Version History**).
- Append to the **current in-progress version** heading (the first `## Vxxx.00 (…)` after `## Breaking Changes`), e.g. `## V110.00 (2026-11-xx - Build 2611 - November 2026)`.
- Add new bullets **after** that heading and its intro sentence (if present), before older entries in that version (newest first within the version).
- If that version heading does not exist yet, add it immediately after `## Breaking Changes`, using the same title pattern as adjacent version headings (`## Vxxx.00 (yyyy-MM-dd - Build nnnn - Month yyyy)`), add the intro sentence used by neighbouring versions (`There are list of changes that have occurred during the development of the Vxxx.00 version`), and add a table-of-contents link under `* [Breaking Changes](#breaking-changes)` (newest version first). Match the existing GitHub anchor style (`V110.00` → `#v11000-…`).
- Do **not** create a new version heading when the current in-progress release already has one. Do **not** append breaking items to a previously released version section.

### Entry format

Follow the existing `README.md` **Breaking Changes** pattern. Copy the consumer-facing changelog item (or the parent item when the break is a sub-bullet) and keep `**[Breaking Change]**`. Include indented sub-bullets for what consumers must update.

```markdown
- Implemented [#9012](https://github.com/Krypton-Suite/Standard-Toolkit/issues/9012), **[Breaking Change]** Summary of what broke and what consumers must update.
  - Migration detail (new type, namespace, property path, or package).
```

Match surrounding entries:

- Same `Resolved` / `Implemented` prefix and issue link as the changelog entry.
- `**[Breaking Change]**` immediately after the issue link comma (or on the sub-bullet when only part of the item is breaking — see existing V110 entries such as unused-utility removals and `ToggleSwitchValues` grouping).
- Indented sub-bullets for migration: namespace/assembly moves, renamed members, obsolete replacements, designer values to delete, NuGet package notes.
- Write for **consumers** (what broke and how to update), not implementation detail.
- Do not invent a new heading style, numbered lists, or a second breaking-change document. Do not drop `**[Breaking Change]**` from the README copy.

### Table of contents

When adding a **new** version heading, also add a TOC child under Breaking Changes, newest first, matching the heading text and GitHub slug used by neighbouring version links. Do not add a TOC link for an individual breaking-change bullet.

### Do not

- Put breaking-change documentation only in `Documents/Changelog/Changelog.md` or the PR description.
- Overwrite or rephrase older README breaking-change entries unless they are inaccurate for the same change.
- Add non-breaking changelog items to **Breaking Changes**.

## TestForm Demos

`Source/TestHarnesses/TestForm` (`TestForm.csproj`) is the primary interactive validation app. When a **feature** is completed, add a **comprehensive demo** or **append to an existing demo** (do not overwrite) so maintainers and reviewers can exercise the capability without reading source first.

### Folder layout

Group forms by owning library. Folder names **omit the `.`** from the assembly name (`Krypton.Toolkit` → `KryptonToolkit`, `Krypton.Toolkit.Utilities` → `KryptonToolkitUtilities`). Dots in these folder names cause problems with the SDK-style project and Solution Explorer.

Each library folder has a `Feature` subfolder and a `Bugs` subfolder. **Feature demos** go in `Feature` (a multi-file demo may use its own subfolder there). **Issue repros** go in `Bugs`. Do not add new forms at the `TestForm` project root, or directly under the library folder.

Keep form types in `namespace TestForm;` even when the files live under a library folder. Do not change the namespace to match the folder path (that breaks `StartScreen` registration and WinForms `.resx` lookup). For forms in subfolders, set `DependentUpon` on `.Designer.cs` / `.resx` like neighbouring TestForm entries. If a `.resx` uses `ResXFileRef` relative paths, update those paths when the file moves.

| Package | Folder under `TestForm\` |
| --------- | -------------------------- |
| `Krypton.Toolkit`, `Krypton.Themes`, `Krypton.Toolkit.JumpList` | `KryptonToolkit` |
| `Krypton.Toolkit.Utilities` | `KryptonToolkitUtilities` |
| `Krypton.Navigator`, `Krypton.Navigator.Utilities` | `KryptonNavigator` |
| `Krypton.Ribbon` | `KryptonRibbon` |
| `Krypton.Workspace` | `KryptonWorkspace` |
| `Krypton.Docking` | `KryptonDocking` |
| `Krypton.Drawing` | `KryptonDrawing` |

```
TestForm\
  KryptonToolkit\
    Bugs\
    Feature\
      BorderlessFormDemo.cs
      KryptonTaskDialogDemo\
  KryptonDocking\
    Bugs\
      Bug3858DockingDragHeuristicsDemo.cs
    Feature\
  KryptonDrawing\
    Bugs\
    Feature\
      KryptonSVGPictureBoxDemo.cs
  KryptonNavigator\
    Bugs\
    Feature\
  KryptonRibbon\
    Bugs\
    Feature\
  KryptonToolkitUtilities\
    Bugs\
    Feature\
      PaletteCollectionEditorDemo.cs
  KryptonWorkspace\
    Bugs\
    Feature\
```

Empty `Feature` and `Bugs` folders are declared in `TestForm.csproj` (`<Folder Include="…\Feature\" />` and `…\Bugs\`) so they appear in Solution Explorer before the first form is added. Keep those includes **while the folder is empty**; they are dropped once files exist. If `Feature` or `Bugs` is missing on disk, create the directory when placing the first file. Do not add a `<Folder Include>` for a directory that already contains files.

If a form is still at the `TestForm` root or directly under a library folder, treat it as legacy. New forms go in `Feature` or `Bugs` only. Do not relocate a legacy form unless the task is to move that form. After a move, delete leftover files at the old path.

Other folders under `TestForm` are not library demo roots: `Classes` (shared helpers), `ColorTestimonials`, `PaletteViewer`, `User Experience`, `Properties`, `Resources`.

**Do not**

- Create library folders whose names contain `.` (for example `Krypton.Toolkit`).
- Create `Krypton.Toolkit.Utilities` or `Krypton.Navigator.Utilities` folder names. Utilities demos use `KryptonToolkitUtilities`; Navigator and Navigator.Utilities demos use `KryptonNavigator`.
- Place feature demos inside `Bugs`, issue repros inside `Feature`, or either kind of form directly under the library folder.
- Add new demo or bug forms at the `TestForm` project root.
- Change a form’s namespace to match its folder path.
- Put package demos in cross-cutting folders (`Classes`, `ColorTestimonials`, `PaletteViewer`, `Resources`, `User Experience`).

### When to add or update

- **Features** — new controls, APIs, designer behavior, themes, dialogs, or subsystems: add or expand a demo under the matching library’s `Feature` folder (see **Folder layout**).
- **Existing demo** — if a TestForm demo already exists for that control or feature, **do not overwrite or replace it**. Keep the current form, instructions, and scenarios; **append** (new section, tab, control, or case) so the new capability can be exercised alongside what is already there.
- **Bug fixes** — add a minimal repro in the matching library’s `Bugs` folder when none exists; append to an existing demo when the fix changes observable behavior worth regression-testing.
- Skip demos for comment-only work, pure refactors, or changes with no UI/API surface.

### Registration

- Register every new form in `StartScreen.AddButtons()` via `CreateButton<TForm>(heading, description)`.
- Heading: short title (often includes issue number for bug demos).
- Description: what to try, expected outcome, and which scenarios are covered.
- Follow existing naming: `BugNNNNShortNameDemo` for issue repros (files under the library’s `Bugs` folder); `FeatureNameDemo` or `FeatureNameTest` for broader showcases (files under the library’s `Feature` folder).

### Demo content

A good demo is **comprehensive** for its scope:

- Exercises the main API paths, properties, events, and theme/palette switches relevant to the change.
- Includes short on-form instructions (labels or a read-only text block) so manual steps are obvious.
- Uses `KryptonForm` and Krypton controls for the host unless the scenario requires otherwise.
- Keeps designer-friendly structure: logic in `*.cs`, layout in `*.Designer.cs` `InitializeComponent()`.

### Krypton vs standard WinForms

Where the feature is a **Krypton replacement or wrapper** for a built-in control (or parity/behavior is the point), provide a **side-by-side comparison** when practical:

- Place native WinForms control(s) and Krypton control(s) in the same form (e.g. split columns in a `TableLayoutPanel`), matching size, text, and interaction where possible.
- Label each side clearly (e.g. “Native TextBox” / “KryptonTextBox”).
- Document what should match and what is intentionally different.
- See existing patterns: `Bug3342KryptonTextBoxResizeFlickerDemo`, `KryptonFolderBrowserDialogDemo`, `AccessibilityTest`, `Bug3343RichTextBoxEditLossDemo`.

Skip the comparison when there is no meaningful WinForms equivalent (e.g. ribbon-only or docking-only features).

### Project conventions

- Place new forms per **Folder layout** (library folder, no `.` in the name; demos in `Feature`; repros in `Bugs`; `namespace TestForm`).
- Add new `.cs` / `.Designer.cs` / `.resx` files to `TestForm.csproj` if not picked up automatically. Keep empty `<Folder Include="…\Feature\" />` and `…\Bugs\` entries; do not re-add them once the folder has files.
- Reference `Krypton.Toolkit.Utilities` / `Krypton.Navigator.Utilities` when the demo targets those assemblies.
- Run: `dotnet run --project ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug`
- `TestForm` does not replace [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos). For features, also add a consumer example there (reuse `..\Standard-Toolkit-Demos` if present; clone into the parent only if missing), or **append** if one already exists (see **Standard-Toolkit-Demos**).

## Standard-Toolkit-Demos

[Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) is a **separate GitHub repository**. It is **not** inside this repo. Consumer-facing examples (Krypton Explorer plus per-control sample apps) live there. `TestForm` remains required for maintainer validation. When a **feature** is completed, add a **comprehensive** example in Demos. If an example already exists, **append**; do not overwrite.

### Locate or clone (never re-clone)

Look only in the parent of this repository for a folder named `Standard-Toolkit-Demos`:

```powershell
$toolkitRoot = (Get-Location)   # Standard-Toolkit repo root
$parentDir = Split-Path $toolkitRoot -Parent
$demosRoot = Join-Path $parentDir 'Standard-Toolkit-Demos'
```

Treat the clone as present when `$demosRoot` exists and contains `Source\Krypton Toolkit Examples`. Do **not** look under `Source\` in this repo, do **not** search other drives, and do **not** copy or create Demos projects inside Standard-Toolkit.

**If `$demosRoot` already exists, do not clone again.** Reuse that working tree. Do **not** `git clone` into the parent, do **not** clone over the existing folder, and do **not** create a second copy. Then follow **Git boundary**: switch to `alpha` if not already on it, then create a new `alpha-…` branch from `alpha`.

**If `$demosRoot` does not exist**, clone it into the parent (do not clone over an existing folder):

```powershell
git clone https://github.com/Krypton-Suite/Standard-Toolkit-Demos.git $demosRoot
```

After a fresh clone, still follow **Git boundary** (switch to `alpha`, then create a new `alpha-…` branch).

```
<parent>\Standard-Toolkit\                 # this repository
<parent>\Standard-Toolkit-Demos\           # separate repository (reuse if present; clone only if missing)
```

### Directory structure (Demos repo)

Folder names contain spaces. Use the names on disk, not the stale `Source/Krypton Utilities Examples` link in the Demos `README.md`.

```
Standard-Toolkit-Demos\
  Directory.Build.props                    # TFMs for all examples
  Directory.Build.targets                  # app manifests
  build-all.cmd                            # do not run unless asked
  Source\
    Krypton Toolkit Examples\              # Krypton.Toolkit samples
    Krypton Toolkit Utilities Examples\    # Krypton.Toolkit.Utilities samples
    Krypton Navigator Examples\
    Krypton Navigator Utilities Examples\  # Krypton.Navigator.Utilities samples
    Krypton Ribbon Examples\
    Krypton Workspace Examples\
    Krypton Docking Examples\
    Krypton Explorer\                      # launcher for compiled example .exe files
    WixInstaller\                          # MSI packaging; do not touch for a feature demo
  Binaries\Krypton Demos\<Configuration>\  # shared output (Explorer launches .\Name.exe from here)
```

Each example is its **own WinExe project** in a subfolder of the matching `Source\Krypton … Examples` directory (for example `Source\Krypton Toolkit Examples\KryptonToggleSwitch Examples\`). Copy a neighbouring project in that same folder; do not add forms to Krypton Explorer itself except the launch link.

Category solutions (under that `Source\… Examples` folder):

| Category | Solutions on disk today |
| ---------- | ------------------------- |
| Toolkit, Navigator, Ribbon, Workspace, Docking | Four pairs: `(Debug)` / `(Release)` × `Dev` / `Nuget`, each as `.sln` and `.slnx` (names contain `2022` and a double space before `-`) |
| Toolkit Utilities, Navigator Utilities | Debug Dev `.slnx` only |
| Explorer | `Krypton Explorer 2022 - Dev` and `- Nuget` (`.sln` and `.slnx`; no Debug/Release in the name) |

Dev solutions `ProjectReference` this repo as `..\..\..\..\Standard-Toolkit\Source\Krypton Components\…`. Nuget solutions use Canary `PackageReference`s when `$(SolutionName)` ends with `Nuget`. `build-all.md` expects `..\Standard-Toolkit` on a matching branch.

### When to add or update

- **Features** — new controls, APIs, designer behavior, themes, dialogs, or subsystems: add a new example project only when no example for that control or feature exists in the matching `Source\… Examples` folder.
- **Existing example** — if a demo project already exists (same control, dialog, or feature), **do not overwrite, replace, or recreate it**. Keep the existing forms, samples, and instructions. **Append** as required (extra section, tab, page, control, or scenario on `Form1` / the current host) so the new capability sits beside what is already there. Do not rewrite `Form1.cs` / `Form1.Designer.cs` from scratch, delete existing sample content, or substitute a new project with the same name.
- Prefer appending to the existing example over creating a near-duplicate project.
- **Bug fixes** — `TestForm` is enough unless the fix changes observable consumer-facing behaviour of an existing Demos example; then append a case to that example rather than replacing it.
- Skip for comment-only work, pure refactors, or changes with no consumer UI/API surface. If the parent clone cannot be created (clone failed, or a non-Demos folder already occupies that path), say so in the Toolkit PR validation notes and continue without a Demos example.

### Placement

Put the new or updated example under `$demosRoot` (not this repo):

| Package | Folder under `$demosRoot\Source\` |
| --------- | ----------------------------------- |
| `Krypton.Toolkit` | `Krypton Toolkit Examples` |
| `Krypton.Toolkit.Utilities` | `Krypton Toolkit Utilities Examples` |
| `Krypton.Navigator` | `Krypton Navigator Examples` |
| `Krypton.Navigator.Utilities` | `Krypton Navigator Utilities Examples` |
| `Krypton.Ribbon` | `Krypton Ribbon Examples` |
| `Krypton.Workspace` | `Krypton Workspace Examples` |
| `Krypton.Docking` | `Krypton Docking Examples` |

### New example project

Copy a neighbouring example in the same `Source\… Examples` folder **only when creating a new project** (no existing demo). Keep the same conventions:

- Folder and project names like `KryptonXxx Examples` / `KryptonXxx Example` (match existing spelling, including spaces). Csproj names often include `2022`.
- WinExe SDK-style csproj; designer-backed `Form1` (`*.cs` / `*.Designer.cs` / `*.resx`); `KryptonForm` host; current Standard Toolkit BSD header (current-year range; see **Coding Style & Naming Conventions**); UTF-8 with BOM; CRLF. Copy `Krypton.ico` from a neighbour when that folder uses it.
- `AssemblyName` is the executable name **without** `.exe`. Krypton Explorer’s `LaunchApplication(@"…")` starts `.\<AssemblyName>.exe` from `Binaries\Krypton Demos\<Configuration>\`. Copy a neighbour’s `AssemblyName` style (it is not always identical to the folder name).
- `OutputPath`: `..\..\..\Binaries\Krypton Demos\$(Configuration)\` (Explorer uses `..\..\Binaries\Krypton Demos\$(Configuration)\`).
- Dual references: copy the neighbour’s `Choose` / `When` block that tests whether `$(SolutionName)` ends with `Nuget`. Dev arms `ProjectReference` this repo (`Krypton.Toolkit 2022.csproj` plus Navigator/Ribbon/Workspace/Docking/Utilities projects as needed). Nuget arms use the matching Canary packages (`Krypton.Toolkit.Canary`, `Krypton.Navigator.Canary`, `Krypton.Standard.Toolkit.Canary`, …).
- TFMs come from Demos `Directory.Build.props`; do not duplicate a `<TargetFrameworks>` list on the example unless a neighbour does.
- Comprehensive for consumers: main API paths, properties, events, theme/palette switches, short on-form instructions. Use a Krypton vs WinForms side-by-side when the feature is a replacement or wrapper for a built-in control (same rule as **TestForm Demos**). This is not a bug-repro form.
- After the example runs, capture a gallery PNG or GIF **into that example project folder** and register it in the category `README.md` (both steps required; see **Category README entry and screenshot / GIF**).

### Registration

- Add the project to **every** `.sln` and `.slnx` in that category folder that already lists neighbouring examples. Do not invent missing Debug/Release/Nuget solutions; Utilities categories currently have only a Debug Dev `.slnx`.
- If neighbouring examples in that category already appear in Krypton Explorer, add a `KryptonLinkLabel` on the same page in `$demosRoot\Source\Krypton Explorer\Main.Designer.cs` and wire `LinkClicked` in `Main.cs` to `LaunchApplication(@"<AssemblyName>")`. Explorer pages today cover Toolkit, Docking, Workspace, Navigator, and Ribbon. Do **not** add a new Explorer tab for Utilities unless the user asks; those examples currently have no Explorer links.
- Add a category `README.md` entry **and** a screenshot or GIF under the example project for every **new** example (both required; see **Category README entry and screenshot / GIF** below). When appending UI-visible capability to an existing example, refresh the gallery image in the project folder and keep the category `README.md` image link accurate (add a second image line when the new scenario deserves its own shot).
- Do not change `WixInstaller` for a feature demo.

### Category README entry and screenshot / GIF

Every Demos example that ships or updates a user-visible gallery must do **both**:

1. Save the PNG/GIF **inside the example project folder** (sibling to `Form1`).
2. Wire that file into the category `README.md` under `$demosRoot\Source\<Category>\README.md` (TOC + heading + image markdown, matching neighbours).

When adding a **new** example project in [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos), both steps are mandatory. When **appending** a major visible scenario to an existing example, refresh or add the project-folder image and update the category README link(s) so the gallery still matches the demo. Do **not** leave a heading with only prose and no image when neighbouring entries show media (gaps such as text-only `KryptonRating` / `KryptonTagInput` sections are the anti-pattern to avoid). These assets **are** committed in the Demos repo (unlike Toolkit `Documents/PR/` shots).

#### What to capture

- **PNG** for a static default look of the example in **both** a light and a dark builtin theme (same baseline as Toolkit **UI Screenshots / GIFs**: `Microsoft365Blue` and `Microsoft365BlackDarkMode`). Do not shoot every theme.
- Prefer filenames that keep the pair obvious (`example-light.png` / `example-dark.png`, or `Example-light.png` / `Example-dark.png`). When the category README historically shows a single image, embed both (two image lines under the heading).
- **GIF** when motion is the point (toggle, toast, menu open, fade, scrollbar interaction), matching neighbours such as `KryptonToggleSwitchExample.gif` or `ToastNotificationExample.gif`. Capture light and dark when the motion is theme-sensitive; one GIF is enough when motion is geometry-only.
- Prefer PrintWindow / HWND capture of the example form (same idea as Toolkit **UI Screenshots / GIFs**); verify the image shows the demo, not the IDE.

#### Where to save the file

- Place the image **inside the example project folder** (sibling to `Form1`), not under Toolkit `Documents/PR/` and not only under `Binaries\`.
- Prefer the neighbour convention: `example.png` / `example.gif`, or `Example.png` / a descriptive name already used beside that example (`KryptonErrorProviderExample.gif`, `IntegratedToolbarExample.gif`). Match casing and naming style of nearby examples in the same category.

#### How to update the category `README.md`

Update `$demosRoot\Source\<Category>\README.md` (for example `Krypton Toolkit Examples\README.md`, `Krypton Utilities Examples\README.md`, `Krypton Ribbon Examples\README.md`). Match that file’s existing pattern:

| Category README style | Pattern to copy |
|-----------------------|-----------------|
| Toolkit / Utilities (`##` + image) | Add a TOC bullet under the document outline, then a `## Heading` section and an image line: `![Heading](Folder%20Name/example.png)` (spaces in paths as `%20`) |
| Ribbon / Navigator / Workspace / Docking (heading-as-link) | Add `## [Heading](Folder%20Name/example.png)` (or `.gif`) in the same order/style as neighbours |

Examples from Toolkit:

```markdown
## KryptonToggleSwitch
![KryptonToggleSwitch Examples](KryptonToggleSwitch%20Examples/KryptonToggleSwitchExample.gif)
```

```markdown
## KryptonButton Examples
![KryptonButton Examples](KryptonButton%20Examples/example.png)
![KryptonSplitButton](KryptonButton%20Examples/KryptonSplitButtonDemo.gif)
```

- Insert the new section next to alphabetically or thematically neighbouring examples; keep the outline TOC and body in sync.
- When **appending** a major visible scenario to an existing example, replace the project-folder gallery image and/or add a second image line in the category README when needed (see the Button / SplitButton pair above); do not wipe unrelated README entries.
- If that category has **no** `README.md` yet, say so in the Toolkit PR validation notes and skip the README wire-up (do not invent a full gallery for an empty category unless asked). Still keep the capture under the example folder when practical so a README can pick it up later.

#### Do not

- Ship a new or UI-updated Demos example without a gallery PNG/GIF in the **example project folder** and a matching image entry in the category `README.md` when that README already lists peers with images.
- Put Demos gallery images only under Toolkit `Documents/PR/`, only under `Binaries\`, or leave them unlinked in the category README.
- Overwrite another example’s image path or README section.

### Git boundary

Demos changes live in the **Demos** working tree. Do **not** stage, commit, or push them as part of a Standard-Toolkit pull request. Do **not** copy Demos projects into this repo.

For a **new feature** demo (new example project, or appends for that feature):

1. If `$demosRoot` already exists, **do not clone**. Use the existing working tree.
2. In `$demosRoot`, `git fetch origin`.
3. Switch to the `alpha` branch if not already on it (`git checkout alpha`). If local `alpha` tracks `origin/alpha`, update it (`git merge --ff-only origin/alpha` or equivalent). After a fresh clone, check out `alpha` before branching.
4. Create and check out a **new branch from `alpha`** with the `alpha-` prefix, e.g. `alpha-1110-krypton-menu-strip` (issue number when one exists, then a short kebab title). Use `git checkout -b alpha-<name>` while on `alpha`. The new branch must be based on `alpha`, not `master`, `gold`, or another feature branch.
5. Do not reuse `master`, `gold`, or an unrelated existing branch. If already on the matching `alpha-<name>` branch for this feature, keep it.
6. If the Demos working tree has unrelated uncommitted changes, do not discard them; stop and tell the user rather than mixing work onto the new branch.

Commit, push, or open a Demos pull request only when the user explicitly asks. When a Demos PR is opened, compare it with `alpha` (`gh pr create --base alpha`), not `master`.

## Testing Guidelines

The automated suite is NUnit only. Do not add xUnit or MSTest projects. `NUnit.WinForms` 4.2611.27 is the control-tester library on that runner, referenced by `Krypton.Test.WinForms`. It is not a second framework. NUnit stays at 4.6.1 because that package requires NUnit >= 4.6.1. Stock testers such as `ButtonTester` match BCL controls. Krypton controls use `KryptonControlTester<TControl, TThis>`. `KryptonButtonTester.Click` calls `PerformClick` on a visible, enabled button. That raises `Click` through `OnClick`. It does not send pointer input, so drag and tear-out tests stay `[Category("InteractiveDesktop")]` or PowerShell. Test Explorer in the Visual Studio 2022 or Visual Studio 2026 solution discovers `Source/Unit Tests`. Every test and helper project targets `net472` only, so it binds to the assembly Full MSBuild actually builds.

```powershell
dotnet test ".\Source\Unit Tests\Krypton.UnitTests.slnx" -c Debug -f net472
dotnet test ".\Source\Unit Tests\Core\Krypton.Toolkit.Tests\Krypton.Toolkit.Tests.csproj" -c Debug -f net472
dotnet test ".\Source\Unit Tests\Krypton.UnitTests.slnx" -c Debug -f net472 --filter "TestCategory=RightToLeft"
dotnet test ".\Source\Unit Tests\Integration\Krypton.WinForms.Integration.Tests\Krypton.WinForms.Integration.Tests.csproj" -c Debug -f net472 --filter "TestCategory!=InteractiveDesktop"
```

- Categories are `Unit`, `Integration`, `RightToLeft`, and `InteractiveDesktop`. CI runs WinForms and LTR/RTL with `TestCategory!=InteractiveDesktop`. An `InteractiveDesktop` test needs a pointer or a live drag and is excluded from the default run, not treated as passed.
- Projects that load WinForms set `[assembly: Apartment(ApartmentState.STA)]`. Create controls on the test thread and dispose them in `finally` or with `using`. Do not use `Thread.Sleep`. `KryptonTestFixture` restores `KryptonManager.CurrentGlobalPaletteMode` after each test.
- To debug, open `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx`, build Debug, and use Test Explorer. Breakpoints bind in the test project. The adapter is NUnit3TestAdapter.
- A new public control in Toolkit, Navigator, Ribbon, Workspace, or Docking needs a row in `Source/Unit Tests/RightToLeft/COMPLIANCE.md`. A control with a public parameterless constructor that can be parented is `Pass` for the shared contract in `InventoryDirectionTests` (resolved `RightToLeft`, `PerformLayout`, and `DrawToBitmap` matching the client size). That pass is not a claim that chrome is mirrored. Forms, grid editing controls, scrollbar skins, `KryptonWebBrowser`, and types with no public parameterless constructor are `NotApplicable`, with the reason in Notes. `Fail` stays available for a confirmed wrong-bounds, wrong-hit, or clipped-content defect. Do not describe the matrix as complete RTL compliance.
- `TestForm`, harnesses under `Source/TestHarnesses`, and the PowerShell scripts under `Scripts/UnitTests/` stay. The scripts are diagnostic. They are not a second test framework (see **Unit Test Scripts**).
- When fixing a bug, add/adjust a minimal repro in `TestForm` or a harness and describe manual steps in the PR
- When completing a **feature**, add or append a comprehensive demo in `TestForm` per **TestForm Demos** (include Krypton vs WinForms comparison where appropriate; do not overwrite an existing demo), and a consumer example in [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) (clone into the parent directory if missing; see **Standard-Toolkit-Demos**)
- When completing a bug fix or feature, update `Documents/Changelog/Changelog.md` per **Changelog** in this file; if the change is breaking, also update `README.md` per **Breaking Changes (README)**
- For UI-visible changes, capture screenshots per **UI Screenshots / GIFs** into the local `Documents/PR/` description; do not leave the template placeholder, and do not upload the images or GIFs to GitHub
- For completed bug fixes and features, capture a build-log screenshot per **Build Log Screenshot** into the local `Documents/PR/` description; do not leave the template placeholder, and do not upload the image to GitHub
- When adding or changing a Toolbox control, a `Storage` subclass, or constructor palette/values stamping, run `DesignerSerializationDefaultsTests`. Every toolbox component must stay free of designer **Modified** storage (see **Designer Serialization Defaults**)
- When adding or changing library-owned localisable strings, keep them on that library’s translation catalog and extend `Krypton.Translations.Tests` or `LibraryTranslationCatalogTests` (see **Translation Catalogs**)

### Accessibility, DPI, and touchscreen audits

When changing control accessibility, palette contrast, scaling, DPI handling, or touch support, run all three suites in `Source/TestHarnesses/AccessibilityAudit`. Build once, then run each suite against its checked-in baseline:

```powershell
$ErrorActionPreference = 'Stop'
$env:KRYPTON_HEADLESS = '1'

dotnet build ".\Source\TestHarnesses\AccessibilityAudit\AccessibilityAudit.csproj" -c Debug -f net10.0-windows -m:1 -p:BuildInParallel=false -p:Platform=AnyCPU
if ($LASTEXITCODE -ne 0) { throw 'AccessibilityAudit build failed.' }

$exe = Join-Path (Get-Location) 'Source\TestHarnesses\AccessibilityAudit\bin\Debug\net10.0-windows\AccessibilityAudit.exe'
$audits = @(
    @{ Name = 'accessibility'; Baseline = 'Scripts\Accessibility\baseline.json'; Suite = 'accessibility' },
    @{ Name = 'dpi'; Baseline = 'Scripts\DpiAudit\baseline.json'; Suite = 'dpi' },
    @{ Name = 'touch'; Baseline = 'Scripts\TouchAudit\baseline.json'; Suite = 'touch' }
)

foreach ($audit in $audits) {
    $report = Join-Path (Get-Location) "$($audit.Name)-report.md"
    $process = Start-Process -FilePath $exe -ArgumentList @(
        '--suite', $audit.Suite,
        '--baseline', (Join-Path (Get-Location) $audit.Baseline),
        '--report', $report
    ) -WorkingDirectory (Get-Location) -Wait -PassThru

    if ($process.ExitCode -ne 0) {
        throw "$($audit.Name) audit failed (exit $($process.ExitCode)). Inspect $report and $report.log."
    }

    if (-not (Test-Path -LiteralPath $report) -or (Get-Content -LiteralPath $report -Raw) -notmatch 'Result: \*\*PASS\*\*') {
        throw "$($audit.Name) audit did not produce a passing report. Inspect $report and $report.log."
    }

    Write-Host "[PASS] $($audit.Name) audit; report: $report"
}
```

Check all three generated reports (`accessibility-report.md`, `dpi-report.md`, and `touch-report.md`) before considering the audits complete:

- Accessibility: `Result: **PASS**`, no new contrast or control failures, and no hard role failures.
- DPI and touchscreen: `Result: **PASS**`, no new failures, and no hard failures.
- Review stale baseline keys as well. They do not fail a run, but may be removed when confirmed obsolete. Read each report's control/contrast details and adjacent `.log` before changing control code or a baseline. Do not run `--update-baseline` to make a failing run pass; first determine whether each new key is a real regression or an intentional, verified behavior change. Update only the relevant baseline for confirmed intentional changes, then rerun that suite **without** `--update-baseline` and verify it passes.

The audits run headless and produce a detailed Markdown report plus a `.log` beside each report. CI uploads these reports as `accessibility-report`, `dpi-report`, and `touch-report` artifacts; download and inspect the relevant artifact when diagnosing a workflow failure. Full audit behavior and standalone command examples are documented in `Source/TestHarnesses/AccessibilityAudit/README.md`.

## Unit Test Scripts

Use `Scripts/UnitTests/` for PowerShell scripts that drive or inspect a Debug `TestForm` build (host a demo form, synthesise mouse input, capture screenshots, probe non-client geometry). These complement NUnit. They are diagnostic helpers, not a second framework. `Invoke-AllUnitTests.ps1 -Strict` still runs every `UnitTest-*.ps1` marked `include`. Delete an assertion script once an NUnit fixture covering the same assertions has passed locally. Leave it `include` while any assertion is still only in PowerShell. The classification is in `Scripts/UnitTests/README.md`.

### When to create or update

- Creating throwaway `.ps1` files under `Bin/` during a bug investigation is fine for the session, but **before the work is finished**, move or rewrite the keepers into `Scripts/UnitTests/` with clear names and brief `.SYNOPSIS` / `.DESCRIPTION` help.
- Prefer extending an existing unit-test script over adding a near-duplicate.
- Document new scripts in `Scripts/UnitTests/README.md` (purpose and a short usage example).
- Do not check in screenshots or `Bin/` output produced by these scripts. Reviewer shots for a PR (UI stills/GIFs and the build-log PNG) belong under `Documents/PR/` and are also not committed (see **UI Screenshots / GIFs** and **Build Log Screenshot**).

### Conventions

- Resolve the repo root and `Bin\<Configuration>\<TFM>` via `Scripts/UnitTests/UnitTestCommon.ps1` rather than hard-coding machine paths.
- Host WinForms demos with `-STA` when the script calls `Application.Run`.
- Keep scripts focused on one scenario (host, drag, remerge, probe, …).
- PR / demo window captures: call `Save-UnitTestWindowPng` from `UnitTestCommon.ps1` (PrintWindow of the HWND). Do not bare `CopyFromScreen` after only `Activate` — Cursor/IDE occlusion captures the wrong window (see **UI Screenshots / GIFs**).
- Existing #925 helpers: `Start-NavigatorFormIntegrationHost.ps1`, `Invoke-CaptionTabDrag.ps1`, `Get-NavigatorCaptionTabProbe.ps1`. In-process remerge checks are `NavigatorCaptionRemergeTests`.
- Existing #4325 / #4559 helper: `UnitTest-DesignerSerializationDefaults.ps1` (`exclude`) — retained manual audit of `Bin\`. The primary check is `DesignerSerializationDefaultsTests` (see **Designer Serialization Defaults**).
- Existing #593 pack helper: `Scripts/CI/Test-KryptonDesignerSdkInPackages.ps1` — after Pack, modern lib folders must contain `Design/WinForms` assemblies and must not leak `Microsoft.WinForms.Designer.SDK.dll` (see **WinForms Designer Extensibility SDK**).

## UI Screenshots / GIFs

When a change is **user-visible**, capture stills (and a short GIF when motion is the point) before treating the work as complete, and embed them in the local `Documents/PR/` description. Do not leave **Screenshots / GIFs** as a placeholder such as “add after a local TestForm run if desired”. Do **not** upload, attach, or host the files on the GitHub pull request.

### When

- Features and bug fixes that change appearance, layout, chrome, themes/palettes, dialogs, or demo UI.
- New or updated TestForm demos that show the capability.
- Skip for API-only work, comment-only changes, and refactors with no visual difference.

### What to capture

- Enough to show the change: the distinctive demo state (for example contrast/override, or before/after), captured in **both a light and a dark** builtin theme.
- Baseline pair (use these unless the bug or feature is family-specific):
  - Light: `PaletteMode.Microsoft365Blue`
  - Dark: `PaletteMode.Microsoft365BlackDarkMode`
- Do **not** shoot every theme. When the defect or feature is family-specific, add the affected families **in addition to** the light/dark pair (or replace the baseline pair when that family has no light/dark equivalents and note it in the PR description).
- **PNG** for stills (colour, layout, chrome, light vs dark, default vs override).
- **Short GIF** when motion is the point (drag, tear-out/remerge, animation, slide, flicker). Capture the motion once per light and dark baseline when the motion is theme-sensitive (colours, chrome, contrast); one GIF is enough when motion is geometry-only. Do not GIF a static colour or layout change, and do not substitute a single still when the defect is motion.

### How

1. Build Debug TestForm if binaries are stale: `dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug`.
2. Host the relevant demo with PowerShell `-STA`. Reuse a `Start-*Host.ps1`, or instantiate the form in-process (pattern: `Scripts/UnitTests/Invoke-RadialMenuScreenshot.ps1`). Place the form on the primary working area (`StartPosition = Manual`, e.g. `(80, 80)`); do not leave it off-screen or minimized.
3. For each of the light and dark baseline modes (and any extra family-specific modes): set `KryptonManager.GlobalPaletteMode` (or a sited `KryptonManager` instance’s `GlobalPaletteMode`) **before** show, or set it and refresh/recreate the form so chrome and content pick up the palette. Pattern: `Scripts/UnitTests/Invoke-DarkModeThemeScreenshots.ps1` / `Invoke-ToolStripTextContrastScreenshot.ps1`. Load `Krypton.Themes.dll` when the mode lives in the Themes assembly.
4. Before capture: `Show`, set `TopMost = $true`, `Activate`, `BringToFront`, `SetForegroundWindow` (via `Initialize-UnitTestNativeInput` / `UnitTestNative`), `Application.DoEvents()`, then a short settle sleep so paint completes.
5. **Capture the HWND, not whatever is on top of the desktop.** Dot-source `Scripts/UnitTests/UnitTestCommon.ps1` and call `Save-UnitTestWindowPng -Form $form -Path $OutputPath`. That helper uses `PrintWindow` with `PW_RENDERFULLCONTENT`, so Cursor / Visual Studio covering the same screen region cannot appear in the PNG. Use `-InflateX` / `-InflateY` only when a popup must be included outside the form bounds (then the helper falls back to TopMost + foreground + `CopyFromScreen`). Do **not** hand-roll bare `Graphics.CopyFromScreen($form.Bounds…)` after only `Activate` — that is the usual “wrong window” failure.
6. **Read each PNG or GIF in the session** (image Read tool) and confirm it shows the demo chrome/content in the intended light or dark palette, not the IDE, terminal, or another app. If it is wrong, fix foreground/`Save-UnitTestWindowPng` / palette apply and recapture; do not embed a bad shot.
7. If the capture is reusable, keep the script under `Scripts/UnitTests/` with `# UnitTest-CI: exclude` and a README row (see **Unit Test Scripts**). Prefer STA `-File` scripts that call `Save-UnitTestWindowPng` over a long `powershell -Command { … }` one-liner (see **Recent Tooling Mistakes To Avoid**).

**GIF (motion only):** same host, STA, on-screen, TopMost/foreground, light/dark (when theme-sensitive), and verify-the-frames rules as PNG. Prefer per-frame `Save-UnitTestWindowPng` / `PrintWindow` when only the form is needed. Use `CopyFromScreen` on a timer only when the motion leaves the HWND (drag ghost, tear-out). Encode to an animated GIF and save next to the description. Prefer `ffmpeg` or ImageMagick `magick` if on PATH; otherwise assemble frames with WPF `GifBitmapEncoder` (`Add-Type -AssemblyName PresentationCore`). Keep it to a few seconds, cropped, looping. If no encoder is available, capture labelled stills (`-before.png`, `-during.png`, `-after.png`) instead of skipping — do not invent a GIF.

### Where

- Save reviewer shots as `Documents/PR/<issue-or-branch>-<short-title>-<state>-light.png` and `…-dark.png` (or `.gif`) next to the PR description (for example `1100-scheme-strip-text-default-light.png`, `1100-scheme-strip-text-default-dark.png`, `925-caption-tab-remerge-light.gif`). Use a clear `<state>` when there are multiple scenarios; keep `-light` / `-dark` as the theme suffix.
- These files are **local**, like the PR description file: do **not** stage, commit, or push them. Do **not** leave the only copy under `Bin/`.
- Embed in `Documents/PR/<file>.md` with relative markdown images and a one-line caption stating the state and theme:

```markdown
![Default look (Microsoft 365 Blue)](./1100-scheme-strip-text-default-light.png)
![Default look (Microsoft 365 Black Dark Mode)](./1100-scheme-strip-text-default-dark.png)
![Caption tab remerge (light)](./925-caption-tab-remerge-light.gif)
```

- Do **not** upload, attach, or host these files on the GitHub pull request (no `user-attachments` URLs, no drag-and-drop onto the PR, no `gh` image attach). GitHub will not display local relative paths; that is intended.
- Demos gallery (separate from Toolkit `Documents/PR/`): for a **new** or UI-updated Standard-Toolkit-Demos example, put the screenshot or GIF in the **example project folder** and register or refresh it in that category’s `README.md` (see **Standard-Toolkit-Demos** → **Category README entry and screenshot / GIF**). Those files are committed in the Demos repo, not on the Toolkit GitHub PR.

### Do not

- Skip screenshots or GIFs for UI work, or leave the template placeholder.
- Ship only a light (or only a dark) still when both can be captured — the light/dark pair is required for UI-visible work.
- Capture with bare `CopyFromScreen` after only `Show`/`Activate` (IDE/Cursor occlusion → wrong window).
- Embed a PNG/GIF without reading it in-session to confirm it shows the demo in the intended palette.
- Commit PNGs, GIFs, or `Bin/` capture output in the Standard-Toolkit pull request.
- Upload or attach screenshot or GIF files to the GitHub pull request.
- Treat Toolkit `Documents/PR/` shots as a substitute for the Demos project-folder gallery image and category `README.md` entry.
- Invent or draw substitute images. If capture is impossible (no interactive desktop), say so in **Validation** instead of faking a shot.

## Build Log Screenshot

When a **bug fix** or **feature** is completed, capture a screenshot of the successful local build and embed it in the local `Documents/PR/` description. Do not leave **Build log** as a placeholder. Do **not** upload, attach, or host the file on the GitHub pull request.

This is separate from **UI Screenshots / GIFs**. A build-log PNG is required even when there is no UI change.

### When

- Completed bug fixes and features that get a `Documents/PR/` description (same trigger as **Pull Request Descriptions**).
- Skip for comment-only work and internal refactors that skip a PR description (same policy as **Changelog**).

### What to capture

- One **PNG** of a successful **full solution** Debug build performed in Visual Studio 2022 or Visual Studio 2026 using `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx` (unless the change is configuration-specific, then use that configuration).
- Do **not** substitute a single-project or TestForm-only build for the PR build-log artefact. Targeted builds are fine during development; the screenshot recorded under **Validation** must cover the entire suite solution.
- The image must show the build command or solution name, the configuration (for example `Debug`), and the success summary (`Build succeeded` / `0 Error(s)`; include the warning count when the tool prints it). Prefer `0 Warning(s)` when practical; fix warnings introduced by the change (and small local pre-existing warnings in files already touched) before capturing.
- One shot is enough. Do not screenshot every TFM unless the change is TFM-specific.

### How

1. Build the full suite in the Visual Studio IDE as recorded in **Validation**: open `.\Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.slnx`, select the required configuration, then run **Build > Build Solution** (`Ctrl+Shift+B`).
2. Save a PNG as `Documents/PR/<issue-or-branch>-<short-title>-build.png`.
   - Prefer rendering the last ~40 lines of the Visual Studio Build output (solution, configuration, and success summary) to a PNG with `System.Drawing`.
   - If the Visual Studio Build output is already visible, capture that IDE window and crop to the log.
3. Embed the image under **Validation** in the PR description (keep UI shots in **Screenshots / GIFs**):

```markdown
![Build log](./1100-scheme-strip-text-build.png)
```

### Where

- Save next to the PR description as `Documents/PR/<issue-or-branch>-<short-title>-build.png` (for example `4369-ribbon-translations-build.png`).
- The file is **local**, like the PR description: do **not** stage, commit, or push it. Do **not** leave the only copy under `Bin/` or `Logs/`.
- Do **not** upload, attach, or host the PNG on the GitHub pull request (no `user-attachments` URLs, no drag-and-drop onto the PR, no `gh` image attach). GitHub will not display local relative paths; that is intended.

### Do not

- Skip the build-log screenshot for completed bugs or features, or leave the template placeholder.
- Capture only an affected project / TestForm build when a full solution build is possible — the PR artefact must be the suite solution.
- Paste a large fenced build log instead of the screenshot. The PNG is the required artefact; **Validation** still records the build command in text.
- Commit the PNG, or upload or attach it to the GitHub pull request.
- Invent or draw a fake success screenshot. If a build cannot be run, say so in **Validation** instead of faking a shot.

## Commit & Pull Request Guidelines

- Commits: short, imperative subject; reference issues/PRs (e.g., `Fix autosizing (#2433)` or `2439 V100 datecell autosizing`)
- Do **not** open, create, or push a GitHub pull request (Standard-Toolkit or Demos) unless the user explicitly asks. Completing a bug or feature means drafting the local `Documents/PR/` description and other required artefacts; it does **not** imply consent to run `gh pr create`, open a PR in the browser, or push a branch for the purpose of opening a PR. If unclear, ask first.
- PRs: clear description, linked issues, notes on breaking changes/TFM impact. UI screenshots, GIFs, and the build-log screenshot stay in the local `Documents/PR/` description (see **UI Screenshots / GIFs** and **Build Log Screenshot**); do not upload them to GitHub.
- If a pull request is opened or created (only with explicit user consent), it must be compared with `alpha`, not `master`, `gold`, or `canary`. When using `gh pr create`, set the base branch to `alpha` (for example `--base alpha`).
- Completed bugs and features: update `Documents/Changelog/Changelog.md` (see **Changelog** above); if the change is breaking, also update `README.md` under **Breaking Changes** (see **Breaking Changes (README)**); add or append a `TestForm` demo for features (see **TestForm Demos**; do not overwrite an existing demo); also add a consumer example in [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) or append if one exists (clone into the parent directory if missing; work on an `alpha-…` branch from `alpha`; see **Standard-Toolkit-Demos**); write a `Documents/Development/` guide when the feature warrants in-depth maintainer docs, and a PR description in `Documents/PR/` (see **Pull Request Descriptions** below). **Do not include** `Documents/Development/` files or the per-change `Documents/PR/` description file in the Standard-Toolkit pull request (new or existing). Demos files belong only in the Demos repo. When the user explicitly asks to open a PR, use the PR description file as the GitHub PR body (`gh pr create --base alpha --body-file Documents/PR/<file>.md`).
- Do not add routine validation noise to commit messages or PR descriptions (CI check lists, analyzer dumps). The required **build log screenshot** is the exception (see **Build Log Screenshot**). Mention other checks only when they are essential context, unusual, failed, or specifically requested.

## Pull Request Descriptions

When a **bug fix** or **feature** is completed, create a **PR description** as a Markdown file in the `Documents/PR/` folder. The file is the reviewer-facing record for when a pull request is opened later. Do **not** include that file in the pull request. Drafting this file is **not** consent to open a GitHub PR — open, create, or push a pull request only when the user explicitly asks (see **Commit & Pull Request Guidelines**). When a PR is opened with consent, use this file **as the GitHub PR body** (`gh pr create --base alpha --body-file Documents/PR/<file>.md`) and compare with `alpha`, not `master`, `gold`, or `canary`.

### When to add

- **Resolved** — bug fixes, regressions, and defect corrections.
- **Implemented** — new features, enhancements, and new public capability.
- Skip for comment-only work and internal refactors with no user-visible effect (same policy as **Changelog**).

### File conventions

- Location: `Documents/PR/`
- Copy `Documents/PR/TEMPLATE.md` to `Documents/PR/<issue-or-branch>-<short-title>.md`, e.g. `Documents/PR/3720-foldable-dialog.md` or `Documents/PR/2444-agents-md.md`. Use the issue number when one exists.
- One file per bug fix or feature (or the cohesive set of changes going into a single PR).
- CRLF, UTF-8 with BOM; match the tone and structure of existing repo docs.
- Keep the file **local**: do not stage, commit, or push it as part of the pull request. Matching screenshot PNGs, GIFs, and the build-log PNG next to it are local as well (see **UI Screenshots / GIFs** and **Build Log Screenshot**).

### Opening the pull request

- Do **not** run `gh pr create`, open a PR in the UI, or push a branch solely to create a PR unless the user explicitly asks. Completing the local `Documents/PR/` draft does not authorize opening.
- When the user explicitly asks to open a PR, use this file **as** the GitHub PR description. Do not write a second body.
- Prefer `gh pr create --base alpha --body-file Documents/PR/<file>.md` (or the equivalent `--body-file` when updating). On Windows PowerShell, pass the path as a single argument; do not rely on shell quotes around a pasted body (see **Recent Tooling Mistakes To Avoid**).
- Do not include this file, or any file under `Documents/Development/`, in the commits that make up a new or existing PR.
- Do **not** upload or attach screenshot PNGs/GIFs or the build-log PNG to the GitHub pull request. Relative image links in this file are for the local draft only.

### What to include

Fill in every applicable section of `Documents/PR/TEMPLATE.md` (delete those that do not apply):

- **Summary** — consumer-facing description of what changed and why it matters.
- **Related issues** — `Closes #NNNN` when an issue exists.
- **Type of change** — bug fix / feature / breaking change / docs.
- **Changes** — notable changes grouped by area or project.
- **Affected packages & target frameworks** — only those touched/verified.
- **Validation** — `TestForm` demo name, [Standard-Toolkit-Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos) example name and `alpha-…` branch (or a note if clone/branch failed), manual steps, the build command used, and a **build log screenshot** (required; capture locally per **Build Log Screenshot**). Do not leave the template placeholder. Do not upload the image to GitHub.
- **Screenshots / GIFs** — required for any UI change; capture them locally per **UI Screenshots / GIFs**. Do not leave the template placeholder. Remove the section only when there is no UI change. Do not upload the images or GIFs to GitHub.
- **Changelog** — the matching `Documents/Changelog/Changelog.md` entry.
- **Breaking changes & migration** — what consumers must update, if anything. If the change is breaking, the matching `README.md` **Breaking Changes** entry must exist and follow the existing pattern (see **Breaking Changes (README)**).
- **Developer documentation** — link to the `Documents/Development/` guide for substantial features.

### Do not

- Do not add changelog entries or release notes inside `Documents/PR/` files — those belong in `Documents/Changelog/Changelog.md`.
- Do not add references or index entries for `Documents/PR/` files in `Scripts/ModernBuild/README.md`.
- Do **not** include the per-change PR description file (`Documents/PR/<issue-or-branch>-<short-title>.md`) or matching screenshot PNGs/GIFs (including the build-log PNG) in a new or existing pull request. Write them locally; when the user explicitly asks to open a PR, use the Markdown as the GitHub PR body, and leave them untracked (or unstaged) relative to the PR. Do **not** upload or attach the screenshot, GIF, or build-log files to GitHub. Leave `TEMPLATE.md` and `README.md` in this folder alone unless the task is to update those shared files.
- Do **not** open a GitHub pull request automatically after completing work. Draft the local description; wait for explicit user consent before `gh pr create` or equivalent.
- Do **not** include files under `Documents/Development/` in a new or existing pull request. If an existing PR already contains those files or the per-change PR description, remove them from the PR so they are no longer in the diff.

## Security & Configuration Tips

- Windows long paths must be enabled to build locally (see README link). Build on Windows for `-windows` TFMs. Keep new `.resx` intermediates under 260 characters even when long paths are enabled (see **Generated .resx path length**).
