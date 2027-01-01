# Fix: Time/Transfer graphs render through 100% (#4987)

## Summary

Completed transfer graphs now show a true 0-100% progress range. Percent samples use a fixed 0-100 axis, so 100% reaches the top of the plot, and a short sample window spans the chart width instead of stopping around 25-45%.

## Related issues

- Closes #4987

## Type of change

- [x] Bug fix (`Resolved`)
- [ ] Feature / enhancement (`Implemented`)
- [ ] **Breaking change** (API removal/rename, behavior change requiring migration, assembly/namespace move)
- [ ] Documentation only

## Changes

- `Krypton.Graphs`: shared internal layout helper maps percent progress to 0-100 and spaces a filling sample window across the usable plot.
- Speed and byte series keep peak-based scaling with the existing headroom. Dual-series progress stays independent of the speed peak.
- TestForm `TransferProgressPanelDemo` notes that a completed known-size transfer should show `Progress: 100%` with the crest at the top of the plot.
- NUnit coverage for percent mapping, unknown totals, paint geometry, and dual-series independence.

## Affected packages & target frameworks

- Packages: `Krypton.Standard.Toolkit` (`Krypton.Graphs` is packed there and is not published on its own).
- TFMs verified: `net472`, `net48`, `net481`, `net10.0-windows` (Visual Studio 2026 Debug suite build).

## Validation

- TestForm demo: `TransferProgressPanelDemo` (registered in `StartScreen.AddButtons()`).
- Manual steps:
  1. Open Transfer Progress Panel and click Start with a known total.
  2. Confirm progress rises through 25%, 50%, and 75%, then a completed run shows `Progress: 100%` with the progress crest at the top of the plot and the series spanning the chart width.
  3. Repeat with DualSeries layout, and with Microsoft 365 Blue and Microsoft 365 Black Dark Mode.
- Build: Visual Studio 2026 **Build > Build Solution** on `Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.slnx` (Debug). Result: 59 succeeded, 0 failed.
- Tests: `dotnet test ".\Source\Unit Tests\Utilities\Krypton.Graphs.Tests\Krypton.Graphs.Tests.csproj" -c Debug -f net472` — 48 passed.
- Standard-Toolkit-Demos: an existing `KryptonTransferProgressPanel Example` is present, but the Demos working tree has unrelated uncommitted work on `alpha-4876-krypton-native-editor-switch`, so that example was left unchanged.

## Screenshots / GIFs


## Changelog

- Entry added to `Documents/Changelog/Changelog.md`:

```markdown
- Resolved [#4987](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4987), Time/Transfer graphs never go to/render 100% properly
  - Percent progress now uses a fixed 0-100 axis, so a completed transfer reaches the top of the plot.
  - Speed, progress, and dual-series charts span the plot width while the sample window is still filling, including transfers that finish before the default capacity.
  - To use, you will need to download the [Krypton.Standard.Toolkit](https://www.nuget.org/packages/Krypton.Standard.Toolkit) NuGet package, as this control is part of the `Krypton.Graphs` assembly.
```

## Breaking changes & migration

None. Public APIs are unchanged. Speed charts still auto-scale to the window peak. Unknown totals still plot bytes rather than a fabricated percent.

## Build log


## Checklist

- [x] Builds for `net472` and is C# 7.3 compatible where required
- [x] New compiler/analyzer warnings in touched code addressed
- [x] `Documents/Changelog/Changelog.md` updated
- [x] TestForm demo added or updated (features / observable bug fixes)
- [ ] `Documents/Development/` guide added (substantial features)
- [x] Screenshots/GIFs included (UI changes)
- [x] Build log screenshot included
- [x] Breaking-change impact and TFM notes documented above
- [x] New unit tests have been added
