# Feature: Switch between Krypton and native WinForms editors (#4876)

## Summary

`KryptonManager` can switch design-time property editors between Krypton dialogs and native Windows Forms editors. Krypton stays the default. Native mode now opens the stock collection editor for `ButtonSpecs` and other single-type collections, as well as the stock `Lines`, string-collection, and Framework image editors.

## Related issues

- Closes #4876

## Type of change

- [ ] Bug fix (`Resolved`)
- [x] Feature / enhancement (`Implemented`)
- [ ] **Breaking change** (API removal/rename, behavior change requiring migration, assembly/namespace move)
- [ ] Documentation only

## Changes

- Added `KryptonManager.GlobalUseKryptonEditors` / `UseKryptonEditors` (default `true`).
- Existing Krypton editor types dispatch to the native editor at invocation time.
- Native mode opens the stock Collection Editor for `ButtonSpecs` and other single-type collections.
- Mixed-type collections such as context menus stay on the Krypton form.
- Design.Client image lookup uses the Framework `System.Drawing.Design` assembly.

## Affected packages & target frameworks

- Packages: `Krypton.Toolkit`, `Krypton.Ribbon`, `Krypton.Navigator`, `Krypton.Toolkit.Utilities`, `Krypton.Charting`.
- TFMs verified by the Visual Studio 2026 Debug solution build: `net472`, `net48`, `net481`, `net10.0-windows`. `net11.0-windows` is excluded by this Visual Studio profile.

## Validation

- TestForm demo: `KryptonDesignerEditorSelectionDemo`.
- Manual steps:
  1. Open **4876 Krypton / Native Editors**.
  2. Uncheck **Use Krypton editors**.
  3. Open `ButtonSpecs`. The stock Collection Editor appears.
- NUnit (`net472`): `KryptonDesignerEditorSelectionTests` passed (14 tests).
- Visual Studio 2026 **Build Solution**, Debug: `Krypton Toolkit Suite 2022 - VS2022.slnx`. Result: 59 succeeded, 0 failed. One pre-existing `CS8714` in `Krypton.Dialogs`.

## Screenshots / GIFs

![Default (light)](./4876-krypton-native-editor-switch-default-light.png)
![Default (dark)](./4876-krypton-native-editor-switch-default-dark.png)
![ButtonSpecs native (light)](./4876-krypton-native-editor-switch-buttonspecs-native-light.png)
![ButtonSpecs native (dark)](./4876-krypton-native-editor-switch-buttonspecs-native-dark.png)

## Changelog

- Entry added to `Documents/Changelog/Changelog.md`:

```markdown
- Implemented [#4876](https://github.com/Krypton-Suite/Standard-Toolkit/issues/4876), `KryptonManager` can switch design-time property editors between Krypton dialogs and native Windows Forms editors.
```

## Breaking changes & migration

None. Krypton editors remain the default.

## Developer documentation

- `Documents/Development/KryptonDesignerEditorSelection.md` (local only; not for the PR).

## Build log

![Build log](./4876-krypton-native-editor-switch-build.png)

## Checklist

- [x] Builds for `net472` and is C# 7.3 compatible where required
- [x] New compiler/analyzer warnings in touched code addressed
- [x] `Documents/Changelog/Changelog.md` updated
- [x] TestForm demo added or updated (features / observable bug fixes)
- [x] `Documents/Development/` guide added (substantial features)
- [x] Screenshots/GIFs included (UI changes)
- [x] Build log screenshot included
- [x] Breaking-change impact and TFM notes documented above
