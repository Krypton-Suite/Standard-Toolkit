# M03 — PDF Parser and Safe Loading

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

Implement a clean-room parser for the precise initial feature subset approved in M01, using M02 model/contracts.

## Tasks

1. Define tokenizer/lexer rules for PDF syntax, whitespace, comments, names, numbers, strings, arrays, dictionaries, references and streams.
2. Parse indirect objects, dictionaries, arrays, literal/hex strings, stream boundaries and object references.
3. Implement approved cross-reference table/trailer and page-tree handling. Add xref streams/object streams only if included in the approved feature matrix.
4. Implement only explicitly approved filters and decoding. Reject unsupported filters and encryption safely with structured diagnostics.
5. Handle malformed, truncated, cyclic, duplicate, oversized and inconsistent structures predictably.
6. Preserve unknown objects where practical; never silently discard data without documenting policy.
7. Enforce file, object, recursion, nesting, stream/decompression, page-count, memory and execution limits. Support cancellation.
8. Do not execute actions, JavaScript, embedded content or external references.
9. Maintain stream ownership and deterministic error recovery; do not swallow parser errors into partial success without explicit diagnostics.

## NUnit coverage

Valid corpus samples, syntax edge cases, malformed/truncated inputs, bad references, xref errors, cyclic page trees, unsupported filters/encryption, limit boundaries, cancellation, disposal and adversarial expansion cases. Tests must be legally usable and committed with provenance.

## Acceptance

Supported files parse deterministically; unsupported/corrupt files fail safely; resource limits are demonstrably enforced; parser emits the shared M02 model; feature matrix documents exact support.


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
