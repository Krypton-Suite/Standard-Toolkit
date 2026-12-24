# Krypton PDF and Reporting — Repository Milestone Pack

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


## Purpose

This pack converts the updated master specification into repository-specific, independently actionable prompts. The immediate #4751 delivery is a native PDF foundation, `KryptonPDFEditor` in Utilities and a read-only `KryptonPDFViewer` in Dialogs. Database reporting is explicitly staged as a later extension.

## Critical architecture recommendation

Create a dedicated platform-independent PDF core project. Utilities and Dialogs reference it; the core references neither UI project. The physical location, assembly/namespace, signing, TFM strategy, solution entries and package inclusion require M01 ADR approval.

## Execution protocol

1. Review the milestone index, dependency graph, ADRs and risks.
2. Select one milestone explicitly.
3. Implement only that milestone on the named branch.
4. Re-check HEAD and working tree; never overwrite unrelated work.
5. Update register and traceability with evidence.
6. Stop after handover. Do not auto-start the next milestone or open a PR.

## Pack contents

- `MILESTONE_INDEX.md`
- `MILESTONE_REGISTER.md`
- `DEPENDENCY_AND_TRACEABILITY.md`
- `ARCHITECTURE_DECISIONS_AND_RISKS.md`
- `IMPLEMENTATION_GUIDE.md`
- `Milestones/M00...M12.md`
