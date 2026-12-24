# Architecture Decisions and Risk Register

The detailed M01 review, repository evidence, dependency graph, target-framework contract and implementation gates are recorded in [M01 Architecture Review](M01-ARCHITECTURE-REVIEW.md).

## ADR-001 — Dedicated PDF core

**Resolved as the M01 recommendation.** Create `Source/Krypton Components/Core/Krypton.PDF/Krypton.PDF.csproj`, assembly/root namespace `Krypton.PDF`. Sign with the existing `$(KryptonStrongNameKeyFile)`. The core has zero project references and contains no UI/platform-specific implementation. Initially `IsPackable=false`; the existing `Krypton.Standard.Toolkit` aggregate package explicitly bundles the assembly. No separate package ID is introduced.

## ADR-002 — Core target frameworks

**Resolved as the M01 recommendation.** Target `netstandard2.0` only. Explicitly clear inherited `TargetFrameworks`, set `TargetFramework=netstandard2.0`, set `UseWindowsForms=false`, and avoid WindowsDesktop references. Preserve shared version/output conventions. M02 must verify evaluated MSBuild properties and prove a net472 consumer reference; this decision is not yet build-verified.

## ADR-003 — Language version

**Resolved.** New shared PDF production source remains C# 7.3. Do not use nullable-reference syntax, records, file-scoped namespaces, or other newer language features in this assembly.

## ADR-004 — Rendering abstraction

**Resolved at the architectural boundary.** Use library-owned geometry/value types and a platform-neutral render-target or display-command contract. No `System.Drawing`, GDI+, WinForms, `Graphics`, `Bitmap`, `Image`, `Control`, or printer API may appear in the core public API. Exact method/type design belongs to M02.

## ADR-005 — Initial PDF feature subset

**Open; M03 gate.** Before parser implementation, define the supported PDF version(s), cross-reference variants, object streams, filters, fonts, images, transparency, annotations/forms, encryption policy, unsupported-feature diagnostics and resource limits. Do not claim standards conformance beyond tested features.

## ADR-006 — Writer strategy

**Open; M04 gate.** Decide full rewrite versus incremental update, deterministic object numbering, xref/trailer generation, stream filters and unknown-object preservation after the object model and parser design are reviewed.

## ADR-007 — UI integration and packaging

**Resolved as an integration contract.** Utilities and Dialogs reference the core; the core references neither. The aggregate package includes the PDF assembly and matching XML documentation/symbols according to package policy. Design-time assemblies remain separate and runtime projects never reference Design projects or the Designer SDK. Exact project/solution/package edits are made with project creation, not in this documentation-only M01 review.

## ADR-008/009 — Report schema and providers

Deferred to M09. Decide JSON/XML, versioning, unknown-node preservation, ADO.NET provider registration, runtime secret injection and restricted formula grammar only after explicit approval to expand into reporting.

## ADR-010 — Standards claims

**Resolved policy.** Maintain an explicit support matrix. Do not claim PDF/A, PDF/X, PDF/UA, tagged-PDF, encryption, signatures or other conformance/capabilities without implementation and validation evidence.

## Risk register

| ID | Risk | Mitigation |
|---|---|---|
| R01 | WinForms/System.Drawing leaks into core | Separate assembly; project/assembly architecture tests |
| R02 | Inherited Windows-only TFM/defaults contaminate core | Explicit netstandard2.0 overrides; evaluated-property and net472 build spike |
| R03 | Unbounded PDF scope | Explicit feature matrix before parser implementation |
| R04 | Malformed files exhaust CPU/memory | Configurable limits, cancellation, adversarial corpus |
| R05 | Unsupported content silently lost | Preserve unknown objects where safe; diagnostics and round-trip tests |
| R06 | Separate viewer/editor renderers emerge | Shared core and integration tests |
| R07 | Viewer mutates document | Read-only facade and mutation tests |
| R08 | Designer serializes documents/secrets | Safe defaults and serialization tests |
| R09 | Designer SDK integration violates repo pattern | Follow AGENTS.md dual-compile/type-routing guidance |
| R10 | net472/C# 7.3 regression | net472 reference spike and language compatibility checks |
| R11 | Shared Bin outputs are redirected/poisoned | Follow Unit Tests README; never use temporary `-o` under Bin |
| R12 | Reporting delays original #4751 | Keep M09–M11 separately gated |
| R13 | SQL/formula execution unsafe | Parameters, restricted grammar, limits |
| R14 | Standards claims exceed support | Feature matrix and conformance tests |
| R15 | CLI-only validation | Full IDE build and local build-log evidence per AGENTS.md |
| R16 | Aggregate package omits new core DLL | Explicit aggregate inclusion and nupkg-content verification |
| R17 | GitHub-only review misses local user changes | Verify local branch/status before any local edits or commits |
