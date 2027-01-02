# Unit Test Scripts

PowerShell helpers for interactive / UI-automation checks against Debug `TestForm` builds,
plus CI assert scripts named `UnitTest-*.ps1`.

## CI contract (future-proof)

Every `UnitTest-*.ps1` under `Scripts/UnitTests/` (including subfolders) **must** declare one marker
in the first ~80 lines:

```powershell
# UnitTest-CI: include   # discovered and run by Invoke-AllUnitTests / GitHub Actions
# UnitTest-CI: exclude   # interactive or host-dependent; never auto-run
```

Rules:

| Rule | Behaviour |
|------|-----------|
| `include` | Run in CI via `Invoke-AllUnitTests.ps1 -Strict` |
| `exclude` | Skipped; keep for local interactive use |
| Missing marker | **Fails** under `-Strict` / `UNITTEST_CI=1` (forces authors to opt in or out) |
| Zero `include` scripts | **Fails** under `-Strict` |
| Non-`UnitTest-*` helpers | Never auto-run (`Start-*`, `Invoke-*` drag, `Get-*`, `Convert-*`, `UnitTestCommon.ps1`) |

Shared optional parameters for `include` scripts (forwarded by the invoker):

- `-Configuration` (default `Debug`)
- `-TargetFramework` (default `net472`)
- `-BinDir` (optional override)

Exit `0` on success; non-zero on failure. Prefer STA-safe WinForms work; the invoker launches each include script with `powershell -STA`.

Workflow: [`.github/workflows/unit-tests.yml`](../../.github/workflows/unit-tests.yml) (also `workflow_call`-reusable). That workflow also runs the NUnit jobs. Ordinary NUnit WinForms CI uses `TestCategory!=InteractiveDesktop`. Genuine mouse, keyboard, and touch tests run only from [`.github/workflows/unit-tests-interactive.yml`](../../.github/workflows/unit-tests-interactive.yml) (`workflow_dispatch`) or a local interactive desktop:

```powershell
dotnet test ".\Source\Unit Tests\Integration\Krypton.WinForms.Integration.Tests\Krypton.WinForms.Integration.Tests.csproj" -c Debug -f net472 --filter "TestCategory=InteractiveDesktop"
dotnet test ".\Source\Unit Tests\Integration\Krypton.WinForms.Integration.Tests\Krypton.WinForms.Integration.Tests.csproj" -c Debug -f net472 --filter "TestCategory=Touch"
```

Skipped interactive tests are not passes. NUnit is the primary audit. These scripts are diagnostic.

## NUnit classification

Delete an assertion script once an NUnit fixture covering the same assertions has passed. Leave it `include` while any assertion is still only in PowerShell.

| Class | Meaning | Files |
| --- | --- | --- |
| Removed | The fixture passed, so the script was deleted. | Palette files, custom palette, theme preview, tool-strip contrast, tag input, log redaction, splash manager, command-link arrow, ribbon overflow, split button, button Space, system-information API, context-menu image, disabled caption colours, translations, radial menu, button-spec display text, collection-editor taskbar, interactive tooltip API, bug-report body, ribbon caption, navigator remerge, navigator taskbar groups, docking drag targets, dialog DPI, borderless caption, form `GetWindowRgn`, and workspace cell close button. |
| Still `exclude` | The fixture does not replace the script. | `UnitTest-DesignerSerializationDefaults.ps1` (manual audit of `Bin\`; CI runs `DesignerSerializationDefaultsTests`). `UnitTest-AsyncFormApis.ps1` (`AsyncFormApiTests` covers net472; the net9+ check needs `pwsh`). |
| Partial port, marker stays `include` | The NUnit fixture does not cover every assertion. | `UnitTest-ThemeCatalog.ps1` (the hidden-`Krypton.Themes.dll` half is not reproduced; loaded-catalog checks are in `ThemeCatalogTests`), `UnitTest-ResourcesFallback.ps1` (the script renames `Bin\Krypton.Resources.dll`; `ResourcesFallbackTests` checks the already loaded assembly only), `UnitTest-SystemInformationUi.ps1` (`SystemInformationUiTests` ignores when the WMI grid stays empty), `UnitTest-ShowDialogFormChrome.ps1` (`ShowDialogFormChromeTests` covers Sizable and FixedDialog chrome; the `Bug4584` demo host-visible check stays in the script), `UnitTest-RibbonDetachable.ps1`, `UnitTest-TreeViewMultiSelect.ps1` |
| Still `include` | Marker contract. | `UnitTest-UnitTestInfrastructure.ps1` |
| Retain | Screenshots, GIF captures, demo hosts, geometry probes, startup timing, and one-off converters. | Every `Invoke-*`, `Start-*`, `Get-*`, `Probe-*`, `Convert-*`, and `Restore-*` script, plus `UnitTest-StartupTiming.ps1`, `UnitTest-TooltipAnimatedGif.ps1`, `UnitTest-VuMeterMusic.ps1`, `UnitTest-ApplicationUpdaterBannerPulse.ps1`, `UnitTestCommon.ps1`, and `Invoke-AllUnitTests.ps1` |

`Invoke-AllUnitTests.ps1` and `UnitTest-UnitTestInfrastructure.ps1` still enforce the marker contract for the scripts that remain `include`.

Fixtures that replaced a deleted script: `PaletteFileTests`, `CustomPaletteTests`, `ThemePreviewTests`, `ToolStripTextContrastTests`, `TagInputTests` (Toolkit and Utilities), `LogProtectTests`, `SplashScreenManagerTests`, `CommandLinkArrowTests`, `RibbonOverflowGlyphTests`, `SplitButtonTests`, `ButtonSpaceKeyTests`, `SystemInformationApiTests`, `ContextMenuSubMenuImageTests`, `DisabledCaptionGlyphTests`, `ToolkitTranslationsCoverageTests`, `CustomTranslationsCoverageTests`, `RibbonTranslationTests`, `RadialMenuTests`, `ButtonSpecCollectionEditorDisplayTextTests`, `CollectionEditorTaskbarTests`, `InteractiveToolTipsTests`, `BugReportEmailBodyTests`, `RibbonCaptionPaletteTests`, `NavigatorCaptionRemergeTests`, `NavigatorTaskbarTabGroupTests`, `DockingDragTargetTests`, `DialogDpiLayoutTests`, `BorderlessFormCaptionTests`, and `DirectionTests` (form region and workspace cell close button).

Optional Discord notifications use repository secret `DISCORD_WEBHOOK_UNIT_TESTS`:

- Success and failure both post when the secret is set (cancelled runs are skipped).
- On-demand / reusable runs can opt out with `notify_discord=false` (`workflow_dispatch` default `true`).

## Prerequisites

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
```

Default output folder: `Bin\Debug\net472`.

## Scripts

| Script | Purpose | Marker |
|--------|---------|--------|
| `Invoke-AllUnitTests.ps1` | Discovers markers, runs every `include` script in STA children | (entry point) |
| `UnitTest-DesignerSerializationDefaults.ps1` | #4325 / #4559 retained manual audit of `Bin\`. The CI check is `DesignerSerializationDefaultsTests` in `Krypton.Toolkit.Tests`. | `exclude` |
| `Invoke-NotificationBarModifiedScreenshot.ps1` | #4557 hosts `Bug4557NotificationBarModifiedDemo` and captures the fresh (blank) and edited (`Modified`) property-grid states | `exclude` |
| `UnitTest-UnitTestInfrastructure.ps1` | Shared helpers + CI marker discovery smoke assert | `include` |
| `UnitTest-RibbonDetachable.ps1` | #595 Ribbon detach/reattach lifecycle, floating window, drag-to-reattach support | `include` |
| `UnitTest-AsyncFormApis.ps1` | #4177 async dialog API gating (absent on net472; present on net9+ via `pwsh`) | `exclude` |
| `Invoke-ColorLivePreviewScreenshot.ps1` | Hosts `KryptonColorButtonDemo` (#4691) and writes light/dark `Documents/PR/4691-color-live-preview-default-*.png` | `exclude` |
| `Invoke-MultilineButtonTextScreenshot.ps1` | #4767 hosts `Bug3381KryptonButtonRoundedTextCenteringDemo` and writes light/dark multi-line rounding stills under `Documents/PR/` | `exclude` |
| `Invoke-ButtonSpecRoundingTextScreenshot.ps1` | #4837 hosts `Bug4837ButtonSpecRoundingTextDemo` and writes light/dark ButtonSpec rounding stills under `Documents/PR/` | `exclude` |
| `Invoke-ColorLivePreviewDemosGallery.ps1` | Hosts the Demos colour-button example and writes `live-preview-light.png` / `live-preview-dark.png` into that project folder | `exclude` |
| `UnitTest-SystemInformationUi.ps1` | #3176 host the viewer and wait for System Summary rows (WMI) | `include` |
| `UnitTest-TooltipAnimatedGif.ps1` | #4379 tooltip popup plays a multi-frame GIF: two PrintWindow captures must differ | `exclude` |
| `UnitTest-ResourcesFallback.ps1` | Missing `Krypton.Resources.dll`: Toolkit still loads, control text is readable, palette schema strings resolve, and image accessors draw named fallback glyphs | `include` |
| `UnitTest-StartupTiming.ps1` | #4249 prints milliseconds for the first `KryptonManager` touch, an optional `-PaletteMode` switch before the form, and a minimal `KryptonForm` until `Shown`, plus whether `Krypton.Themes.dll` loaded at init, inside `Shown`, and after one idle pump | `exclude` |
| `UnitTest-ShowDialogFormChrome.ps1` | #4584 bordered `KryptonForm` applies VisualForm custom chrome on handle create (before `ShowDialog`); Sizable and FixedDialog | `include` |
| `UnitTest-ThemeCatalog.ps1` | #4230 theme catalog cores, discovery, availability, and export/import, including the hidden `Krypton.Themes.dll` half | `include` |
| `UnitTest-TreeViewMultiSelect.ps1` | #4326 `KryptonTreeView.MultiSelect` stays independent of `CheckBoxes` | `include` |
| `UnitTest-VuMeterMusic.ps1` | #4655 Play music and the stereo file move the VU meter demo | `exclude` |
| `UnitTest-ApplicationUpdaterBannerPulse.ps1` | Banner and pulse manifest parse | `exclude` |
| `Invoke-ShowDialogFormChromeScreenshot.ps1` | #4584 hosts `Bug4584KryptonFormShowDialogFlickerDemo` and writes host/dialog PNGs plus an open GIF under `Documents/PR/` | `exclude` |
| `Start-AsyncFormsDemoHost.ps1` | Hosts `Feature4177AsyncFormsDemo` | n/a |
| `Start-SplashScreenManagerHost.ps1` | Hosts `Feature4180SplashScreenManagerDemo` (#4180) | n/a |
| `Start-NavigatorFormIntegrationHost.ps1` | Hosts `NavigatorFormIntegrationDemo` | n/a |
| `Invoke-CaptionTabDrag.ps1` | Caption drag + screenshots | n/a |
| `Get-NavigatorCaptionTabProbe.ps1` | Caption geometry probe | n/a |
| `Get-NavigatorTabGroupColourShot.ps1` | Tab-group colour screenshot | n/a |
| `Start-RadialMenuDemoHost.ps1` | Hosts `RadialMenuDemo` (#4172) | n/a |
| `Invoke-4412LabelAlternateScreenshot.ps1` | Hosts Normal vs Alternate labels (#4412) and writes `Documents/PR/4412-label-alternate-status-strip-text-demo.png` | `exclude` |
| `Invoke-4413DisabledCaptionScreenshot.ps1` | Hosts `Bug4413DisabledCaptionGlyphDemo` (#4413) and writes `Documents/PR/4413-disabled-caption-glyph-demo.png` | `exclude` |
| `Invoke-CountryChooserScreenshot.ps1` | Hosts `KryptonCountryChooserDemo` (#4726) and writes light/dark PNGs under `Documents/PR/` | `exclude` |
| `Invoke-KryptonSpreadsheetScreenshot.ps1` | Hosts `KryptonSpreadsheetDemo` (#4743) and writes light/dark `Documents/PR/4743-krypton-spreadsheet-*.png` | `exclude` |
| `Invoke-KryptonSpreadsheetDemosScreenshot.ps1` | Hosts the Demos `KryptonSpreadsheet Example` and writes `example-light.png` / `example-dark.png` in that project folder | `exclude` |
| `Invoke-TimelineScreenshot.ps1` | Hosts `TimelineDemo` (#4218) and writes the default, custom style-colour, vertical, vis-style, and drag PNGs under `Documents/PR/` | `exclude` |
| `Invoke-DateTimelineCollectionEditorScreenshot.ps1` | Hosts `Bug4746DateTimelineCollectionEditorDemo` (#4746) and writes light/dark `Documents/PR/4746-date-timeline-item-editor-*.png` | `exclude` |
| `Invoke-4406MultilineEditorScreenshot.ps1` | Hosts `Feature3851RenderingDpiDemo`, opens the themed multiline text editor (#4406), and writes `Documents/PR/4406-multiline-string-editor.png` | `exclude` |
| `Invoke-TableLayoutStyleEditorScreenshot.ps1` | Opens the themed Column and Row Styles dialog, checks insert/delete, Cancel, and OK, and writes `Documents/PR/table-layout-style-editor.png` | `exclude` |
| `Invoke-SvgPictureBoxScreenshot.ps1` | Hosts `KryptonSVGPictureBoxDemo` (#4657) and writes `Documents/PR/4657-krypton-svg-picture-box.png`. | `exclude` |
| `Invoke-AcrylicMicaScreenshot.ps1` | Hosts `AcrylicMicaCompositionDemo` (#4721) in Microsoft 365 Blue and Black Dark Mode and writes `Documents/PR/4721-acrylic-mica-mica-light.png` and `4721-acrylic-mica-mica-dark.png`. | `exclude` |
| `Invoke-FileOperationDialogScreenshot.ps1` | #4672 copies, conflicts, and deletes through `KryptonFileOperation`, and writes light (`Microsoft365Blue`) / dark (`Microsoft365BlackDarkMode`) progress, conflict, confirmation, and demo PNGs under `Documents/PR/` | `exclude` |
| `Invoke-ApplicationUpdaterScreenshot.ps1` | Hosts `ApplicationUpdaterDemo` (#4669), captures the update prompt and the up-to-date notes window, and checks a local zip extract | `exclude` |
| `Invoke-ApplicationUpdaterRecoveryScreenshot.ps1` | Shows the updater progress window after an interrupted download (#4669) and writes light/dark `Documents/PR/4669-application-updater-recovery-*.png` | `exclude` |
| `Invoke-ApplicationUpdaterWindowScreenshot.ps1` | Captures the compact update prompt, release notes, remind-later dialog, and expanded progress footer (#4669) in Microsoft 365 Blue / Black Dark Mode | `exclude` |
| `Invoke-UpdateManifestEditorScreenshot.ps1` | Hosts the update manifest editor and writes light/dark `Documents/PR/4669-update-manifest-editor-*.png` | `exclude` |
| `Invoke-TransferDualGraphScreenshot.ps1` | Hosts `TransferProgressPanelDemo` (#4669 / #4985). Writes DualSeries Microsoft 365 Blue / Black Dark Mode `Documents/PR/4669-transfer-dual-graph-default-*.png`, plus #4985 DualSeries/SideBySide light, dark, and Microsoft 365 Black shots, empty/unknown-total dark shots, a runtime Blue-to-Black Dark Mode switch pair, and paused/cancelled/error light and dark stills | `exclude` |
| `Invoke-SnapLayoutOverlayScreenshot.ps1` | Compiles a net472 host beside the Debug `Krypton.Toolkit` build, shows a `KryptonForm`, opens the palette snap menu (#4579), and writes `Documents/PR/4579-snap-layout-overlay.png`. `-CustomCard` adds a 70/30 card and writes `Documents/PR/custom-snap-layouts-menu.png`. `-Ghost` enables `ShowPreviewGhost` and writes `Documents/PR/4579-snap-preview-ghost.png` | `exclude` |
| `Invoke-SnapGroupsAssistScreenshot.ps1` | Two `KryptonForm`s: registers a half/half group and captures the menu + `Group | …` caption; then captures the Assist peer picker. Writes `Documents/PR/4579-snap-groups-assist-group.png` and `…-assist.png` | `exclude` |
| `Invoke-SearchBoxPerformanceScreenshot.ps1` | Hosts `KryptonSearchBoxPerformanceDemo` (#4580) and writes `Documents/PR/4580-searchbox-performance-demo.png` | `exclude` || `Invoke-DialogDpiScreenshot.ps1` | #4465 captures the long input prompt and exception dialog with `Save-UnitTestWindowPng` | `exclude` |
| `Invoke-CaptionTextBoxScreenshot.ps1` | Hosts CaptionTextBoxDemo and writes the caption search and text-box PNGs | `exclude` |
| `Invoke-DialogDpiScreenshot.ps1` | #4465 captures the long input prompt and exception dialog with `Save-UnitTestWindowPng` | `exclude` |
| `Invoke-TextBoxInputModeScreenshot.ps1` | Opens `TextBoxInputModeDemo` (#4417) and writes `Documents/PR/4417-textbox-input-mode-demo.png` | `exclude` |
| `Invoke-ToastDpiScreenshot.ps1` | Shows basic toasts with/without close box and writes `Documents/PR/4419-toast-dpi-*.png` (#4419) | `exclude` |
| `Invoke-SplitButtonScreenshot.ps1` | Hosts `KryptonSplitButtonDemo` (#4366) and writes `Documents/PR/4366-krypton-split-button-default.png` | `exclude` |
| `Invoke-ElevatedClickScreenshot.ps1` | Hosts the #4648 ElevatedClick shield as an overlay on a content image, without clicking (no UAC prompt), and writes `Documents/PR/4648-elevated-click-demo.png` | `exclude` |
| `Invoke-FormClientBackColorScreenshot.ps1` | Hosts `FormClientBackColorDemo` (#4685) under Microsoft 365 Blue / Black Dark Mode and writes `Documents/PR/4685-form-client-backcolor-default-light.png` and `…-dark.png` | `exclude` |
| `Invoke-CommandLinkElevatedClickScreenshot.ps1` | Hosts the #4648 command-link ElevatedClick shield on the arrow, without clicking, and writes `Documents/PR/4648-command-link-elevated-click-demo.png` | `exclude` |
| `Invoke-ButtonSpecFillHeightScreenshot.ps1` | Hosts `Bug4432ButtonSpecFillHeightDemo` (#4432) and writes `Documents/PR/4432-buttonspec-fillheight-default.png` | `exclude` |
| `Probe-ButtonSpecFillHeight.ps1` | Prints TextBox ButtonSpec client rectangles for #4432 FillHeight vs centred | `exclude` |
| `Invoke-WinFormsDesignerSdkScreenshot.ps1` | Hosts `WinFormsDesignerSdkDemo` (#593) and writes `Documents/PR/593-winforms-designer-sdk-host.png` | `exclude` |
| `Invoke-WindowsXPThemesScreenshot.ps1` | Hosts `WindowsXPThemesDemo` and writes Luna Blue, Olive, Silver, and an open-combo highlight PNG under `Documents/PR/` | `exclude` |
| `Invoke-CustomRendererScreenshot.ps1` | Hosts `CustomRendererDemo` and writes the Luna renderer and stripe renderer PNGs under `Documents/PR/` | `exclude` |
| `Invoke-ThemeListViewHoverScreenshot.ps1` | Hosts `ThemeCatalogDemo` (#3870), applies a list-view hover preview, writes PNG stills under `Documents/PR/` | `exclude` |
| `Invoke-SchemeStripTextScreenshot.ps1` | Hosts `SchemeStripTextDemo` (#1100) and writes default/contrast PNGs under `Documents/PR/` | `exclude` |
| `Invoke-PaletteBinaryScreenshot.ps1` | Hosts `PaletteBinaryDemo` (#2117) and writes `Documents/PR/2117-bulk-xml-upgrade-demo.png` | `exclude` |
| `Invoke-PaletteCollectionEditorScreenshot.ps1` | Hosts `KryptonPaletteCollectionEditor` (#2117) and writes `Documents/PR/2117-pack-editor-demo.png` | `exclude` |
| `Invoke-RatingScreenshot.ps1` | Launches `TestForm.exe --demo KryptonRatingDemo` (#3928) and writes default/half PNGs plus a hover GIF under `Documents/PR/` | `exclude` |
| `Invoke-ComboBoxSimpleStyleScreenshot.ps1` | Hosts `Feature4339ComboBoxSimpleStyleDemo` (#4339) and writes `Documents/PR/4339-combobox-simple-style.png` | `exclude` |
| `Invoke-ComboBoxDrawStringScreenshot.ps1` | Hosts same demo in DropDownList (#4424 GDI+ edit text) and writes `Documents/PR/4424-combobox-drawstring-dropdownlist.png` | `exclude` |
| `Invoke-TreeViewMultiSelectScreenshot.ps1` | Hosts `Bug4326TreeViewMultiSelectDemo` and writes `Documents/PR/4326-treeview-multiselect-false.png` | `exclude` |
| `Invoke-SchemeStripTextScreenshot.ps1` | Hosts `SchemeStripTextDemo` (#1100) and writes default/contrast PNGs under `Documents/PR/` | `exclude` |
| `Invoke-RibbonRtlScreenshot.ps1` | Hosts `RibbonRtlDemo` (#2382) and writes LTR/RTL PNGs under `Documents/PR/` | `exclude` |
| `Invoke-RibbonTranslationsScreenshot.ps1` | Hosts `RibbonTranslationsDemo` (#4369) and writes default/German PNGs under `Documents/PR/` | `exclude` |
| `Invoke-Office2024RibbonScreenshot.ps1` | Hosts `Office2024RibbonDemo` (#4496, #4533) and writes the Office 2024 themes, Microsoft 365 Blue, a hovered tab, pill lines, a static glowing line and a glowing pill, a Blue Dark bevel, a wider bevel, a selected context tab, a Blue Dark group gap, the Office 2024 File backstage, and compact ribbon classic, single-row, arrow placement, narrow, ellipsis, overflow popup, and Microsoft 365 states, plus GIFs of the height animation and the overflow popup opening and closing, under `Documents/PR/` | `exclude` |
| `Invoke-RibbonGroupStackScreenshot.ps1` | Hosts `RibbonGroupStackDemo` (#4560) and writes wide and narrow PNGs under `Documents/PR/` | `exclude` |
| `Invoke-BackstageFileDoubleClick.ps1` | Hosts `Office2024RibbonDemo` (#4552), writes the File backstage PNG, and checks that a File double-click closes the form for Office 2024 and Office 2010 without showing the backstage | `exclude` |
| `Invoke-ToolkitRtlScreenshot.ps1` | Hosts `RTLControlsTest` (#2379) and writes LTR/RTL PNGs under `Documents/PR/`. Also: `-Demo ToolkitRtlGalleryDemo -WindowTitle 'Toolkit RTL Gallery (#2379)' -OutputStem 2379-toolkit-rtl-gallery -SingleCapture` | `exclude` |
| `Invoke-PropertyGridRtlScreenshot.ps1` | Hosts `ToolkitRtlGalleryDemo` on the PropertyGrid tab (#2379) and writes `Documents/PR/2379-toolkit-rtl-propertygrid.png` | `exclude` |
| `Invoke-WorkspaceRtlScreenshot.ps1` | Hosts `WorkspaceRtlDemo` (#2383) and writes LTR/RTL PNGs under `Documents/PR/` | `exclude` |
| `Invoke-RibbonCaptionPaletteScreenshot.ps1` | Hosts `Bug4061RibbonCaptionIconThemeDemo` (#3859 / #4061) and writes Office 2007 / Microsoft 365 PNGs under `Documents/PR/` | `exclude` |
| `Invoke-PaletteBinaryScreenshot.ps1` | Hosts `PaletteBinaryDemo` (#2117) and writes `Documents/PR/2117-bulk-xml-upgrade-demo.png` | `exclude` |
| `Invoke-PaletteCollectionEditorScreenshot.ps1` | Hosts `KryptonPaletteCollectionEditor` (#2117) and writes `Documents/PR/2117-pack-editor-demo.png` | `exclude` |
| `Invoke-ListViewStateTrackingScreenshot.ps1` | Hosts `Bug4336ListViewStateTrackingDemo` (#4336) and writes hover PNGs under `Documents/PR/` | `exclude` |
| `Invoke-TagInputScreenshot.ps1` | Hosts `KryptonTagInputDemo` and writes `Documents/PR/3927-tag-input-default.png` | `exclude` |
| `Invoke-TagInputScreenshot.ps1` | Hosts `KryptonTagInputDemo` and writes `Documents/PR/tag-input-default.png` | `exclude` |
| `Invoke-ToolStripTextContrastScreenshot.ps1` | Hosts `Bug4373ToolStripTextContrastDemo` (#4373) and writes Office White/Black ToolStrip PNGs under `Documents/PR/` | `exclude` |
| `Invoke-ProgressBarSchemeScreenshot.ps1` | Hosts `ProgressBarTest` (#4684) and writes light/dark scheme-slot PNGs under `Documents/PR/` | `exclude` |
| `Invoke-ProgressBarDemosGalleryScreenshot.ps1` | Builds Demos `KryptonProgressbar Examples` and writes `example-light.png` / `example-dark.png` into that project folder (#4684 gallery) | `exclude` |
| `Invoke-ProgressBarMaterializeSmoke.ps1` | Asserts Materialize `ProgressBarValue`/`High` are accent-driven (#4684), not Green | `exclude` |
| `Invoke-BorderlessMdiScreenshot.ps1` | Hosts `BorderlessMdiHostDemo` (#2922) with a Dock.Fill child and writes `Documents/PR/2922-borderless-mdi-dockfill.png` | `exclude` |
| `Invoke-TabbedFloatingToolbarScreenshot.ps1` | Hosts a tabbed `FloatingToolbarGroup` (#4410) and writes `Documents/PR/4410-tabbed-floating-toolbar-page-content.png` | `exclude` |

## Run all CI assert tests (on demand)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -File .\Scripts\UnitTests\Invoke-AllUnitTests.ps1 -Strict
```

`run.cmd` → **Run unit tests** → **Run CI PowerShell assert scripts** builds TestForm (Debug, `net472`) and then runs that command. The same menu runs the NUnit suite.

The invoker prints `[PASS]` / `[FAIL]` / `[SKIP]` banners and a summary table. On GitHub Actions it also writes the Actions job summary and `::notice` / `::error` annotations.

**GitHub (on demand):** Actions → **Unit Tests** → **Run workflow**, or:

```powershell
gh workflow run "Unit Tests" -f configuration=Debug -f target_framework=net472 -f timeout_seconds=600 -f notify_discord=true
```

## Typical usage (#4249 startup timing)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\UnitTest-StartupTiming.ps1
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\UnitTest-StartupTiming.ps1 -PaletteMode Office2007Blue
```

## Typical usage (#925 caption tabs)

In-process remerge checks are `NavigatorCaptionRemergeTests`. The host and drag scripts remain for a live mouse pass.

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Start-NavigatorFormIntegrationHost.ps1

$hp = (Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" |
    Where-Object { $_.CommandLine -like '*Start-NavigatorFormIntegrationHost*' }).ProcessId

powershell -NoProfile -ExecutionPolicy Bypass -File .\Scripts\UnitTests\Invoke-CaptionTabDrag.ps1 `
    -HostPid $hp -FromX 200 -FromY 14 -ToX 80 -ToY 14 -Tag join
```

Screenshots from interactive helpers are written under the bin/output directory and are not checked in.

## Typical usage (#4369 ribbon translations)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-RibbonTranslationsScreenshot.ps1
```

## Typical usage (#4560 ribbon group stack)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-RibbonGroupStackScreenshot.ps1
```

## Typical usage (#4496 Office 2024 ribbon)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-Office2024RibbonScreenshot.ps1
```

## Typical usage (#4552 backstage File double-click)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-BackstageFileDoubleClick.ps1
```

## Typical usage (#4655 VU meter)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-VuMeterScreenshot.ps1
```

Writes `Documents/PR/4655-vu-meter-*.png` and `4655-vu-meter.gif` (local PR assets; do not commit). That capture leaves Play music off.

### Analogue gauges (#4656)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-AnalogueGaugeScreenshot.ps1
```

Writes `Documents/PR/4656-analogue-gauges-default-light.png` and `…-dark.png` (Microsoft 365 Blue / Black Dark Mode; local PR assets; do not commit).

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-EqualizerScreenshot.ps1
```

Writes `Documents/PR/4660-krypton-equalizer-default-light.png` and `…-dark.png` (local PR assets; do not commit).

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\UnitTest-VuMeterMusic.ps1
```

Selects a 30-second length, then turns on Play music and the stereo file. The stereo pass checks that the Left and Right analog meters follow different channels, then stops the loop.

## Typical usage (#1100 scheme strip text)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-SchemeStripTextScreenshot.ps1
```

Writes `Documents/PR/1100-scheme-strip-text-*.png` (local PR assets; do not commit).

## Typical usage (#3859 ribbon caption palette)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-RibbonCaptionPaletteScreenshot.ps1
```

Writes `Documents/PR/3859-ribbon-caption-palette-*.png` (local PR assets; do not commit).

## Typical usage (#4719 KPLT container version)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-PaletteContainerVersionScreenshot.ps1
```

Writes `Documents/PR/4719-kplt-container-version-light.png` and `…-dark.png` (local PR assets; do not commit). The form includes Extract .ktheme to folder….

## Typical usage (theme collection editor)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-ThemeCollectionEditorScreenshot.ps1
```

Writes `Documents/PR/ktheme-collection-editor-folder-light.png` and `…-folder-dark.png` (local PR assets; do not commit). The capture is the `KryptonThemeCollectionEditor` window opened from `ThemeCollectionEditorDemo`, inside the sample `Office` folder.

## Typical usage (#4724 date and time)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-DateTimePickerShowTimeScreenshots.ps1
```

Writes `Documents/PR/4724-datetimepicker-show-time-closed-light.png`, `…-closed-dark.png`, `…-popup-light.png`, and `…-popup-dark.png` (local PR assets; do not commit). When the Demos example executable is already built, also writes `example-showtime-light.png` and `example-showtime-dark.png` into that example folder.

## Typical usage (#4750 spell checker)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-SpellCheckerScreenshot.ps1
```

Writes `Documents/PR/4750-krypton-spell-checker-default-light.png`, `…-dark.png`, and `4750-krypton-spell-checker-build.png` (local PR assets; do not commit).
## Typical usage (#4725 date range picker)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-DateRangePickerScreenshots.ps1
```

Writes `Documents/PR/4725-date-range-picker-closed-light.png`, `…-closed-dark.png`, `…-popup-light.png`, and `…-popup-dark.png` (local PR assets; do not commit).

## Typical usage (#4483 dark mode themes)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net8.0-windows
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-DarkModeThemeScreenshots.ps1 -TargetFramework net8.0-windows
```

Writes `Documents/PR/4483-dark-*.png` (local PR assets; do not commit).

## Typical usage (#4727 font combo boxes)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-FontComboScreenshots.ps1 -TargetFramework net472
```

Writes `Documents/PR/4727-font-combo-default-light.png` and `…-dark.png` (local PR assets; do not commit).
## Typical usage (#4836 Select Resource dialog)

```powershell
dotnet build ".\Source\Krypton Components\Core\Krypton.Toolkit\Krypton.Toolkit 2022.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-SelectResourceScreenshot.ps1
```

Writes `Documents/PR/4836-select-resource-light.png` and `…-dark.png` (local PR assets; do not commit). The capture is the Krypton Select Resource dialog with project-image thumbnails and a palette preview.

## Typical usage (#5022 designer palette drop-downs)

```powershell
dotnet build ".\Source\TestHarnesses\TestForm\TestForm.csproj" -c Debug -f net472
powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-Bug5022DropdownScreenshot.ps1
```

Writes `Documents/PR/5022-designer-dropdowns-light.png` and `…-dark.png` (local PR assets; do not commit).

