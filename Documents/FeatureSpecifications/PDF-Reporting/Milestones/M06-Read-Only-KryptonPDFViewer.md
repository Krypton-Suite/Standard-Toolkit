# M06 — Read-only KryptonPDFViewer

## Global constraints (apply to this milestone)

- Work only on `4751-feature-request-kryptonpdfeditor-control-test`; re-check HEAD/working tree and preserve unrelated changes. Read root `AGENTS.md`.
- Issue #4751 specifically requests a native `KryptonPDFEditor` in `Krypton.Toolkit.Utilities` and a separate read-only `KryptonPDFViewer` in `Krypton.Dialogs`, without third-party PDF dependencies.
- Utilities and Dialogs are WinForms projects; Dialogs currently references Utilities. Neither is a valid home for PDF core.
- The PDF core must be a separate project with no WinForms, GDI+/System.Drawing, UI or message-loop dependency. UI projects reference core; core references neither UI project.
- Use one shared model/parser/writer/renderer for programmatic use, editor, viewer and later report output. Viewer must be strictly read-only.
- No PDFium, MuPDF, iText, PdfSharp, Syncfusion, Telerik, DevExpress, Aspose, IronPDF, QuestPDF, commercial SDK, browser-viewer implementation, external PDF application/CLI or hosted PDF service. No proprietary copying or reverse engineering.
- Preserve net472 compatibility and C# 7.3 ceiling for new shared production source unless a conditional modern-only path is already established. Inspect actual TFM policy before editing.
- Use NUnit only. Test projects target net472; use repository's existing NUnit 4.6.1 / NUnit3TestAdapter 5.0.0 setup.
- Keep core headless and avoid System.Drawing.Common in core contracts. Use platform-neutral geometry and render-target abstractions.
- Follow AGENTS.md: full Visual Studio IDE build of `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx` is mandatory for code changes; CLI build is supplemental. Update TestForm and consumer demos for features, Changelog.md, scoped docs, local PR description and successful build-log screenshot as required. Keep Documents/Development files out of PRs. Do not open a PR without explicit user instruction.
- Do not claim builds/tests/designer/standards compliance unless actually verified. Record skipped validation.


## Objective

Implement the separate, strictly read-only `KryptonPDFViewer` in `Krypton.Dialogs`, using M02/M03/M05 shared core services.

## Tasks

1. Confirm public namespace, control/dialog shape and project placement with existing Dialogs conventions.
2. Provide open/load/close, page count/current page, page navigation, zoom, scroll and single/continuous page presentation.
3. Add thumbnails/document information/search/text selection/copy only where the core supports them.
4. Ensure all UI rendering calls the shared renderer; do not implement another parser or drawing engine.
5. Expose only read-only document APIs. No add/remove/reorder/edit/save mutation methods.
6. Define file/stream ownership, async loading, cancellation, progress, errors and unsaved state (viewer has no document edits).
7. Integrate palette/theme, high contrast, keyboard, accessibility, RTL, DPI and localisation patterns.
8. Provide safe designer placeholder; never parse files or access network/printer/database when designer loads.
9. Add TestForm demonstration and consumer docs.

## NUnit/UI coverage

Construction/disposal, empty state, document load/close, page navigation, zoom, scroll, read-only API/mutation guarantees, file/stream ownership, cancellation, accessibility metadata and resource cleanup. Use existing STA/WinForms test helpers.

## Acceptance

Viewer renders through shared core; public API is demonstrably read-only; no duplicated PDF implementation; TestForm demo and docs updated; IDE build validation recorded.


## Execution and handover

- Re-check branch/HEAD and working tree before changes.
- Implement only this milestone; stop if an unresolved ADR blocks correctness.
- Add/update NUnit tests and record exact test commands/results.
- Build affected TFMs, then perform the required full Visual Studio IDE solution build if available; CLI is supplemental.
- Update milestone register, traceability and risk register with evidence. Update docs, TestForm, demos and Changelog as required by AGENTS.md.
- Report exact changed files, public APIs, build/test results, skipped checks, limitations and next recommendation. Do not start the next milestone automatically and do not open a PR without consent.

## Definition of Done

- [ ] Scope/non-goals respected.
- [ ] Architecture/dependency boundaries preserved.
- [ ] net472/C# 7.3 compatibility maintained where applicable.
- [ ] No forbidden dependency introduced.
- [ ] NUnit tests pass and evidence is recorded.
- [ ] Relevant builds and full IDE build status recorded honestly.
- [ ] Security, limits, cancellation, ownership and disposal handled where relevant.
- [ ] Documentation and required demo/changelog artefacts updated.
- [ ] Register and traceability updated.
