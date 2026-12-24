# M08 — WinForms Design-Time Integration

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

Provide repository-correct Toolbox/designer support for PDF editor and viewer without leaking design-time dependencies into runtime core.

## Scope

- Inspect the exact modern WinForms Designer Extensibility SDK pattern in AGENTS.md and `Krypton.Toolkit.Utilities.Design`.
- .NET Framework uses in-process designer conventions; modern Windows TFMs use out-of-process DesignToolsServer.
- Link designer source into the matching `Krypton.Toolkit.Utilities.Design` project; do not create duplicate designer source trees or public designer types.
- Use correct conditional Designer metadata/type routing and SDK assembly constants. Respect C# 7.3 designer source ceiling and required `#if KRYPTON_WINFORMS_DESIGNER_SDK`/compatibility helpers.
- Add Toolbox metadata/bitmaps only as appropriate and safe for all target frameworks.
- Provide property categories, TypeConverters/UITypeEditors/action lists only where useful.
- Fresh controls must show untouched/default PropertyGrid state; use existing designer serialization tests and factory-default conventions.
- Designer load must use placeholders and must not parse PDFs, query databases, access network/printers or require runtime files.
- Never serialize document contents, streams, credentials, runtime execution state or large resource payloads.
- Verify package inclusion and server deployment for modern TFMs.

## Tests

NUnit designer serialization defaults, metadata and safe-construction tests. If practical, open/save/reopen forms in supported Visual Studio designer versions and record manual evidence.

## Acceptance

Correct Framework and modern designer paths; no runtime core reference to Design assemblies; no automatic I/O; no serialized document state; Toolbox defaults pass; full IDE build status recorded.
