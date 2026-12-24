# M12 — Integration, Hardening and Version 120 Readiness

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

Integrate only the milestones explicitly approved and completed; establish evidence-based release readiness.

## Scope

- Full suite IDE build in Visual Studio 2022/2026 using `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx`, Debug; CLI builds are supplemental.
- Run full NUnit solution and focused test suites; record test counts, skips, environment and results.
- Build relevant production TFMs, including net472 and all approved modern targets.
- Architecture checks: no WinForms/System.Drawing in core, no circular refs, no forbidden PDF engines, no design-time leakage.
- PDF malformed-input/security/resource-limit and interoperability corpus tests.
- UI accessibility, keyboard, high contrast, palette/theme, localisation, Unicode, RTL and DPI checks.
- Performance/resource tests for large docs, thumbnails, caches, streams and disposal.
- Verify package inclusion, signing, deployment and designer server contents.
- Update DocFX/API docs, feature/limitations matrix, developer docs, samples and TestForm.
- Update Changelog.md for completed feature slices.
- Create local PR description and include actual successful build-log screenshot as AGENTS.md requires; do not include local PR description in PR.
- Report unsupported features accurately; no unverified PDF/A, PDF/X, PDF/UA, encryption/signature or Crystal compatibility claims.

## Acceptance

Every traceability requirement has evidence; all applicable AGENTS.md gates are satisfied; skipped tests are not presented as passed; known risks/deferred features documented; no PR opened without explicit consent.
