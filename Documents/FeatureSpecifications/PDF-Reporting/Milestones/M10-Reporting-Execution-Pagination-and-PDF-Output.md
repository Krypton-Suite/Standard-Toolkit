# M10 — Reporting Execution, Pagination and PDF Output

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

Requires explicit approval of reporting expansion and completion of M09.

## Objective

Implement headless report execution, layout and PDF output through the existing shared PDF engine.

## Scope

- Parameters, field binding, calculated fields and restricted formula evaluation.
- Filtering, sorting, nested grouping, null/culture semantics and aggregates (sum/count/average/min/max/running/distinct where supported).
- Report/page/group headers and footers, detail sections, dynamic height, text wrapping, borders, visibility, keep-together and page breaks.
- Tables and common elements; subreports only with explicit recursion/query strategy and limits.
- Deterministic measurement and pagination; no overlaps/clipping; repeated headers and page numbering.
- Query timeout, cancellation, progress, row/memory/recursion limits and diagnostics.
- Use the shared PDF document model/writer/renderer. Do not implement a report-specific PDF writer or use third-party chart/PDF engines.
- Chart/cross-tab support only if separately approved and supported by the feature matrix.

## Tests

Formula sandbox and type/null rules, SQL parameter binding, filter/sort/group/aggregate semantics, pagination boundaries, wrapping, page breaks, repeated headers, multi-page output, cancellation, resource limits and report-to-PDF interoperability.

## Acceptance

Reports execute without WinForms/designer; PDF output is produced through shared core; multi-page output is deterministic; unsupported features are explicit.
