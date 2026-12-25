# Dependency Graph and Requirements Traceability

## Dependency graph

```mermaid
flowchart TD
 M00["M00 Repository baseline"] --> M01["M01 Architecture"]
 M01 --> M02["M02 PDF model"]
 M02 --> M03["M03 Parser"]
 M02 --> M04["M04 Writer"]
 M02 --> M05["M05 Renderer"]
 M03 --> M05
 M05 --> M06["M06 Viewer"]
 M04 --> M07["M07 Editor"]
 M05 --> M07
 M06 --> M08["M08 Design-time"]
 M07 --> M08
 M01 --> M09["M09 Reporting model/data"]
 M02 --> M09
 M09 --> M10["M10 Report execution/PDF"]
 M04 --> M10
 M05 --> M10
 M09 --> M11["M11 Report designer"]
 M10 --> M11
 M08 --> M12["M12 Hardening"]
 M10 --> M12
 M11 --> M12
```

M09–M11 are later scope and do not block the original PDF controls.

## M01 project contract

```mermaid
flowchart TD
 PDF["Krypton.PDF.Engine\nnetstandard2.0 / BCL only"]
 UTIL["Krypton.Toolkit.Utilities\nWinForms"]
 DIALOGS["Krypton.Dialogs\nWinForms"]
 AGG["Krypton.Standard.Toolkit\naggregate package"]
 TESTS["Krypton.PDF.Engine.Tests\nNUnit / net472"]
 UTIL --> PDF
 DIALOGS --> PDF
 TESTS --> PDF
 AGG --> PDF
 DIALOGS --> UTIL
```

The core must have no project references and must not reference WinForms, WindowsDesktop, GDI+, System.Drawing, Toolkit, Shared, Utilities, Dialogs, Themes, Drawing or Design assemblies. The M02 project, model, tests and aggregate package wiring are now present; the net472 reference, evaluated properties, built assembly references and produced nupkg remain unverified. See [M01 Architecture Review](M01-ARCHITECTURE-REVIEW.md) and [M02 Implementation Review](M02-IMPLEMENTATION-REVIEW.md).

## Traceability

| Requirement | Milestones | Verification |
|---|---|---|
| Repository/Krypton conventions | M00/M01 | Project graph, baseline, ADR review |
| Independent PDF core | M01/M02 | Architecture tests for forbidden assembly/type references |
| netstandard2.0/net472 compatibility | M01/M02 | Evaluated MSBuild properties and an actual net472 consumer build spike |
| Clean-room/no forbidden engine | M01–M05/M12 | Dependency and licence audit |
| Aggregate package includes core | M01/M02/M12 | Explicit project and DLL/XML/PDB package wiring added; inspect produced nupkg paths and dependency groups (pending) |
| Document/page/geometry/metadata model | M02 | NUnit model, geometry, lifecycle and architecture tests (authored; execution pending) |
| Safe PDF parsing | M03/M12 | Malformed corpus, limits, cancellation |
| PDF creation/serialization | M04 | Load-save-load and independent-viewer interoperability |
| Shared platform-neutral rendering | M05 | Recording render target, geometry tests |
| Read-only viewer | M06 | API/mutation tests |
| Editable editor | M07 | Command/model/save-reopen tests |
| Toolbox/designer | M08 | Designer load/save/reopen and serialization tests |
| NUnit/net472 compatibility | All implementation milestones | NUnit suite and framework builds |
| TestForm demos/docs/changelog | M06–M08/M12 | Build/run and documented evidence |
| Provider-neutral report model | M09 | Schema and provider tests |
| Safe formulas/SQL | M09/M10/M12 | Parameter-binding and sandbox tests |
| Pagination/shared PDF output | M10 | Multi-page and shared-writer tests |
| Report designer round-trip | M11 | Semantic programmatic↔visual round-trip |
| Security/performance/accessibility/RTL | Relevant UI/core milestones and M12 | Bounded-resource, UI, localisation and accessibility audits |
| Full IDE build/PR evidence | M12 | Visual Studio solution build and local build-log screenshot |

Update this matrix whenever milestone scope changes. A cross-cutting item must have an explicit owner and test/evidence.
