# Implementation Guide

**Repository:** Krypton-Suite/Standard-Toolkit  
**Issue:** #4751 — KryptonPDFEditor Control  
**Working branch:** `4751-feature-request-kryptonpdfeditor-control-test`

## Mandatory repository constraints

Read root `AGENTS.md` before every implementation milestone. Preserve branch history and unrelated work. Re-check HEAD and working tree before edits. Do not force-push or open a PR without explicit user approval.

Repository facts verified at prompt-pack creation:
- `Krypton.Toolkit.Utilities` and `Krypton.Dialogs` are WinForms-enabled projects.
- `Krypton.Dialogs` currently references `Krypton.Toolkit.Utilities`.
- `Krypton.Toolkit.Utilities.Design` uses the WinForms Designer Extensibility SDK server for modern Windows TFMs; .NET Framework designer support follows the in-process pattern.
- NUnit test projects target `net472`; NUnit 4.6.1 and NUnit3TestAdapter 5.0.0 are supplied through the shared test build targets.
- Production projects inherit multi-target policy from `Source/Krypton Components/Directory.Build.props`. Current Debug builds may include net472/net48/net481 and modern Windows TFMs according to the installed MSBuild/SDK.
- New production code must remain compatible with net472 and the C# 7.3 ceiling unless an existing conditional modern-only path is justified.
- The root AGENTS.md requires a full Visual Studio IDE build of `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx`, TestForm updates and demos for features, Changelog updates, local PR description/build-log evidence, and repository-specific encoding rules. CLI build is supplemental.
- No PDF-named source files were found in the inspected branch tree at planning time. Baseline HEAD: `fedf43829798afbdcddee7767b04e46707f30c41`.

Architecture non-negotiables:
- PDF core is a separate project and has no WinForms, GDI+/System.Drawing, UI, or message-loop dependency.
- Do not put parser/model/writer/renderer code in Utilities or Dialogs.
- One shared PDF model/parser/writer/renderer serves programmatic use, editor, viewer and later reporting output.
- Viewer is strictly read-only; editor and report designer are distinct UI products.
- Reporting is a later extension and must not delay the original #4751 PDF controls.
- No third-party PDF engines/libraries, commercial PDF SDKs, browser viewer implementation, CLI/external PDF applications, proprietary copying or reverse engineering.
- ADO.NET providers may be optional; never a mandatory PDF-core dependency.
- Use NUnit; no xUnit/MSTest. Core tests must run headlessly.
- Avoid System.Drawing.Common in core contracts; use platform-neutral geometry/render-target abstractions.
- Do not assume the final core project path, assembly, TFM list or package inclusion: resolve these in architecture ADRs first.


## Order

1. M00 local baseline and inventory.
2. M01 architecture and project/TFM/package ADRs.
3. M02 core contracts and document model.
4. M03 parser, M04 writer, M05 renderer.
5. M06 viewer, M07 editor.
6. M08 design-time integration.
7. M12 PDF-only hardening/release gate.
8. M09–M11 only after explicit approval to expand into reporting.

## Repository validation

NUnit command entry point:

```powershell
dotnet test ".\Source\Unit Tests\Krypton.UnitTests.slnx" -c Debug -f net472
```

The required IDE build is the full solution `Source\Krypton Components\Krypton Toolkit Suite 2022 - VS2022.slnx` in Visual Studio 2022 or 2026, Debug, Build Solution. CLI builds are supplemental. Do not redirect suite project output using `-o` into temporary folders under `Bin\`.

Use existing NUnit fixtures and STA helpers for UI tests. Core tests must not require controls or a message loop. Keep test output in each test project's bin as prescribed by `Source/Unit Tests/README.md`.

## Integration and handover

Update project/package/solution/test entries deliberately. For completed UI features, update TestForm and add/append consumer demos in Standard-Toolkit-Demos following AGENTS.md. Capture required demo/gallery and local build-log evidence. Update Changelog.md and scoped feature documentation. Keep `Documents/Development/` files out of PRs. Write the local PR description but do not include it in the PR; do not open a PR without consent.

At each milestone report exact files, APIs, commands, target frameworks, tests, warnings, skipped checks, limitations and next recommendation. Stop; do not automatically start the next milestone.
