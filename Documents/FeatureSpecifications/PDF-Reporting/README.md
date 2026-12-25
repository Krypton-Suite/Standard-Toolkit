# Krypton PDF and Reporting — Repository Milestone Pack

**Repository:** Krypton-Suite/Standard-Toolkit  
**Issue:** #4751 — KryptonPDFEditor Control  
**Working branch:** `4751-feature-request-kryptonpdfeditor-control-test`

## Mandatory repository constraints

Read root `AGENTS.md` before every implementation milestone. Preserve branch history and unrelated work. Re-check HEAD and working tree before edits. Do not force-push or open a PR without explicit user approval.

The repository-specific facts and accepted M01 architecture are documented in [M01 Architecture Review](M01-ARCHITECTURE-REVIEW.md). The M02 implementation and outstanding validation are recorded in [M02 Implementation Review](M02-IMPLEMENTATION-REVIEW.md). Changes were committed through GitHub; no local working tree or build/test environment was verified.

Key verified constraints:
- `Krypton.Toolkit.Utilities` and `Krypton.Dialogs` are WinForms-enabled projects; Dialogs references Utilities.
- Runtime projects must not reference WinForms Designer SDK or Design projects.
- The root `AGENTS.md` requires a full Visual Studio IDE build of `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx` for code changes. CLI builds are supplemental.
- Test projects use NUnit, target `net472`, and use the existing NUnit 4.6.1 / NUnit3TestAdapter 5.0.0 infrastructure. No xUnit or MSTest.
- Test output stays under each test project's own bin directory. Do not redirect suite output with `-o` into temporary folders under `Bin\`.
- Update TestForm and consumer demos for completed features, Changelog.md, scoped developer documentation, and local PR description/build-log evidence as required by AGENTS.md. Keep `Documents/Development/` and the local PR description out of pull requests.
- Do not open a PR without explicit user approval.

## Purpose

This pack converts the master specification into repository-specific, independently actionable milestones. The immediate #4751 delivery is a native PDF foundation, `KryptonPDFEditor` in Utilities and a read-only `KryptonPDFViewer` in Dialogs. Database reporting is explicitly staged as a later extension and must not delay the PDF controls.

## M01 architecture decision

M01's recommended contract is now recorded in [M01 Architecture Review](M01-ARCHITECTURE-REVIEW.md):

- Dedicated `Krypton.PDF.Engine` assembly under `Source/Krypton Components/Core/Krypton.PDF.Engine`.
- `netstandard2.0` target, explicitly overriding inherited WinForms/multi-target defaults; C# 7.3.
- BCL-only, platform-independent core with no project references and no System.Drawing/WinForms types in its public API.
- Utilities and Dialogs reference the core; the core references neither.
- Initially non-packable as an independent package; bundle the DLL in the existing `Krypton.Standard.Toolkit` aggregate package.
- M02 must prove the net472 consumer path and evaluated MSBuild properties. The TFM decision is not yet build-verified.
- Parser feature support and writer update semantics remain explicit M03/M04 gates.

The owner approved this architecture before M02 implementation. The project and model now exist, but the net472 build, full IDE build and aggregate package contents still require local verification.

## Execution protocol

1. Review the milestone index, dependency graph, ADRs and risks.
2. Select one milestone explicitly.
3. Re-read root `AGENTS.md` and implement only that milestone on the named branch.
4. Re-check branch HEAD and local working-tree status; preserve unrelated work.
5. Update the register and traceability with evidence.
6. Stop after handover. Do not auto-start the next milestone or open a PR.

## Pack contents

- `MILESTONE_INDEX.md`
- `MILESTONE_REGISTER.md`
- `DEPENDENCY_AND_TRACEABILITY.md`
- `ARCHITECTURE_DECISIONS_AND_RISKS.md`
- `IMPLEMENTATION_GUIDE.md`
- `M01-ARCHITECTURE-REVIEW.md`
- `M02-IMPLEMENTATION-REVIEW.md`
- `Milestones/M00...M12.md`
