# M00 — Repository Investigation and Baseline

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

Complete a verified inventory and local baseline before implementation. Do not modify production code.

## Tasks

1. Confirm current branch and HEAD; inspect working-tree state and identify existing user changes.
2. Read all relevant root AGENTS.md sections and repository docs.
3. Inspect the full VS2022 .slnx, UnitTests .slnx, root/Components/Test Directory.Build props/targets, shared compile props, packaging projects, signing and CI workflows.
4. Map references for Utilities, Dialogs, Utilities.Design, Toolkit.Design, shared projects, TestForm and test projects.
5. Record production TFMs per configuration and C# language-version rules. Confirm NUnit packages/test command from Source/Unit Tests/README.md.
6. Search all branches/files for PDF-related source, package references, issue-linked prior work and any existing abstractions.
7. Inspect drawing/rendering, palette, dialogs, accessibility, localisation, RTL, DPI, file/stream ownership and designer patterns that can be reused.
8. Establish baseline build/test evidence where environment permits; do not alter repository state to make a baseline pass.
9. Produce project/dependency graph, target-framework matrix, relevant-file inventory, build/test baseline, known risks and recommendations for M01.

## Deliverables

- Inventory of exact paths/projects and current project references.
- Baseline branch/HEAD and clean/dirty status.
- TFM/language/test matrix.
- Candidate core-project locations and package/solution impact.
- Existing drawing/rendering abstractions and reusable UI patterns.
- Open questions and initial risk list.

## Acceptance

No implementation changes; no unrelated files changed; all findings distinguish verified facts from hypotheses; commands and results are recorded. If local build/IDE access is unavailable, say so explicitly.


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
