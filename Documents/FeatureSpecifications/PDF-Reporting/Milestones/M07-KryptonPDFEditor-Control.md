# M07 — KryptonPDFEditor Control

## Global constraints

- Work only on `4751-feature-request-kryptonpdfeditor-control-test`; re-check HEAD/working tree and preserve unrelated work. Read root `AGENTS.md`.
- Issue #4751 requires native `KryptonPDFEditor` in Utilities and a separate read-only `KryptonPDFViewer` in Dialogs, with no third-party PDF dependencies.
- Utilities and Dialogs are WinForms projects; Dialogs currently references Utilities. The PDF core must remain a separate platform-neutral project with no WinForms/System.Drawing/GDI+/UI/message-loop dependency.
- One shared PDF model/parser/writer/renderer serves programmatic use, both controls and later report output. Viewer remains strictly read-only.
- No third-party PDF engine, commercial SDK, browser-viewer implementation, external PDF CLI/app, proprietary copying or reverse engineering.
- Preserve net472 and C# 7.3 compatibility for shared production source unless an existing conditional modern-only path is justified. NUnit only; tests use the existing net472 NUnit infrastructure.
- Follow AGENTS.md: required full Visual Studio IDE build of `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx`; CLI is supplemental. Update TestForm, consumer demos, Changelog, scoped docs and local PR/build-log evidence as required. Keep Documents/Development files out of PRs. Do not open a PR without explicit user approval.
- Do not claim unverified builds/tests/designer/standards compliance. Record skipped validation.


## Objective

Implement editable `KryptonPDFEditor` in `Krypton.Toolkit.Utilities` over the shared core. The control is a UI adapter, not the document model or PDF serializer.

## Scope

- Create/open/close/save and dirty-state management.
- Page navigation, add/remove/reorder/duplicate only where supported by the writer/model.
- Select and manipulate supported text/image/vector objects; add/move/resize/delete supported content.
- Zoom, scroll, keyboard commands, selection feedback, property/tool surfaces and context commands as appropriate.
- Async load/save, cancellation, progress, diagnostics and explicit file/stream ownership.
- Undo/redo only if a command model can provide reliable transactional semantics; otherwise document deferral.
- Integrate Krypton palette/theme, high contrast, accessibility, localisation, RTL and DPI conventions.
- Do not claim arbitrary editing of every existing PDF text/object. Define precisely which parsed structures are editable and which operations are overlays/new content.
- Add/append TestForm consumer demonstration and documentation.

## Tests

NUnit tests for document lifecycle, page operations, command state, object selection/manipulation, dirty state, undo/redo if implemented, save/reopen, stream ownership, cancellation and disposal. UI tests use existing STA helpers. Verify that editor mutations update the shared model and serialized output.

## Acceptance

Editor uses the shared core/writer; no duplicate PDF model or writer; feature limitations are explicit; TestForm/demo/docs and build evidence meet AGENTS.md.
