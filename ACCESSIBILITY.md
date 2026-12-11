# Accessibility

## Purpose

Accessibility is an important part of the Krypton Standard Toolkit. The goal is to provide controls that remain usable by people who rely on high contrast, assistive technology, keyboard-only operation, right-to-left layouts, enlarged text or controls, touch input, and combinations of those settings.

This document describes the current accessibility surfaces, validation tools, and contribution expectations. A passing automated check is not a claim that the complete suite has been manually verified with every assistive technology or input device.

## Supported areas

The Toolkit addresses accessibility in several related areas:

- Theme and palette colour contrast.
- Names, roles, and accessible objects exposed by controls.
- Keyboard focus, keyboard activation, mnemonics, and logical navigation.
- Left-to-right and right-to-left layout behaviour.
- High DPI scaling and touchscreen scaling.
- High-contrast, deuteranopia, and protanopia palettes.
- Manual TestForm demonstrations of common accessibility scenarios.

Consumer applications remain responsible for using the Toolkit accessibly. Labels, prompts, reading order, keyboard workflows, validation feedback, and application-specific error handling must be designed and tested by the application author.

## Themes and colour

Built-in themes provide contrast and colour-vision alternatives for common UI states. The accessibility themes include:

- High Contrast.
- Deuteranopia.
- Protanopia.
- High-contrast, deuteranopia, and protanopia variants for supported Microsoft, Office, Sparkle, and Material theme families.

Use `PaletteMode.HighContrast`, `PaletteMode.Deuteranopia`, or `PaletteMode.Protanopia` where an application needs a direct themed mode. The theme catalog may expose additional family-specific variants; consult `PaletteModeStrings.SupportedThemes` for the current list.

The `AccessibilityThemesDemo` in `Source/TestHarnesses/TestForm/KryptonToolkit/Feature/` demonstrates the theme families and matching dialog button schemes. It is useful for checking that primary headers, default buttons, checked controls, links, and neutral surfaces remain distinguishable.

Do not use colour alone to communicate required or important information. Pair colour cues with text, an icon, a shape, a selected state, or another accessible state when possible.

## Accessible names and roles

Every interactive control should expose a meaningful name in the application language. Set `Text`, `AccessibleName`, or the control-specific label/value property that gives the control a descriptive accessible name.

Avoid names that only repeat visual decoration, such as "Image" or "Button". Prefer names that identify the action or field, such as "Save document", "Customer name", or "Billing address".

The accessibility audit checks the ten controls that wrap or delegate to standard Windows Forms controls:

| Control | Expected role |
| --- | --- |
| `KryptonTextBox` | Text |
| `KryptonRichTextBox` | Text |
| `KryptonMaskedTextBox` | Text |
| `KryptonNumericUpDown` | SpinButton on modern .NET |
| `KryptonDomainUpDown` | SpinButton on modern .NET |
| `KryptonComboBox` | ComboBox |
| `KryptonListBox` | List |
| `KryptonCheckedListBox` | List |
| `KryptonListView` | List |
| `KryptonLinkWrapLabel` | Link |

`AccessibleDescription` should add useful context that is not already conveyed by the name. For example, describe the accepted format or consequences of an action without repeating the label.

Changing an accessible name or role is a public behavior change and should be covered by tests and a TestForm scenario.

## Keyboard operation

Controls should participate in the normal Windows Forms keyboard model:

- Use `TabStop` to include controls that accept focus.
- Preserve a logical visual reading and navigation order.
- Use mnemonics and menu shortcuts consistently.
- Ensure list, combo box, up/down, grid, tree, navigator, ribbon, and tabbed controls keep keyboard behavior when their visual chrome changes.
- Provide an equally usable keyboard path for drag, split, dock, tear-out, and context-menu operations where mouse interaction is optional.
- Do not remove focus indication merely to match a visual theme.

When adding a control or extending a composite control, add both automated and manual coverage for:

- Initial focus.
- Tab and Shift+Tab navigation.
- Enter and Space activation.
- Arrow-key behavior.
- Escape dismissal where appropriate.
- Mnemonic and accelerator behavior.
- Focus retention after state, theme, or direction changes.

InteractiveDesktop tests are excluded from the default CI run. Drag, tear-out, scrollbar, and live desktop interaction remain manual or PowerShell-assisted tests.

## Contrast

The palette contrast audit compares opaque foreground text colours with the first and second background colours for supported palette and content/back style pairs. It uses WCAG 2 relative luminance:

- Normal text requires at least 4.5:1.
- Large text requires at least 3:1.

The audit treats text as large at 18 points or larger, or at 14 points or larger when bold. Transparent foreground colours and palette pairs that cannot be measured are skipped rather than reported as passes. Disabled states are reported but do not fail the run.

Contrast is one dimension of accessibility. It does not prove that a control has a usable target size, readable spacing, clear focus, or sufficient separation from neighbouring information.

## Right-to-left layout

The Toolkit supports `RightToLeft` and, where applicable, `RightToLeftLayout`. Applications should test logical order, physical hit targets, text alignment, cell or page order, close buttons, scrollbars, and runtime direction changes.

The RTL NUnit suite inventories public controls and distinguishes confirmed behaviour from controls that cannot be exercised through a standalone shared fixture. The compliance matrix is stored in `Source/Unit Tests/RightToLeft/COMPLIANCE.md`.

The RTL matrix is an implementation and regression inventory, not a claim that every piece of visual chrome is fully mirrored. Win32-owned windows, popups, grid editing controls, scrollbar skins, and components without a public parameterless constructor may require dedicated manual testing.

When changing RTL behaviour, update the focused RTL tests and extend the compliance matrix when its status or coverage changes.

## DPI and touchscreen scaling

High DPI support should preserve usable control sizes and keep palette and text layout consistent across scaling changes.

The DPI audit:

- Recreates constructible controls and applies a 1.5 scale.
- Checks for `scale-ignored` when a positive size grows by less than 1.2x.
- Checks for `scale-threw` when scaling throws.
- Requires `KryptonManager.GetDpiFactor()` to match `DeviceDpi / 96`.
- Requires `ScaleValueByDpi(16)` to match the host DPI factor.

The touchscreen audit:

- Does not fail because a runner has no digitizer.
- Checks touchscreen detection and maximum touch-contact APIs.
- Checks automatic support detection and the global support-changed event.
- Checks combined DPI and touchscreen scale factors.
- Measures constructible controls with font scaling disabled at a 1.5 control scale.
- Uses a 1.2x growth threshold for touchscreen preferred sizes.

Touch support must not make a control inaccessible to keyboard or mouse users, and increasing hit targets must not clip text or break layout.

## Automated audit

The `AccessibilityAudit` executable provides three suites:

| Suite | Purpose |
| --- | --- |
| `accessibility` | Theme contrast and accessible object names and roles |
| `dpi` | Control scaling and DPI factor checks |
| `touch` | Touchscreen detection, events, factors, and preferred sizes |

Build and run the accessibility suite from the repository root:

```cmd
dotnet build "Source/TestHarnesses/AccessibilityAudit/AccessibilityAudit.csproj" -c Debug -f net10.0-windows -m:1 -p:BuildInParallel=false -p:Platform=AnyCPU
Source\TestHarnesses\AccessibilityAudit\bin\Debug\net10.0-windows\AccessibilityAudit.exe --baseline Scripts\Accessibility\baseline.json --report accessibility-report.md
```

Run the DPI suite:

```cmd
Source\TestHarnesses\AccessibilityAudit\bin\Debug\net10.0-windows\AccessibilityAudit.exe --suite dpi --baseline Scripts\DpiAudit\baseline.json --report dpi-report.md
```

Run the touchscreen suite:

```cmd
Source\TestHarnesses\AccessibilityAudit\bin\Debug\net10.0-windows\AccessibilityAudit.exe --suite touch --baseline Scripts\TouchAudit\baseline.json --report touch-report.md
```

The audit sets `KRYPTON_HEADLESS=1` so modal "not implemented" dialogs do not block unattended runs.

## Baseline files

Baselines in `Scripts/Accessibility`, `Scripts/DpiAudit`, and `Scripts/TouchAudit` record existing known failures and prevent an accessibility regression from adding a new failure key.

- A new failure key makes the audit exit 1.
- A known failure key remains accepted.
- Stale keys are listed in the report but do not fail the run.
- Wrong roles for the ten provider controls are hard failures and are not baseline-acceptable.
- DPI and touch suite hard failures are not baseline-acceptable.

To rewrite a baseline after intentional, reviewed changes:

```cmd
Source\TestHarnesses\AccessibilityAudit\bin\Debug\net10.0-windows\AccessibilityAudit.exe --baseline Scripts\Accessibility\baseline.json --report accessibility-report.md --update-baseline
Source\TestHarnesses\AccessibilityAudit\bin\Debug\net10.0-windows\AccessibilityAudit.exe --suite dpi --baseline Scripts\DpiAudit\baseline.json --report dpi-report.md --update-baseline
Source\TestHarnesses\AccessibilityAudit\bin\Debug\net10.0-windows\AccessibilityAudit.exe --suite touch --baseline Scripts\TouchAudit\baseline.json --report touch-report.md --update-baseline
```

Do not update a baseline to hide a new regression. Remove stale keys or update baselines only after the underlying behaviour has changed or the result has been deliberately and explicitly accepted.

## NUnit and RTL validation

Run the general .NET Framework test suite:

```powershell
dotnet test ".\Source\Unit Tests\Krypton.UnitTests.slnx" -c Debug -f net472
```

Run the focused RTL suite:

```powershell
dotnet test ".\Source\Unit Tests\Krypton.UnitTests.slnx" -c Debug -f net472 --filter "TestCategory=RightToLeft"
```

Automated tests should cover behaviour, but manual verification is still required for:

- Screen readers and UI Automation outside the in-process audit.
- Keyboard focus order and visible focus.
- Real high-DPI and multi-monitor layouts.
- Touch gestures and digitizer detection.
- RTL forms and third-party hosts.
- Motion, timing, and user preference settings.

## TestForm scenarios

The following TestForm areas provide manual review surfaces:

- `AccessibilityTest` - the ten controls with custom or wrapped accessible objects.
- `AccessibilityThemesDemo` - high-contrast and colour-vision accessibility themes.
- `FlowLayoutPanelTest` - layout behavior.
- `RibbonRtlDemo` - ribbon RTL behavior.
- `WorkspaceRtlDemo` - workspace RTL behavior.

Feature work should add or extend the appropriate demo rather than replacing an existing one. The demo should include visible instructions and enough variation to exercise the changed state, theme, layout, and keyboard path.

## Contribution checklist

For an accessibility change:

- State the supported and unsupported assistive or input scenarios.
- Test keyboard-only operation and logical tab order.
- Give interactive controls meaningful accessible names and descriptions.
- Keep the appropriate `AccessibleRole` and state information.
- Verify normal and large text contrast at the default and changed palette states.
- Exercise high-contrast, deuteranopia, and protanopia themes when visual colour is involved.
- Test 100%, 125%, 150%, and 200% scale-related layouts where practical.
- Test RTL and runtime direction changes where `RightToLeft` or `RightToLeftLayout` is used.
- Add or update NUnit coverage and the RTL compliance matrix when applicable.
- Add or update the TestForm demo.
- Add an audit key or baseline entry only for a reviewed existing result, never to conceal a new regression.
- Capture UI evidence for visual changes and manual verification results for desktop-only behavior.

## Reporting an issue

An accessibility report should include:

- Toolkit and target-framework version.
- Operating-system and Windows accessibility settings.
- Theme and palette mode.
- DPI percentage and monitor setup.
- Display or text scaling settings.
- Whether touch support or digitizer simulation is involved.
- Screen reader or UI Automation tool and version.
- Keyboard, mouse, pen, or touch input used.
- The exact control or application view.
- Steps to reproduce and the expected accessible result.
- Actual accessible name, role, state, or visual result.
- The relevant TestForm demo or a minimal reproduction project.
  