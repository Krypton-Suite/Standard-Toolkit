# NUnit suite

Automated tests live here. The framework is NUnit. There is no xUnit or MSTest project.

Test Explorer in `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx` discovers these projects. `Source/Unit Tests/Krypton.UnitTests.slnx` is the `dotnet test` entry point. Production projects do not reference test projects.

## Why net472

Visual Studio 2022 Full MSBuild builds the `net4x` assemblies. A test project on `net10.0` or `net10.0-windows` cannot bind to that output. Every project in this folder targets `net472` only. Output stays under each project's `bin`. It is not redirected into `Bin\`.

`Source/Unit Tests/Directory.Build.props` imports the repository root props and stops the parent walk, so the Krypton Components multi-TFM props are not applied. `Directory.Build.targets` adds the test packages when the project name ends with `.Tests`:

| Package | Version |
| --- | --- |
| NUnit | 4.6.1 |
| NUnit3TestAdapter | 5.0.0 |
| Microsoft.NET.Test.Sdk | 17.14.0 |
| NUnit.Analyzers | 4.7.0 |
| coverlet.collector | 6.0.4 |

There is no `Directory.Packages.props`. `Krypton.Test.Common` is not a test project. It references NUnit 4.6.1 because `KryptonTestFixture` uses `[SetUp]` and `[TearDown]`. `Krypton.Test.WinForms` references NUnit.WinForms 4.2612.29, which needs that NUnit version. `net472` uses the package's `net462` asset.

## Layout

| Path | Role |
| --- | --- |
| `Shared/Krypton.Test.Common` | Palette reset, XML text capture, temporary directory |
| `Shared/Krypton.Test.WinForms` | Hidden `KryptonForm` host, NUnit.WinForms testers for Krypton controls, bounded `DoEvents` until a handle exists, `DrawToBitmap`, parent/child direction builder |
| `Core/*.Tests` | Toolkit, Docking, Navigator, Ribbon, Workspace |
| `Utilities/*.Tests` | The utility libraries that already had test projects |
| `Integration/Krypton.WinForms.Integration.Tests` | STA scenarios, including `InteractiveDesktop` mouse, keyboard, and touch fixtures |
| `Integration/Krypton.RightToLeft.Tests` | Direction, layout, rendering size, form hit-testing, compliance inventory |
| `RightToLeft/COMPLIANCE.md` | Inventory copied to the RTL test output |

Categories are `Unit`, `Integration`, `RightToLeft`, `InteractiveDesktop`, and `Touch`.

## Commands

```powershell
dotnet test ".\Source\Unit Tests\Krypton.UnitTests.slnx" -c Debug -f net472
dotnet test ".\Source\Unit Tests\Core\Krypton.Toolkit.Tests\Krypton.Toolkit.Tests.csproj" -c Debug -f net472
dotnet test ".\Source\Unit Tests\Krypton.UnitTests.slnx" -c Debug -f net472 --filter "TestCategory=RightToLeft"
dotnet test ".\Source\Unit Tests\Krypton.UnitTests.slnx" -c Debug -f net472 --filter "TestCategory=Integration"
dotnet test ".\Source\Unit Tests\Integration\Krypton.WinForms.Integration.Tests\Krypton.WinForms.Integration.Tests.csproj" -c Debug -f net472 --filter "TestCategory!=InteractiveDesktop"
dotnet test ".\Source\Unit Tests\Integration\Krypton.WinForms.Integration.Tests\Krypton.WinForms.Integration.Tests.csproj" -c Debug -f net472 --filter "TestCategory=InteractiveDesktop"
dotnet test ".\Source\Unit Tests\Integration\Krypton.WinForms.Integration.Tests\Krypton.WinForms.Integration.Tests.csproj" -c Debug -f net472 --filter "TestCategory=Touch"
```

`run.cmd` → **Run unit tests** runs these same Debug `net472` commands: the full solution, `TestCategory!=InteractiveDesktop`, RightToLeft, Integration, Toolkit only, and `DesignerSerializationDefaultsTests`.

## Debugging

Open the VS2022 suite solution, build Debug, and use Test Explorer. The adapter is NUnit3TestAdapter. A breakpoint in a test method binds when that test runs. Projects that construct controls are marked `[assembly: Apartment(ApartmentState.STA)]`.

## What the fixtures cover

- Toolkit: `CommonHelper` padding, borders, contrast, and RTL index helpers; `PaletteRedirect` target chain; `BiDictionary`; `KryptonCustomPaletteBase` colour table, `ShouldSerializeBasePalette`, and XML export/import; palette file formats; theme catalog (loaded Themes only); translations; theme preview; tool-strip contrast; tag input; radial menu; command-link arrow; ribbon overflow; split button; button Space; async dialog APIs; context-menu images; disabled caption colours; button-spec display text; collection-editor taskbar; interactive tooltip API; bug-report body; designer serialization of a fresh toolbox control (`DesignerSerializationDefaultsTests`).
- Docking: named manager XML round trip, name mismatch, truncated XML, workspace remove, drag-target first match, and Escape cancel. `DragFeedback.Start` is not called.
- Navigator: page add, insert, remove, reorder, and selection; caption-tab tear-out and remerge without a mouse.
- Ribbon: tab order, selected tab, group visibility, removing the selected tab, translations, and caption palette.
- Workspace: two-cell round trip on the same workspace, empty load leaving one visible cell, malformed XML.
- Utilities: animation functions, update-job JSON via reflection (`UpdateJob` is internal), jump-list defaults, tab-group XML, screen-colour-picker strings, file-operation enums, timeline items, gauge ranges, speed-graph capacity, splash manager, log redaction, tag input, system-information API, and navigator taskbar groups.

## Integration limits

`Krypton.WinForms.Integration.Tests` creates a hidden form, calls `CreateControl` / `CreateHandle`, and applies Office 2007 Blue and Office 2007 Black. Those palettes live in Toolkit. Microsoft 365 Black lives in Themes and is not required for this project.

The default run does not send pointer, keyboard, or touch input. CI uses `TestCategory!=InteractiveDesktop`. Interactive tests live in `Krypton.WinForms.Integration.Tests` and skip when the desktop or touch injection is unavailable. A skip is not a pass.

NUnit.WinForms finds a control by `Name`. `KryptonButtonTester.Click` still calls `PerformClick` when the button is visible and enabled, which runs `OnClick`. Interaction fixtures show a `KryptonForm`, parent controls on `InternalKryptonPanel`, and drive `MouseController`, `KeyboardController`, and `TouchController`. Keyboard helpers target the inner edit, list, tree, or combo when the Krypton wrapper hosts one. NUnit.WinForms 4.2612.29 has no mouse-wheel API. Left-button press/release uses `SendMessage`. `KeyboardController.UseOn` selects all text on `TextBoxBase`. The `^` Control modifier did not apply on this package, and mouse plus keyboard cannot be combined, so Ctrl+C/X/Z/Y stay skipped with that reason. Touch pinch/rotate skip when Windows rejects the injected frame. The old NUnitForms package targeted NUnit 2 and is not used.

## LTR/RTL

`RightToLeft/COMPLIANCE.md` lists every public `Control` subclass found in Toolkit, Navigator, Ribbon, Workspace, and Docking. `ComplianceMatrixTests` fails if a discovered control has no row. Every row is `Pass` or `NotApplicable`. Eight controls keep a stronger note from `DirectionTests`. The rest of the hostable controls pass the shared contract in `InventoryDirectionTests`: resolved `RightToLeft` (`No`, `Yes`, and `Inherit`), `PerformLayout`, and `DrawToBitmap` matching the client size. That pass is not a claim that chrome is mirrored. Forms, grid editing controls, scrollbar skins, `KryptonWebBrowser`, and types with no public parameterless constructor are `NotApplicable`.

WinForms returns the resolved `RightToLeft` value. A child set to `Inherit` reports the parent direction. An unparented `Inherit` reports `No`.

The workspace test checks horizontal packing, vertical order, XML child order, and the cell close-button side. The form test checks `ScreenToWindow`, the close-button side, and `GetWindowRgn` on the physical left and right chrome.

No production renderer was changed. The tests that ran did not show wrong bounds, a wrong hit side, or clipped content.

## Gaps

- No projects for Themes, Resources, Shared, Interop, or Design. `MacOSPaletteExporter` is not tested.
- Charting, gauges, drawing, dialogs, and graphs are covered at the public deterministic API that is not a painted gesture. Construction and default values are tested. Paint, audio, and drag are not.
- `NavigatorTabGroupCollection` null rejection is not asserted. A null add through the PowerShell binder took down the process during investigation, so the fixture checks order and XML only.
- `UnitTest-ThemeCatalog.ps1` and `UnitTest-ResourcesFallback.ps1` stay `include`. Their NUnit fixtures do not hide `Krypton.Themes.dll` or rename `Krypton.Resources.dll`.
- `UnitTest-SystemInformationUi.ps1` stays `include`. `SystemInformationUiTests` ignores when the details grid stays empty.
- `UnitTest-ShowDialogFormChrome.ps1` stays `include`. `ShowDialogFormChromeTests` covers the chrome checks. The script still asserts the Bug4584 demo host is visible.
- `UnitTest-RibbonDetachable.ps1` and `UnitTest-TreeViewMultiSelect.ps1` stay `include`.
- `UnitTest-UnitTestInfrastructure.ps1` stays `include`. It is the marker contract.
- `UnitTest-AsyncFormApis.ps1` stays `exclude`. `AsyncFormApiTests` covers net472. The net9+ check needs `pwsh`.
- Assertion scripts whose fixtures passed were removed from `Scripts/UnitTests/`.
- Visual Studio 2022 is not installed on this machine. See `Verification.md`.
