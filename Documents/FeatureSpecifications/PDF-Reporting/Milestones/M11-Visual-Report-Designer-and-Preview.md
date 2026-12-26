# M11 — Visual Report Designer and Preview

## Global constraints

- Work only on `4751-feature-request-kryptonpdfeditor-control-test`; re-check HEAD/working tree and preserve unrelated work. Read root `AGENTS.md`.
- Issue #4751 requires native `KryptonPDFEditor` in Utilities and a separate read-only `KryptonPDFViewer` in Dialogs, with no third-party PDF dependencies.
- Utilities and Dialogs are WinForms projects; Dialogs currently references Utilities. The PDF core must remain a separate platform-neutral project with no WinForms/System.Drawing/GDI+/UI/message-loop dependency.
- One shared PDF model/parser/writer/renderer serves programmatic use, both controls and later report output. Viewer remains strictly read-only.
- No third-party PDF engine, commercial SDK, browser-viewer implementation, external PDF CLI/app, proprietary copying or reverse engineering.
- Preserve net472 and C# 7.3 compatibility for shared production source unless an existing conditional modern-only path is justified. NUnit only; tests use the existing net472 NUnit infrastructure.
- Follow AGENTS.md: required full Visual Studio IDE build of `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx`; CLI is supplemental. Update TestForm, consumer demos, Changelog, scoped docs and local PR/build-log evidence as required. Keep Documents/Development files out of PRs. Do not open a PR without explicit user approval.
- Do not claim unverified builds/tests/designer/standards compliance. Record skipped validation.


## Scope gate

Requires explicit approval of reporting expansion and completion of M09/M10.

## Objective

Build separate `KryptonReportDesigner` and preview UI as views/editors over the shared report definition and execution services.

## Scope

- Visual canvas/page layout, section editing, drag/drop elements, field browser, property panel, parameters/formulas, sorting/grouping, conditional formatting, validation and diagnostics.
- Preview supports parameter entry, explicit execute/re-execute, progress/cancel, page navigation/zoom and PDF export through shared engine.
- Designer does not own query execution, formula evaluation, pagination or PDF serialization.
- Design-time DB behaviour is explicit, read-only, credential-free, optional and disabled by default; support sample data/cached schema and manual refresh.
- Correct Framework/modern designer integration according to AGENTS.md.
- Preserve unknown/unsupported report-definition content when practical.

## Mandatory round trips

1. Programmatically create/edit report → open/save in designer → load programmatically; assert semantic preservation.
2. Visually create/edit report → save → load programmatically; assert semantic preservation.
3. Verify unsupported fields are not silently discarded.

## Tests and acceptance

NUnit model/round-trip/serialization tests; safe design-time construction; preview execution and cancellation; UI accessibility/theme/RTL tests. Designer is a model editor, not a separate reporting engine; no credentials/runtime state serialized.
