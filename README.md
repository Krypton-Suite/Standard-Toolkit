# ![Krypton Logo](https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/Krypton.png?raw=true) Standard Toolkit

## Table of Contents

- [ Standard Toolkit](#-standard-toolkit)
  - [Table of Contents](#table-of-contents)
  - [NuGet Information](#nuget-information)
  - [Build Status](#build-status)
  - [Workflow Status](#workflow-status)
  - [Documentation](#documentation)
    - [Contributing to the Standard Toolkit](#contributing-to-the-standard-toolkit)
  - [Package Support Information](#package-support-information)
    - [Release Cadence](#release-cadence)
    - [Package Descriptions](#package-descriptions)
    - [Installing Pre-Release Versions](#installing-pre-release-versions)
  - [Supporters](#supporters)
  - [Toolkit Example images](#toolkit-example-images)
  - [Discord Server](#discord-server)
  - [Version History](#version-history)
  - [Breaking Changes](#breaking-changes)
  - [V120.00 (2027-11-xx - Build 2711 - November 2027)](#v12000-2027-11-xx---build-2711---november-2027)
  - [V110.00 (2026-11-30 - Build 2611 - November 2026)](#v11000-2026-11-30---build-2611---november-2026)
  - [V100.00 (2025-11-24 - Build 2511 - November 2025)](#v10000-2025-11-24---build-2511---november-2025)
    - [Support for .NET FrameWork 4.6.2, 4.7 \& 4.7.1](#support-for-net-framework-462-47--471)
  - [V95.00 (2025-02-01 - Build 2502 - February 2025)](#v9500-2025-02-01---build-2502---february-2025)
  - [V90.00 (2024-11-12 - Build 2411 - November 2024)](#v9000-2024-11-12---build-2411---november-2024)
    - [Support for .NET 6/7](#support-for-net-67)
    - [`KryptonButton` Properties](#kryptonbutton-properties)
    - [API Changes](#api-changes)
    - [`KryptonInputBox`](#kryptoninputbox)
    - [Building the Toolkit](#building-the-toolkit)
  - [Known Issues \& Workarounds](#known-issues--workarounds)
  - [Introduction](#introduction)
  - [What is this Repository About?](#what-is-this-repository-about)
  - [Contributing to this project](#contributing-to-this-project)
  - [Individual Components](#individual-components)
    - [Krypton Toolkit](#krypton-toolkit)
    - [Krypton Ribbon](#krypton-ribbon)
    - [Krypton Navigator](#krypton-navigator)
    - [Krypton Workspace](#krypton-workspace)
    - [Krypton Docking](#krypton-docking)
  - [Visitors](#visitors)

## NuGet Information

View [package version details and supported frameworks](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Support/Krypton%20Toolkit%20Suite%20Standard%20Modules.html).

=======

## Build Status

| Workflow | Status |
|----------|--------|
| Build (Master)   | [![Build](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build.yml) |
| Release (Master)  | [![Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/release-stable.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/release-stable.yml) |
| Build (Canary)    | [![Build](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build.yml/badge.svg?branch=canary)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build.yml) |
| Release (Canary)  | [![Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/release-canary.yml/badge.svg?branch=canary)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/release-canary.yml) |
| Build (Alpha)     | [![Build](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build.yml/badge.svg?branch=alpha)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build.yml) |
| Release (Alpha) | [![Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/nightly.yml/badge.svg?branch=alpha)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/nightly.yml) |
| Build (Gold) | [![Build](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build.yml/badge.svg?branch=gold)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build.yml) |
| Release (RC) | [![RC Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/rc.yml/badge.svg?branch=gold)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/rc.yml) |

=======

## Workflow Status

| Workflow | Status |
| --- | --- |
| Alpha Backup Synchronisation | [![Alpha to Alpha-Backup Sync](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/alpha-backup-sync.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/alpha-backup-sync.yml) |
| Build TestForm Project | [![Build TestForm](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build-testform.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/build-testform.yml) |
| Canary LTS Release | [![Canary LTS Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/canary-lts-release.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/canary-lts-release.yml) |
| Canary Release | [![Canary Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/canary.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/canary.yml) |
| CodeQL | [![CodeQL](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/github-code-scanning/codeql/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/github-code-scanning/codeql) |
| CodeQL Advanced | [![CodeQL Advanced](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/codeql.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/codeql.yml) |
| Dependabot Updates | [![Dependabot Updates](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/dependabot/dependabot-updates/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/dependabot/dependabot-updates) |
| Nightly Release | [![Nightly Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/nightly.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/nightly.yml) |
| RC Release | [![RC Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/rc.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/rc.yml) |
| Release | [![Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/release.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/release.yml) |
| Repository Mirror | [![Repository Mirror](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/repo-mirror.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/repo-mirror.yml) |
| Visual Studio Templates Release | [![Visual Studio Templates Release](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/templates-release.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/templates-release.yml) |
| Unit Tests (Alpha) | [![Unit Tests](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/unit-tests.yml/badge.svg)](https://github.com/Krypton-Suite/Standard-Toolkit/actions/workflows/unit-tests.yml) |

=======

## Documentation

The online help will give an overview of what the toolkit is capable of.

[![Online Help](https://img.shields.io/badge/Documentation-Online%20Help-9cf.svg?style=flat-square)](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/index.html)

If you require the full API reference, you can download the latest version by clicking the link below.

[![API Reference](https://img.shields.io/badge/Documentation-API%20Reference-9cf.svg?style=flat-square)](https://github.com/Krypton-Suite/Help-Files/releases)

### Contributing to the Standard Toolkit

If you are interested in contributing to the Standard Toolkit, please read this [article](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Contributing/ContributingGuidelines.html) first.

=======

## Package Support Information

Full information about support can be found in the [Package Support Information](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Support/PackageSupportInformation.html).

### Release Cadence

See [Krypton Toolkit release cadence](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Support/PackageVersionDescriptions.html)

### Package Descriptions

To find out more about the differences between `Nightly`, `Canary`, `RC` and `Stable` packages, please read this [article](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Support/PackageVersionDescriptions.html).

### Installing Pre-Release Versions

Release candidates use the `*.RC` package IDs (`Krypton.Toolkit.RC`, `Krypton.Standard.Toolkit.RC`, …) with a `-rc` version suffix, published from the `gold` branch. The lite pack is `*.RC.Lite`. Include prerelease packages to install them, for example:

```text
dotnet add package Krypton.Toolkit.RC --prerelease
```

To find out how to install `Canary` or `Nightly` versions (separate package IDs), please check out this [article](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Support/HowtoInstallPreReleasePackages.html).

=======

## Supporters

Development of the Krypton Standard Toolkit is supported by these generous organisations:

| [![JetBrains logo.](https://resources.jetbrains.com/storage/products/company/brand/logos/jetbrains.svg)](https://jb.gg/OpenSource) | [![YourKit logo](https://github.com/Krypton-Suite/Documentation/blob/main/Assets/Supporter-Logos/yourkit-logo.png?raw=true)](https://www.yourkit.com/) |
| --- | --- |
| JetBrains provides cutting-edge IDE and developer productivity tools. | YourKit provides a market-leading intelligent [Java Profiler](https://www.yourkit.com/features/) and [.NET Profiler](https://www.yourkit.com/dotnet/features/). |

=======

## Toolkit Example images

Follow the links to see the different objects and layouts that this framework allows you to do: [Toolkit Demos](https://github.com/Krypton-Suite/Standard-Toolkit-Demos)

=======

## Discord Server

[![Join our Krypton Toolkit community Discord server](https://img.shields.io/badge/Discord-Join%20our%20server-7289DA?logo=discord&style=flat-square)](https://discord.gg/CRjF6fY)

=======

<!--# Project & item templates

<a href="https://tinyurl.com/StandardToolkitTemplates" alt="Download project & item templates"><img src="https://img.shields.io/badge/Templates-Download%20project%20%26%20item%20templates-blueviolet?style=flat-square" /></a>

=======-->

## Version History

[![Version History - Changelog](https://img.shields.io/badge/Version%20History-Changelog-brightgreen.svg?style=flat-square)](https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/Documents/Changelog/Changelog.md)

=======

## Breaking Changes

## V120.00 (2027-11-xx - Build 2711 - November 2027)

There are list of changes that have occurred during the development of the V120.00 version

- Implemented, **[Breaking Change]** Move Krypton Log Viewer to `Krypton.Dialogs`
  - `KryptonLogViewer` now lives in the `Krypton.Dialogs` assembly, which is part of the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package. The assembly name and namespace are all changed.
- Implemented, **[Breaking Change]** Move Krypton Exception Dialog to `Krypton.Dialogs`
  - `KryptonExceptionDialog` now lives in the `Krypton.Dialogs` assembly, which is part of the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package. The assembly name and namespace are all changed.
- Implemented [#4723](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4723), **[Breaking Change]** Move Krypton Bug Reporting Dialog to `Krypton.Dialogs`
  - `KryptonBugReportingDialog` and `KryptonGitHubIssueReportDialog` now lives in the `Krypton.Dialogs` assembly, which is part of the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package. The assembly name and namespace are all changed.
- Implemented, **[Breaking Change]** Move the Krypton System Information dialog to `Krypton.Dialogs`
 - `KryptonSystemInformation` now lives in the `Krypton.Dialogs` assembly, which is part of the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package. The assembly name and namespace are all changed.
- Implemented [#4747](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4747), **[Breaking Change]** Move the Krypton AboutBox to `Krypton.Dialogs`
  - `KryptonAboutBox` now lives in the `Krypton.Dialogs` assembly, which is part of the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package. The assembly name and namespace are all changed.
- Implemented [#4748](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4748), **[Breaking Change]** Move the Krypton splash screen to `Krypton.Dialogs`
  - `KryptonSplashScreenManager`, `KryptonSplashScreenManagerData`, and `KryptonSplashStep` now live in the `Krypton.Dialogs` assembly, which is part of the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package. The assembly name and namespace are all changed.
- Resolved, **[Breaking Change]** Release candidate NuGet packages use `*.RC` and `*.RC.Lite` package ids. The version still ends in `-rc`. They are no longer prereleases of the stable package id.
 - Change a prerelease `PackageReference` from `Krypton.Toolkit` to `Krypton.Toolkit.RC`. Lite packs use `Krypton.Toolkit.RC.Lite`. The same suffix applies to the other suite package ids (`Krypton.Ribbon.RC`, `Krypton.Navigator.RC`, `Krypton.Workspace.RC`, `Krypton.Docking.RC`, `Krypton.Standard.Toolkit.RC`).
- Implemented [#4722](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4722), **[Breaking Change]** Move Krypton Screen Color Picker to `Krypton.Drawing`
 - `KryptonScreenColorPicker` and `KryptonColorPicker` now live in the `Krypton.Drawing` assembly, which is part of the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package. The assembly name and namespace are all changed.
 - Moved `KryptonCustomThemeBuilder` and `KryptonCustomThemeGenerator` to `Krypton.Drawing`. The assembly name and namespace are all changed.
- Implemented [#4700](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4700), **[Breaking Change]** Library projects now live under `Source/Krypton Components/Core`, `Design`, and `Utilities`.
  - NuGet package ids, namespaces, and assembly names are unchanged.
  - A `ProjectReference` that pointed at `Source/Krypton Components/Krypton.<Project>` must insert `Core` (Docking, Navigator, Ribbon, Toolkit, Workspace, Interop, Resources, Themes), `Design` (`*.Design`, Design.Client, Design.Protocol), or `Utilities` (Toolkit.Utilities, Navigator.Utilities, UpdateHelper, JumpList, Charting, Gauges, Drawing, Dialogs).
  - `Krypton.Standard.Toolkit` and `TestForm` stay directly under `Source/Krypton Components`.
- Implemented [#4704](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4704), **[Breaking Change]** Rename `Krypton.Interop` -> `Krypton.Shared`
  - `Krypton.Interop` is now `Krypton.Shared`. The assembly name and namespace are all changed.

## V110.00 (2026-11-30 - Build 2611 - November 2026)

There are list of changes that have occurred during the development of the V110.00 version

- Implemented [#4405](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4405), **[Breaking Change]** Builtin palette family bases now take only a `KryptonColorSchemeBase` constructor (legacy `Color[] schemeColors` overloads removed).
- Pass a `*_BaseScheme` (or other `KryptonColorSchemeBase`) instead of a raw colour array when subclassing `PaletteMicrosoft365Base`, `PaletteOffice2007Base`, `PaletteVisualStudioBase`, or the VS 2022 Light/Dark bases.
- `BaseColors` on those family bases is non-nullable; `_ribbonColors` remains a snapshot via `scheme.ToArray()` for paint/ColorTable paths.
- Implemented [#593](https://github.com/Krypton-Suite/Standard-Toolkit/issues/593), **[Breaking Change]** Use the WinForms Designer Extensibility SDK for .NET
- Out-of-process WinForms designer support for .NET.
- On `net8.0-windows` and later, control designers live in `Krypton.*.Design` (DesignToolsServer) instead of the runtime assemblies. Visual Studio loads them from `lib\{tfm}\Design\WinForms\Server\` in the NuGet package.
- Public designer types (`KryptonNavigatorDesigner`, `KryptonBackstageViewDesigner`, `KryptonDesignerActionItem`, `KryptonNavigatorActionList`) are not in the modern-TFM runtime assemblies. .NET Framework (`net472`/`net48`/`net481`) is unchanged (in-process designers).
- A `ProjectReference` to these libraries does not load OOP designers in Visual Studio. Consume the packed NuGet (a local feed is fine) so `designer.deps.json` includes `Design/WinForms`.
- Do not add `Microsoft.WinForms.Designer.SDK` to application projects; it is design-time only.
- Implemented [#3854](https://github.com/Krypton-Suite/Standard-Toolkit/issues/3854), Removed unused duplicate utility types.
  - Ribbon now uses the public Toolkit `BiDictionary`.
  - Workspace uses Interop `PI.WM_.CONTEXTMENU` instead of a local `PI` stub.
  - `Krypton.Toolkit.Utilities` uses Interop nullable polyfills instead of a second `AllowNullAttribute.cs`.
  - Toast graphics helpers call Toolkit `GraphicsExtensions` for image scaling and imageres extraction.
  - **[Breaking Change]** Removed unused Toolkit copies of file-system list/tree views, countdown button, and their Values types. Use the `Krypton.Toolkit.Utilities` controls (`KryptonFileSystemListView`, `KryptonFileSystemTreeView`, `KryptonCountdownButton`).
- Implemented [#4230](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4230), **[Breaking Change]** A new theme system
  - Extra builtin palettes moved to `Krypton.Themes`, with auto-discovery and selector enable/disable.
  - `Krypton.Toolkit` keeps Professional, Sparkle Blue/Orange/Purple, plus Office 2007/2010/Microsoft 365 Blue, Silver, and Black. Other builtin palettes load from `Krypton.Themes.dll` when it is present (`KryptonManager.AutoDiscoverThemes`).
  - Hide families or individual `PaletteMode` values from theme combos via `KryptonThemeAvailability`. `PaletteMode` values are unchanged.
  - Extra palette singleton properties on `KryptonManager` now return `PaletteBase` (concrete extra types live in `Krypton.Themes`).
  - If `Krypton.Themes.dll` is not present, extra `PaletteMode` values paint as Microsoft 365 Blue instead of throwing (`KryptonThemeCatalog.MissingThemeFallback`).
  - The `Krypton.Standard.Toolkit` NuGet package includes `Krypton.Themes`. Apps that reference Toolkit only get core themes unless they add `Krypton.Themes`.
  - Materialize Blue, Materialize Light Blue, and Silver Dark Alternate palettes ship in `Krypton.Themes` (family `Materialize`).
  - Theme chrome and UAC shield artwork follow `KryptonThemeChromeKind` / `KryptonThemeShieldIconStyle` on the catalog descriptor, so new extra palettes do not need Toolkit `PaletteMode` switch arms.
  - Extra `KryptonManager.Palette*` singleton accessors are obsolete; use `GetPaletteForMode(PaletteMode)` instead.

- Implemented [#4225](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4225), **[Breaking Change]** `KryptonRadialMenu` followups
  - `Items` can now be found under `Values.Items` (and `Items` is now `Obsolete`) so the collection can be shared with a `KryptonRadialMenuControl` host.

- Implemented [#4135](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4135), **[Breaking Change]** Move all `Global*` classes into `Krypton.Interop`
  - Toolkit specific constant values and variables are now stored in `ToolkitStaticConstants` and `ToolkitGlobalVariables` in the `Krypton.Toolkit` namespace
  - Libary wide constant values, functions and variables are now stored in `SharedStaticConstants`, `SharedStaticFunctions` and `SharedGlobalVariables` in the `Krypton.Interop` namespace

- Implemented [#3890](https://github.com/Krypton-Suite/Standard-Toolkit/issues/3890), Different knob styles for `KryptonToggleSwitch`
  - Added selectable knob styles for `KryptonToggleSwitch`, including classic, gradient, flat, radial, ring, bevel, rounded-square, square, grip, chevron, indicator, thin-track, pill, and metallic rendering.
  - Added optional track check/cross icons via `ToggleSwitchValues.ShowTrackIcons`.
  - Added optional knob pulse animation via `ToggleSwitchValues.Pulse` (`Enable`, `Speed`, `Intensity`).
  - Chevron knob glyph size is configurable via `ToggleSwitchValues.Chevron.GlyphSize`; optional knob gradient uses `ToggleSwitchValues.Gradient`.
  - Added optional tint colours via `ToggleSwitchValues.Colors.TintColors` (`Enable`, `OnTint`, `OffTint`, `Intensity`), plus optional glyph tints (`EnableGlyphs`, `TintColor1`, `TintColor2`).
  - **[Breaking Change]** `ToggleSwitchValues` colour, gradient, pulse, and chevron settings are grouped under expandable `Colors`, `Gradient`, `Pulse`, and `Chevron` objects. Obsolete pass-through properties remain for migration.

- Resolved [#3826](https://github.com/Krypton-Suite/Standard-Toolkit/issues/3826), Null reference in `KryptonToggleSwitch` when the global palette changes
  - **[Breaking Change]**: The `Checked` property has been moved from `KryptonToggleSwitch` to `KryptonToggleSwitchValues`. Please update your code accordingly.

- Implemented [#3455](https://github.com/Krypton-Suite/Standard-Toolkit/issues/3455), **[Breaking Change]** Rename `Krypton.Toolkit.Utilities` to `Krypton.Toolkit.Utilities` (project folder, `Krypton.Toolkit.Utilities.csproj`, assembly name, root namespace, and all types). Aligns naming with `Krypton.Navigator.Utilities`. Update `using` directives, fully qualified type names, `ProjectReference` paths, and any tooling or CI paths that pointed at `Krypton.Toolkit.Utilities`. The aggregate `Krypton.Standard.Toolkit` package now ships `Krypton.Toolkit.Utilities.dll` instead of `Krypton.Toolkit.Utilities.dll`.

- Implemented [#3177](https://github.com/Krypton-Suite/Standard-Toolkit/issues/3177), **[Breaking Change]** Move `KryptonAboutBox` to `Krypton.Toolkit.Utilities`
  - **Note:**: The `KryptonAboutBox` class has been moved from the `Krypton.Toolkit` namespace to the `Krypton.Toolkit.Utilities` namespace. Please update your using directives accordingly.
  - You can find the `KryptonAboutBox` class in the `Krypton.Toolkit.Utilities` assembly, which is part of the `Krypton.Standard.Toolkit` NuGet package.

- Implemented [#2858](https://github.com/Krypton-Suite/Standard-Toolkit/issues/2858), **[Breaking Change]:** Move `KryptonCommandLink` buttons to `Krypton.Toolkit.Utilities`
  - **Note:**: The `KryptonCommandLinkButton` class has been moved from the `Krypton.Toolkit` namespace to the `Krypton.Toolkit.Utilities` namespace. Please update your using directives accordingly.
  - It is now located in the `Krypton.Toolkit.Utilities` assembly, which is part of the `Krypton.Standard.Toolkit` NuGet package.

- Implemented [#2808](https://github.com/Krypton-Suite/Standard-Toolkit/issues/2808), Move `KryptonToastNotification` feature to `Krypton.Toolkit.Utilities`
  - **Note:**: The `KryptonToastNotification` class has been moved from the `Krypton.Toolkit` namespace to the `Krypton.Toolkit.Utilities` namespace. Please update your using directives accordingly.
  - It is now located in the `Krypton.Toolkit.Utilities` assembly, which is part of the `Krypton.Standard.Toolkit` NuGet package.
  - The `KryptonToastNotification` public API has also been renamed to `KryptonToast` to better reflect its purpose. It is recommended to update any references to the old class name in your codebase to ensure compatibility with the new version.

- Implemented [#2762](https://github.com/Krypton-Suite/Standard-Toolkit/issues/2762), Move the public facing version of `KryptonExceptionDialog` to `Krypton.Toolkit.Utilities`
  - **Note:**: The `KryptonExceptionDialog` class has been moved from the `Krypton.Toolkit` namespace to the `Krypton.Toolkit.Utilities` namespace. Please update your using directives accordingly.
  - It is now located in the `Krypton.Toolkit.Utilities` assembly, which is part of the `Krypton.Standard.Toolkit` NuGet package.

## V100.00 (2025-11-24 - Build 2511 - November 2025)

There are list of changes that have occurred during the development of the V100.00 version

- Implemented [#984](https://github.com/Krypton-Suite/Standard-Toolkit/issues/984), `KryptonForm` using `SizeGripStyle` for grippie.
  - **Note:** This contains a breaking change for **custom** themes as it introduces a new abstract method:
 `public abstract Image? GetSizeGripImage(RightToLeft isRtl);`
 so that themes can return a size grip image (or null).

- Implemented [#2328](https://github.com/Krypton-Suite/Standard-Toolkit/issues/2328), Set the baseline support to .NET Framework 4.7.2
  - **Note:** This is a breaking change, as the minimum supported version of .NET Framework has been raised from 4.6.2 to 4.7.2.
- Resolved [#240](https://github.com/Krypton-Suite/Standard-Toolkit/issues/240), **[Breaking Change]** `KryptonRichTextBox` Why is it not possible to have the `ButtonSpecs` aligned to the top of a control
  - `ButtonSpecs` have been removed from the `KryptonRichTextBox`
  - Use another layout to align in the designers
- Resolved [#1212](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1842), **[Breaking Change]** `KColorButton` 'drop-down' arrow should be drawn
  - Create Scaled Drop Glyph and use for colour button and comboDrops
  - Remove the `PaletteRedirectDropDownButton`
  - Remove `KryptonPaletteImagesDropDownButton`
  - **Breaking Change**: Remove `DropDownButtonImages` from designers
  
### Support for .NET FrameWork 4.6.2, 4.7 & 4.7.1

As of version 100, support for .NET FrameWork 4.6.2, 4.7 & 4.7.1 has been dropped, due to lack of native support for high DPI.

## V95.00 (2025-02-01 - Build 2502 - February 2025)

- Resolved [#1212](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1842), **[Breaking Change]** `KColorButton` 'drop-down' arrow should be drawn
  - Create Scaled Drop Glyph and use for colour button and comboDrops
  - Remove the `PaletteRedirectDropDownButton`
  - Remove `KryptonPaletteImagesDropDownButton`
  - **Breaking Change**: Remove `DropDownButtonImages` from designers

## V90.00 (2024-11-12 - Build 2411 - November 2024)

There are list of changes that have occurred during the development of the V90.00 version

- [#632](https://github.com/Krypton-Suite/Standard-Toolkit/issues/632), **[Breaking Change]** `KryptonPropertyGrid` should have a customisable back colour.
  - `KryptonPropertyGrid` now uses the State### sets like the rest of the controls.
  - Any build breaks in the designers can just be deleted, as the the colouring will be done by the `State####` equivalents
- [#1435](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1435), **Breaking Change** Take KMB back to the Winform override (Remove Checkbox etc)
- and [#1432](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1432), **Breaking Change placeholder** Copy `KryptonMessageBox` to `KryptonMessageBoxDep`
  - The introduction of new Parameters elements to the `KryptonMessageBox` is now supported in the `KryptonMessageBoxDep` class
  - This is so that the `KryptonMessageBox` gets back to being a drop in replacement for the WinForm `MessageBox`
  - And a start of the introduction of the `KryptonMessageDialog` implementation of the UWP `MessageDialog`
- [#1424](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1424), **Breaking Change** `KryptonMessageBox` does not obey tab characters like `MessageBox`
  - The optional `ContentAlignment` for a `KryptonMessageBox.Show` command is no longer possible.
- [#1356](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1356), AppButton colours don't change while switching themes
  - See <https://github.com/Krypton-Suite/Standard-Toolkit/issues/1356#issuecomment-2039412890>
  - `RibbonAppButton` has become `RibbonFileAppButton`
  - Addition `RibbonFileAppTab` to hold the tab text (Defaults to `File`)
  - Colours for the `FileAppTab` have been moved into the `StateCommon` area
- [#1206](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1206), Remove the `Font Size` (as it is already covered by the actual font !)
- [#1224](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1224), Move `GlobalPaletteMode` into `GlobalPalette` and rename
  - BaseFont is now part of the KryptonManager class, and will override the applied palette font(s)
  - `CustomPalette` must be derived from the `KryptonCustomPaletteBase` class
  - `BasePaletteMode` has been removed from `KryptonCustomPaletteBase` class
- [#124](https://github.com/Krypton-Suite/Standard-Toolkit/issues/124), When setting AllowFormChrome = false, then the Form Bar should still be Theme rendered
  - `AllowFormChrome` has been removed and replaced with `UseThemeFormChromeBorderWidth` to better explain what it is doing
  - It means that a theme can get closer to "Material Design", and that the Title bar can still be themed (And rounded)
- [#215](https://github.com/Krypton-Suite/Standard-Toolkit/issues/215), `KryptonTreeView` Multi Node Select
  - Designer values named `State####Pressed` have changed to `State#####MultiSelect` to reflect usage
  - New ReeView Designer value `MultiSelect` allows drawing of selected items and retrieval via `CheckedNodes`
- [#1268](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1268),  Many Krypton Controls have a `CornerRoundingRadius` that overrides the State#### Node Rounding values. Please remove!
  - `CornerRoundingRadius` overrides **ONLY** the `StateCommon.Border.Rounding` which is incorrect.
  - All `CornerRoundingRadius` have been removed
- [#1269](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1269),  Remove AllowFormIntegrate to give consistent experience on all supported OS's
  - Please check the images in the issue.
  - To fix: just remove `AllowFormIntegrate` from your deisgner files
- [#1266](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1266), Since V 5.400, the QAT button is supposed to perform the close, therefore the Close Form button should not be visible
  - The RibbonAppButton has a new Designer field for setting the "Form Close Visible" to off by default

### Support for .NET 6/7

As of V90.00, support for .NET 6 and 7 has been removed due to their release cadences.

### `KryptonButton` Properties

Some properties previously found in the root such as, `ShowSplitOption`, `UseAsADialogButton`, `UseAsUACElevationButton` and `UACShieldIconSize` are now located in the `Values` section.

### API Changes

If using `KryptonAboutToolkit`, please note that this has been superceded by `KryptonAboutBox`. Or if you use `KryptonThemeBrowserForm`, it has now been moved to `KryptonThemeBrowser` as the public facing API.

### `KryptonInputBox`

The `KryptonInputBox` now uses the new `KryptonInputBoxData` API, to handle data.

### Building the Toolkit

As of V90.00 support for longer path names **will** need to be enabled if you want to build the toolkit yourself. For more details on how to do this, please follow the instructions in the [long path names configuration guide](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Contributing/AllowingforLongerPathandFileNames.html).

Quick options from the repository root:

- **Solution build:** `dotnet build "Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.sln" -c Debug` (see [AGENTS.md](AGENTS.md) for TestForm and preset script notes).
- **Interactive scripts:** `run.cmd` (build, pack, and unit tests) or the channel scripts under `Scripts/VS2022/` (and related folders). The **Run unit tests** menu runs the NUnit suite (`net472`, Debug) and the CI PowerShell assert scripts.
- **ModernBuild (optional):** keyboard-driven build, pack, and NuGet workflows — see [Scripts/ModernBuild/README.md](Scripts/ModernBuild/README.md).

=======

## Known Issues & Workarounds

- [#1109](https://github.com/Krypton-Suite/Standard-Toolkit/issues/1109) - KryptonPropertyGrid 'jagged' text
  - Some controls can display `Jagged text` when drawing. (i.e. ComboBox contents / PropertyGrid / Extended controls )
  This is due to the usage of the Legacy API `Application.SetCompatibleTextRenderingDefault` having a value of `true`. Please set it to false.

- [#665](https://github.com/Krypton-Suite/Standard-Toolkit/issues/665) - Workaround add `net48` or `net481` to your `<TargetFrameworks>` if using .NET 8 or newer.

- .NET 6/7 Designer issues - If you are experiencing designer issues with your project, please refer to [this](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Support/DesignerFix.html) for more information

- ***URGENT:*** If anyone experiences "Double events" such as the one found in [issue #666 about double events](https://github.com/Krypton-Suite/Standard-Toolkit/issues/666), please can you report it ASAP, so that they can be investigated. Thanks!

=======

## Introduction

The Krypton Suite contains user interface components designed to make it quick and easy for developers to create professional looking applications. It provides the essential building blocks needed to create a consistent look and feel across all your products. You can use the built-in palettes to achieve the same appearance as industry standard applications such as Microsoft Office `2007/2010/2013` & Microsoft 365, Visual Studio 2010. Alternatively you can create your own custom palettes to create a completely unique user interface. The Krypton Suite consists of five products called ***Krypton Toolkit***, ***Krypton Ribbon***, ***Krypton Navigator***, ***Krypton Workspace*** and ***Krypton Docking***.

## What is this Repository About?

- Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, tobitege &
Ahmed-Abdelhameed have been fixing and adding more capabilities to this toolkit.
- There is also an Extensions project, which takes these base controls and add more useful complete controls (Currently outside the scope of this help). To find out more about the Extended Toolkit, please visit the [Extended Toolkit repository](https://github.com/Krypton-Suite/Extended-Toolkit)
- All .Net Versions from 4.8.2 are catered for (interim releases, i.e. releases in-between Long Term Support (LTS) versions of .NET will **only** be supported for the duration of that particular version, usually 24 months.)
- New versions of NuGet packages can be obtained via the [Krypton Suite NuGet profile page](https://www.nuget.org/profiles/Krypton_Suite), or via your package manager by searching `Krypton.`.
- New, major versions are released annually, with patches if needed released throughout that period (for example, V100 shipped November 2025). See the [changelog](Documents/Changelog/Changelog.md) for current work.
- For tips on how to build the toolkit for yourself, please read the following [article](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Contributing/HowtoBuild.html). Repository-specific commands and tooling are summarized in [AGENTS.md](AGENTS.md) and [Scripts/ModernBuild/README.md](Scripts/ModernBuild/README.md).

## Contributing to this project

If you want to contribute to this project, please follow [these](https://krypton-suite.github.io/Standard-Toolkit-Online-Help/Source/Help/Output/articles/Contributing.html) guidelines. All contributions are welcome!

## Individual Components

### Krypton Toolkit

The Krypton Toolkit provides a set of basic user interface components for free. You can distribute the signed Krypton Toolkit assembly without charge or royalty with your own products. The Krypton Toolkit is great resource for speeding up development of professional looking applications. It works in tandem with the **MenuStrip**, **StatusStrip** and **ToolStrip** controls that come with .NET Framework controls. Using the Krypton Toolkit you can create a great looking application in just minutes.

![Example of Krypton Toolkit Form](https://github.com/Krypton-Suite/Documentation/blob/main/Assets/Standard-Toolkit/KryptonToolkitExampleForm.gif?raw=true)

![Example of Krypton Toolkit Group](https://github.com/Krypton-Suite/Documentation/blob/main/Assets/Standard-Toolkit/KryptonToolkitExampleGroup.gif?raw=true)

![Example of Krypton Toolkit Progress Bar](https://github.com/Krypton-Suite/Documentation/blob/main/Assets/Standard-Toolkit/KryptonToolkitProgressBarExample.gif?raw=true)

### Krypton Ribbon

The Krypton Ribbon is designed to mimic the look, feel and operation of the ribbon control seen in the Microsoft Office `2007/2010/2013/365` applications such as Word and Excel. It provides advanced capabilities including the quick access toolbar, contextual tabs and auto shrinking groups. With rich design time support and sample code you can be up and running with the ribbon in no time at all. It integrates with the Krypton Toolkit architecture to ensure a consistent look and feel.

![Example of Krypton Ribbon](https://github.com/Krypton-Suite/Documentation/blob/main/Assets/Standard-Toolkit/KryptonRibbonExample.gif?raw=true)

### Krypton Navigator

The Krypton Navigator is a user interface control that provides the user with a variety of ways to navigate around a set of pages. Think of it as a traditional TabControl on steroids. It has many different modes of operation allowing you to achieve exactly the right operation for your application. It integrates with the Krypton Toolkit architecture to ensure a consistent look and feel.

![Example of Krypton Navigator](https://github.com/Krypton-Suite/Documentation/blob/main/Assets/Standard-Toolkit/KryptonNavigatorExample.gif?raw=true)

### Krypton Workspace

The Krypton Workspace allows a document area to be created that the user can customise by dragging and dropping pages into new positions. Similar to the Visual Studio document area but with far greater flexibility and functionality. Each cell within the workspace uses an instance of the Krypton Navigator allowing a wide range of options for organising and displaying pages. It integrates with the Krypton Toolkit architecture to ensure a consistent look and feel.

![Example of Krypton Workspace](https://github.com/Krypton-Suite/Documentation/blob/main/Assets/Standard-Toolkit/KryptonWorkspaceExample.gif?raw=true)

### Krypton Docking

The Krypton Docking set of components allow the user to drag and drop docking pages into new locations in order to customise the organisation of the application content. It allows this in a way similar to that of Visual Studio 2008/2010. Each docking area uses an instance of the Krypton Workspace allowing a wide range of options for organising and displaying pages. It integrates with the Krypton Toolkit architecture to ensure a consistent look and feel.

![Example of Krypton Docking](https://github.com/Krypton-Suite/Documentation/blob/main/Assets/Standard-Toolkit/KryptonDockingExampleCustomised.gif?raw=true)

## Visitors

<a href="https://info.flagcounter.com/zoqT"><img src="https://s01.flagcounter.com/map/zoqT/size_l/txt_000000/border_CCCCCC/pageviews_0/viewers_0/flags_0/" alt="Free counters!" border="0"></a>
