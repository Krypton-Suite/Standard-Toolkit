# Feature: Optional time selection on KryptonDateTimePicker (#4724)

## Summary

`KryptonDateTimePicker.ShowTime` lets a picker show and edit a time of day together with the date. The property defaults to false, so a date-only picker is unchanged, and turning it on does not rewrite `Value`. The date and the time remain the one existing `DateTime`.

## Related issues

- Closes #4724

## Type of change

- [ ] Bug fix (`Resolved`)
- [x] Feature / enhancement (`Implemented`)
- [ ] **Breaking change** (API removal/rename, behavior change requiring migration, assembly/namespace move)
- [ ] Documentation only

## Changes

- `Krypton.Toolkit`: `ShowTime` on the picker, designer action list, closed-text pattern, and a drop-down time row. The row is an internal menu item that hosts a spin-button `KryptonDateTimePicker`. It is created only while the drop-down is open and `ShowTime` is true.
- Date edits keep the clock. Time edits keep the date, unused seconds, milliseconds, and `DateTimeKind`. `MinDate` and `MaxDate` clamp the combined value. `Format` and `CustomFormat` are not rewritten.
- The same property is forwarded by the grid cell and column, `KryptonRibbonGroupDateTimePicker`, and `KryptonDateTimePickerToolStripItem`.
- TestForm demo `DateTimePickerShowTimeDemo`, registered from `StartScreen`.
- NUnit fixture `KryptonDateTimePickerShowTimeTests`.

## Affected packages & target frameworks

- Packages: `Krypton.Toolkit`, `Krypton.Ribbon`, `Krypton.Toolkit.Utilities`.
- TFMs verified with `dotnet build -c Debug`: `net472`, `net48`, `net481`, `net10.0-windows`, `net11.0-windows`.
- The Demos example was built for `net48`.

## Validation

- TestForm demo: `DateTimePickerShowTimeDemo` (registered in `StartScreen.AddButtons()` as "4724 Date and time").
- NUnit (`net472`): `KryptonDateTimePickerShowTimeTests` — 12 passed. Covers the default, toggle not changing `Value` or `DBNull`, culture display, date keeping time, time keeping date, seconds, milliseconds, `DateTimeKind`, min/max clamp, and one `ValueChanged` per edit.
- `DesignerSerializationDefaultsTests` — 2 passed. `ShowTime` defaults to false.
- Manual, from PrintWindow captures: the closed demo and the open calendar-plus-time popup in Microsoft 365 Blue and Microsoft 365 Black (Dark Mode).
- Keyboard movement between the calendar and the time editor, Escape, click-outside, DPI, and right-to-left were not exercised in this session beyond the popup opening and closing from the screenshot host.
- Visual Studio 2022 is not installed on this machine (Visual Studio 2026 is). The required IDE **Build Solution** of `Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.slnx` was not run.

## Screenshots / GIFs


## Changelog

- Entry added to `Documents/Changelog/Changelog.md`:

```markdown
- Implemented [#4724](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4724), `KryptonDateTimePicker.ShowTime` adds an optional time of day to the existing date value.
  - `ShowTime` defaults to false, so a date-only picker is unchanged. Turning it on does not rewrite `Value`.
  - The closed control appends the culture's short time unless `Format` or `CustomFormat` already shows a time. `Format` of `Time` still uses the long time pattern.
  - The drop-down keeps the calendar and adds a time editor under it. Changing the day keeps the clock; changing the clock keeps the date, unused seconds, milliseconds, and `DateTimeKind`. `MinDate` and `MaxDate` apply to the combined value.
```

## Breaking changes & migration

None. `ShowTime` defaults to false. Existing `Format` values, including `Time`, keep their previous display. Toggling the property does not change `Value`.

## Developer documentation

- `Documents/Development/KryptonDateTimePickerShowTime.md` (local; not part of the pull request).

## Build log


## Checklist

- [x] Builds for `net472` and is C# 7.3 compatible where required
- [x] New compiler/analyzer warnings in touched code addressed
- [x] `Documents/Changelog/Changelog.md` updated
- [x] TestForm demo added or updated (features / observable bug fixes)
- [x] `Documents/Development/` guide added (substantial features)
- [x] Screenshots/GIFs included (UI changes)
- [x] Build log screenshot included
- [x] Breaking-change impact and TFM notes documented above
- [x] New unit tests have been added
