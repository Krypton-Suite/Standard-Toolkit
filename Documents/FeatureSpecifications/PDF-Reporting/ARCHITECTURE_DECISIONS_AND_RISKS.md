# Architecture Decisions and Risk Register

## ADR-001 — Dedicated PDF core

**Direction required; physical placement pending.** Utilities and Dialogs are WinForms projects; neither can host the core. Create a dedicated core project; UI projects reference it; core references neither. Decide folder, assembly, namespace, strong-name key and package inclusion after examining the full graph.

## ADR-002 — Core target frameworks

**Open.** Evaluate netstandard2.0 versus explicit non-Windows TFMs or a multi-target strategy. Criteria: net472 consumer compatibility, all supported modern consumers, API availability, CI/VS support, no WindowsDesktop dependency and package composition. Do not blindly inherit WinForms TFM policy.

## ADR-003 — Language version

New shared production code must remain within C# 7.3 unless an existing conditional modern-only source path is explicitly justified.

## ADR-004 — Rendering abstraction

**Open.** Choose a platform-neutral drawing command/render-target contract. Keep System.Drawing/GDI+/WinForms out of core public APIs. Test with a recording target.

## ADR-005 — Initial PDF feature subset

**Open.** Define PDF versions, xref variants, object streams, filters, fonts, images, transparency, encryption policy, annotations/forms, unsupported feature diagnostics and resource limits before parser coding.

## ADR-006 — Writer strategy

**Open.** Define full rewrite vs incremental update, deterministic object numbering, xref/trailer generation, stream filters and unknown-object preservation.

## ADR-007 — UI integration and packaging

**Open.** Decide project references, solution entries, package composition, signing, test projects and modern/Framework designer paths.

## ADR-008/009 — Report schema and providers

Deferred to M09. Decide JSON/XML, versioning, unknown-node preservation, ADO.NET provider registration, runtime secret injection and restricted formula grammar.

## ADR-010 — Standards claims

Policy decided: maintain an explicit support matrix. Do not claim PDF/A, PDF/X, PDF/UA, encryption, signatures or tagged-PDF conformance without full implementation and validation.

## Risk register

| ID | Risk | Mitigation |
|---|---|---|
| R01 | WinForms/System.Drawing leaks into core | Separate project and architecture tests |
| R02 | Inappropriate inherited Windows-only TFM | ADR-002 and build spike |
| R03 | Unbounded PDF scope | Explicit feature matrix |
| R04 | Malformed files exhaust CPU/memory | Limits, cancellation, adversarial corpus |
| R05 | Unsupported content silently lost | Preserve unknown objects where feasible; diagnostics |
| R06 | Separate viewer/editor renderers emerge | Shared core and integration tests |
| R07 | Viewer mutates document | Read-only facade and mutation tests |
| R08 | Designer serializes documents/secrets | Safe defaults and serialization tests |
| R09 | Designer SDK integration violates repo pattern | Follow AGENTS.md dual-compile/type-routing guidance |
| R10 | net472/C# 7.3 regression | Framework and language compatibility checks |
| R11 | Shared Bin outputs are redirected/poisoned | Follow Unit Tests README; never use temporary -o under Bin |
| R12 | Reporting delays original #4751 | Keep M09–M11 separately gated |
| R13 | SQL/formula execution unsafe | Parameters, restricted grammar, limits |
| R14 | Standards claims exceed support | Feature matrix and conformance tests |
| R15 | CLI-only validation | Full IDE build and local build-log evidence |
