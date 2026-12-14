# Verification

Recorded from local commands on 1 December 2026. A result that was not run is marked **not executed**. `InteractiveDesktop` tests are **skipped**, not passed.

## Projects

Test and helper projects are in `Source/Unit Tests` and in `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx` (Core, Utilities, Shared, Integration). `Krypton.UnitTests.slnx` is the `dotnet test` entry point. Every project targets `net472`.

## Coverage and gaps

`dotnet test` with `TestCategory!=InteractiveDesktop` passed 177 tests and skipped 1 (`SystemInformationUiTests`, empty WMI grid). A separate `TestCategory=InteractiveDesktop` run skipped 2 (detached scrollbar drag, docking drag-and-drop). Exit code 1 on that second command is the projects that had no matching tests, not a failed assertion. The integration assembly itself reported `Skipped! 2`.

Gaps that this run does not close:

- Themes, Resources, Shared, Interop, Design, and `MacOSPaletteExporter` have no test project.
- Charting, gauges, drawing, dialogs, and graphs are covered at construction, defaults, and small public APIs. Paint, audio, and pointer gestures are not.
- `NavigatorTabGroupCollection` null rejection is not asserted.
- `UnitTest-ThemeCatalog.ps1` and `UnitTest-ResourcesFallback.ps1` stay `include`. The fixtures do not hide `Krypton.Themes.dll` or rename `Krypton.Resources.dll`.
- `UnitTest-SystemInformationUi.ps1`, `UnitTest-ShowDialogFormChrome.ps1`, `UnitTest-RibbonDetachable.ps1`, and `UnitTest-TreeViewMultiSelect.ps1` stay `include`. `ShowDialogFormChromeTests` covers the chrome checks. The script still asserts the Bug4584 demo host is visible.
- `UnitTest-UnitTestInfrastructure.ps1` stays `include`. It is the marker contract.
- `UnitTest-AsyncFormApis.ps1` stays `exclude`. `AsyncFormApiTests` covers net472. The net9+ check needs `pwsh`.

## PowerShell classification

| Class | Count of named scripts | Marker |
| --- | --- | --- |
| Removed after the fixture passed | 30 assertion scripts. `Scripts/UnitTests/README.md` names the fixtures. | deleted |
| Partial port | 6: theme catalog, resources fallback, system-information UI, show-dialog demo host, ribbon detachable, tree-view multi-select | `include` |
| Marker contract | 1: `UnitTest-UnitTestInfrastructure.ps1` | `include` |
| Still `exclude` because the fixture does not replace the script | 2: `UnitTest-DesignerSerializationDefaults.ps1` (manual `Bin\` audit), `UnitTest-AsyncFormApis.ps1` (net9+ via `pwsh`) | `exclude` |
| Retain (screenshots, hosts, probes, converters, timing) | every `Invoke-*`, `Start-*`, `Get-*`, `Probe-*`, `Convert-*`, `Restore-*`, plus startup timing, tooltip GIF, VU meter, banner pulse, and `UnitTestCommon.ps1` | unchanged |

The 30 assertion scripts whose fixtures passed were deleted.

## LTR/RTL

`Krypton.RightToLeft.Tests`: 16 passed, 0 failed, 0 skipped. That includes `InventoryDirectionTests` and the form `GetWindowRgn` and workspace cell close-button checks in `DirectionTests`.

`COMPLIANCE.md` has no `NotAssessed` rows. Eight controls keep a stronger note. Every other public control that the shared fixture can parent is `Pass` for the shared contract (resolved `RightToLeft`, `PerformLayout`, `DrawToBitmap` size). Forms, grid editing controls, scrollbar skins, `KryptonWebBrowser`, and types with no public parameterless constructor are `NotApplicable`. This is not a claim that chrome is mirrored. No production renderer was changed. The tests did not show wrong bounds, a wrong hit side, or clipped content.

## CI

`.github/workflows/unit-tests.yml` keeps the PowerShell job and adds `nunit-core`, `nunit-utilities`, `nunit-winforms`, and `nunit-rtl` on `windows-2025-vs2026`. Each uploads TRX with `if: always()`. Coverlet runs on `nunit-core` only. WinForms and LTR/RTL use `TestCategory!=InteractiveDesktop`. Path filters include `Source/Unit Tests/**`.

`.github/workflows/designer-serialization-defaults.yml` runs `DesignerSerializationDefaultsTests` because that fixture passed locally.

`actionlint`: **not executed** (not assumed installed). The new jobs were checked against the existing job's runner, `actions/setup-dotnet@v6`, and `actions/upload-artifact@v7` with `if: always()`.

A live GitHub Actions run: **blocked**. `gh.exe` is not on `PATH` and is not in the usual GitHub CLI install folders. The workflow was not dispatched.

## Docs

Updated: `AGENTS.md` Testing Guidelines and Unit Test Scripts, `Scripts/UnitTests/README.md`, this folder's `README.md`, `RightToLeft/COMPLIANCE.md`, `Documents/Changelog/Changelog.md` (#4251 and #4720). Thirty assertion scripts whose fixtures passed were removed from `Scripts/UnitTests/`. `README.md` Breaking Changes was not changed. No TestForm demo, no Standard-Toolkit-Demos example, and no `Documents/Development` guide.

## Command results

| Command | Result |
| --- | --- |
| `dotnet test Source/Unit Tests/Krypton.UnitTests.slnx -c Debug -f net472` | **Superseded.** An earlier run on the same day passed 118 and skipped 2. The filtered run below is the current suite. |
| same, `--filter TestCategory=RightToLeft` | **Passed.** Exit 0. `Krypton.RightToLeft.Tests` 15 passed. Other projects reported no matching tests. |
| same, `--filter TestCategory=Integration` | **Passed.** Exit 0. 7 passed, 2 skipped (`InteractiveDesktop`), 0 failed. |
| `dotnet test Source/Unit Tests/Core/Krypton.Toolkit.Tests/Krypton.Toolkit.Tests.csproj -c Debug -f net472` | **Passed.** Exit 0. 35 passed, 0 failed. Includes `DesignerSerializationDefaultsTests`. |
| VS2022 slnx lists the test projects | **Confirmed** by reading the solution (Core, Utilities, Shared, Integration). |
| `dotnet test ... --filter TestCategory!=InteractiveDesktop` | **Passed.** Exit 0. 177 passed, 1 skipped (`SystemInformationUiTests`), 0 failed. |
| `dotnet test ... --filter TestCategory=InteractiveDesktop` | **Skipped.** The integration assembly skipped 2. Other projects reported no match, so the solution exit code was 1. |
| Visual Studio 2022 `devenv.com /Build Debug` | **Blocked.** `vswhere -version "[17.0,18.0)"` returned no product. Installed IDE is Visual Studio 2026 Enterprise (`devenv.com` under `S:\Program Files\Microsoft Visual Studio\18\Enterprise`). That build was not used as a substitute. |
| Visual Studio Test Explorer window | **Not executed.** The window was not opened. |
| VS 2026 `vstest.console.exe` 18.12.0 `/ListTests` on `Krypton.RightToLeft.Tests.dll` | **Passed discovery.** NUnit Adapter 5.0.0.0 listed the RTL fixtures, including `ParameterlessControls_ResolveDirectionAndPaintTheirClient`. This is not the VS 2022 Test Explorer host. |
| `actionlint` | **Not executed.** |
| Live GitHub Actions run | **Blocked.** `gh.exe` was not found. |

Suite stdout for `TestCategory!=InteractiveDesktop` (summary lines only):

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3 - Krypton.Toolkit.Utilities.UpdateHelper.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3 - Krypton.Toolkit.JumpList.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3 - Krypton.Drawing.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4 - Krypton.Gauges.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3 - Krypton.Charting.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4 - Krypton.Graphs.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3 - Krypton.Dialogs.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6 - Krypton.Workspace.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9 - Krypton.Ribbon.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7 - Krypton.Docking.Tests.dll (net472)
Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11 - Krypton.Navigator.Tests.dll (net472)
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13 - Krypton.WinForms.Integration.Tests.dll (net472)
Passed!  - Failed:     0, Passed:    11, Skipped:     1, Total:    12 - Krypton.Toolkit.Utilities.Tests.dll (net472)
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6 - Krypton.Navigator.Utilities.Tests.dll (net472)
Passed!  - Failed:     0, Passed:    16, Skipped:     0, Total:    16 - Krypton.RightToLeft.Tests.dll (net472)
Passed!  - Failed:     0, Passed:    75, Skipped:     0, Total:    75 - Krypton.Toolkit.Tests.dll (net472)
```

## Outstanding

- Install Visual Studio 2022 and run **Build > Build Solution** on `Krypton Toolkit Suite 2022 - VS2022.slnx`. A VS 2026 `devenv.com` build does not replace that step.
- Install `gh` and dispatch `.github/workflows/unit-tests.yml` on this branch with `notify_discord=false`.
- `UnitTest-ThemeCatalog.ps1`, `UnitTest-ResourcesFallback.ps1`, `UnitTest-SystemInformationUi.ps1`, `UnitTest-ShowDialogFormChrome.ps1`, `UnitTest-RibbonDetachable.ps1`, and `UnitTest-TreeViewMultiSelect.ps1` stay `include` until a fixture covers the remaining assertions.
