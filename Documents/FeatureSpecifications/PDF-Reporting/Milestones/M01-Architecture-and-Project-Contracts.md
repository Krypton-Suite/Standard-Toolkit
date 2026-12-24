# M01 — Architecture and Project Contracts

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

Approve the architecture and project integration before creating PDF implementation code.

## Tasks

1. Use M00 findings to evaluate dedicated core project placement, name, namespace, assembly, strong-name signing and package inclusion.
2. Decide core target frameworks. Evaluate netstandard2.0 versus explicit non-Windows TFMs/multi-targeting against net472 consumers and modern supported consumers. Do not inherit WinForms-only target frameworks blindly.
3. Decide how the project imports/overrides shared Directory.Build props/targets without inheriting UseWindowsForms or WindowsDesktop dependencies.
4. Map project references: core must not reference Utilities, Dialogs, Toolkit, Themes, WinForms or design assemblies. Utilities and Dialogs may reference core.
5. Define API layers: document model, parser, writer, renderer, resources/fonts/images, diagnostics, options, cancellation/progress, ownership/disposal.
6. Decide supported initial PDF feature subset and unsupported/encrypted-file policy.
7. Define security/resource limits and malformed-input policy.
8. Define platform-neutral rendering contract without System.Drawing/GDI+ in core public APIs.
9. Define test project placement, test solution entry, architecture tests, package/solution integration and CI requirements.
10. Record ADRs with context/options/decision/rationale/consequences and identify choices requiring user approval.

## Deliverables

Approved dependency graph; TFM matrix; project-file plan; API boundary diagram; ADR-001 through ADR-007 resolved or explicitly flagged; architecture-test plan; migration/integration sequence.

## Acceptance

No circular references; no WinForms dependency in core; net472 consumer path demonstrated by a build spike or documented evidence; no package/project placement guessed; user-facing unresolved decisions clearly called out.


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
