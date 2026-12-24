# M02 — PDF Core Contracts and Document Model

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

Create the approved platform-neutral core project and foundational document model. Do not implement a complete parser, writer, renderer or UI.

## Tasks

1. Implement the project exactly as approved in M01; verify TFM and language compatibility.
2. Define document, page, object, resource, metadata, page geometry and coordinate types.
3. Define immutable/value types where suitable; document identity and mutation semantics.
4. Define resource ownership, stream lifetime, disposal and clone/copy behaviour.
5. Define load/save/render option objects, diagnostics, exception taxonomy, cancellation and progress contracts.
6. Define extension points for fonts, images and render targets without WinForms/System.Drawing references.
7. Add validation for dimensions, rotations, page boxes, object/resource identity and invalid state.
8. Ensure no public API exposes WinForms, GDI+, System.Drawing.Common, UI event types or message-loop assumptions.
9. Add architecture tests that inspect assembly references and public API surface for prohibited dependencies.

## NUnit coverage

Document/page creation, page ordering, metadata, geometry, validation failures, resource lifetime, ownership/disposal, clone semantics, concurrency contract and headless use. Run tests on net472 test target.

## Acceptance

Core builds on approved TFMs; headless tests use no control/message loop; architecture tests enforce boundaries; API documentation states ownership/threading/validation; no PDF parsing or rendering feature is falsely advertised.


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
