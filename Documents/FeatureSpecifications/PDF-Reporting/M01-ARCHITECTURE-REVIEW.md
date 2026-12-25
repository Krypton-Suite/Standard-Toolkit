# M01 — Architecture Review and Project Contracts

**Repository:** `Krypton-Suite/Standard-Toolkit`  
**Issue:** #4751 — KryptonPDFEditor Control  
**Branch:** `4751-feature-request-kryptonpdfeditor-control-test`  
**Review baseline:** `c6e2ad3de871fcf55910df9261a4c7d8d7fd3a03`  
**Scope:** Architecture and project contracts only. No production code or project files are created in M01.

## 1. Repository facts verified from the branch

The following facts were read from the branch at the review baseline:

- Root `AGENTS.md` is mandatory. It requires a full Visual Studio IDE build of `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx` for code changes; CLI/project builds are supplemental.
- New library projects belong under `Source/Krypton Components/Core`, `Design`, or `Utilities`. The Core solution folder contains shared infrastructure projects; Utilities and Dialogs are under `Source/Krypton Components/Utilities`.
- `Krypton.Toolkit.Utilities` is a signed, WinForms-enabled multi-target project. Its root namespace and assembly name are `Krypton.Toolkit.Utilities`; it references Toolkit, Navigator, Ribbon, Workspace, Graphs, Shared and Resources.
- `Krypton.Dialogs` is a signed, WinForms-enabled multi-target project. It references Toolkit, Utilities, Graphs and Shared. The existing dependency direction is therefore Dialogs → Utilities.
- `Krypton.Toolkit.Utilities.Design` is a separate design-time project. Its modern designer server uses the repository's WinForms Designer Extensibility SDK integration. Runtime assemblies must not reference Design projects or the Designer SDK.
- `Source/Krypton Components/Directory.Build.props` imports the root props, establishes the Toolkit multi-target policy, sets `LangVersion=preview`, and configures shared output/package paths. Its target list varies by configuration, Visual Studio/MSBuild version and build properties.
- `Source/Krypton Components/Directory.Build.targets` manages common output paths and package framework-folder naming. New projects must not bypass this policy accidentally.
- `Krypton.Standard.Toolkit` is an aggregate package. It explicitly references component projects and explicitly gathers their binaries, XML documentation and optional symbols into the package. Adding a project reference alone is not sufficient evidence that a new DLL is included in the package.
- Unit-test projects are under `Source/Unit Tests`, target `net472`, and use NUnit 4.6.1 with NUnit3TestAdapter 5.0.0. The test solution is `Source/Unit Tests/Krypton.UnitTests.slnx`. The repository explicitly prohibits xUnit and MSTest.
- The suite solution is `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx`.

### Verification limits

This review used the GitHub branch contents and tree. It did not inspect a local working tree, so local uncommitted changes and local IDE/SDK availability are **not verified**. No local build, test, package, or Visual Studio IDE operation was run. The baseline commit above is verified as the branch head at the start of this review; it is not a claim about the user's local checkout.

## 2. Recommended project and assembly contract

Create the dedicated PDF engine in a later implementation milestone at:

```text
Source/Krypton Components/Core/Krypton.PDF.Engine/
    Krypton.PDF.Engine.csproj
    ...
```

| Contract | Recommendation |
|---|---|
| Project | `Krypton.PDF.Engine` |
| Assembly | `Krypton.PDF.Engine.dll` |
| Root namespace | `Krypton.PDF.Engine` |
| Public namespaces | `Krypton.PDF.Engine` and focused child namespaces such as `Krypton.PDF.Engine.Model`, `Krypton.PDF.Engine.IO`, `Krypton.PDF.Engine.Rendering`, `Krypton.PDF.Engine.Diagnostics` |
| Strong naming | Sign with the existing `Common/StrongKrypton.snk` via `$(KryptonStrongNameKeyFile)`, matching the runtime libraries |
| Packaging | Initially `IsPackable=false`; include the runtime assembly in the existing `Krypton.Standard.Toolkit` aggregate package. Do not create a separate NuGet ID in this milestone |
| External dependencies | None for the PDF core; use the BCL only |
| Platform contract | No WinForms, WindowsDesktop, GDI+, `System.Drawing`, `System.Drawing.Common`, UI, printer, or message-loop dependency |

The Core location is recommended because the engine is a shared runtime foundation consumed by multiple UI products. It must remain a distinct assembly: it must not be compiled into Utilities or Dialogs, and it must not reference either of them. The project should remain straightforward to extract into a separately maintained package in the future, but independent publication is not part of the initial package plan.

## 3. Target-framework and language decision

**Recommended target: `netstandard2.0` only.**

| Consumer | Compatibility basis |
|---|---|
| .NET Framework 4.7.2 | .NET Framework 4.7.2 supports .NET Standard 2.0 libraries |
| .NET Framework 4.8 / 4.8.1 | Supports .NET Standard 2.0 libraries |
| .NET 8+ Windows Forms consumers | Supports .NET Standard 2.0 libraries |
| Future non-Windows .NET consumers | The core remains consumable without Windows Desktop APIs |

Reasons:

1. It supplies one engine binary for all current Windows Forms target frameworks rather than multiplying identical engine builds across Windows-specific TFMs.
2. It gives a supported compatibility path for the repository's net472 consumer floor.
3. It avoids binding the engine to Windows Desktop or WinForms target frameworks.
4. It creates a practical extraction boundary for a future standalone PDF library.
5. It avoids adding framework-specific conditional source to the parser/model/writer.

The project must explicitly neutralise inherited component-project defaults. The implementation should set `TargetFramework=netstandard2.0`, clear inherited `TargetFrameworks` so the project does not become an unintended multi-target project, set `UseWindowsForms=false`, and set `LangVersion=7.3`. It must not import Windows Forms designer props or reference Windows Desktop assemblies. Because the Components props/targets are inherited by projects beneath that directory, the implementation must inspect evaluated MSBuild properties and prove that the final reference graph is platform-neutral.

The repository's `Directory.Build.props` sets common version/output roots; the Components props add the multi-target policy, shared strong-name key, resource-build defaults and modern compiler configuration. Do not simply remove the common imports. Override only what the PDF project needs, preserve the shared versioning/output conventions, and document any required project-local import/override.

**Evidence status:** The TFM choice is based on the published framework compatibility contract. An actual Krypton project-reference build spike has not been run. M02 must prove the `net472` consumer path with a minimal build/test reference before public API implementation proceeds. Do not describe this as build-verified yet.

## 4. Dependency graph

```mermaid
flowchart TD
    PDF["Krypton.PDF.Engine\nnetstandard2.0\nBCL only"]
    UTIL["Krypton.Toolkit.Utilities\nWinForms"]
    DIALOGS["Krypton.Dialogs\nWinForms"]
    AGG["Krypton.Standard.Toolkit\naggregate NuGet"]
    TESTS["Krypton.PDF.Engine.Tests\nNUnit / net472"]
    UTIL --> PDF
    DIALOGS --> PDF
    TESTS --> PDF
    AGG --> PDF
    DIALOGS --> UTIL
```

Rules:

- `Krypton.PDF.Engine` has **zero project references**. In particular, it must not reference Toolkit, Shared, Utilities, Dialogs, Themes, Drawing, or any Design assembly.
- Utilities and Dialogs may each reference the core. Dialogs' existing reference to Utilities is not reversed or removed by this work.
- The PDF core does not depend on reporting. A future reporting engine may depend on PDF abstractions in the documented direction; PDF must never depend on reporting.
- The viewer and editor use the same PDF document model, parser, writer and renderer. No UI-specific parser or separate report PDF writer is permitted.
- The aggregate package must include `Krypton.PDF.Engine.dll` (and XML docs/PDB where package policy calls for them) under the matching `lib/{tfm}/` folder for every supported aggregate package TFM. Package validation must inspect the produced nupkg; project references alone do not prove package inclusion.
- Do not add a separate `Krypton.PDF.Engine` package until the repository owner explicitly chooses to support independent distribution and its versioning/signing/compatibility policy.

## 5. API and platform boundaries

The core owns the following conceptual layers. Exact public types are deferred to M02.

| Layer | Responsibility | Must not contain |
|---|---|---|
| Document model | Document, pages, page geometry, metadata, resources and content | WinForms controls or UI state |
| Parser / loader | PDF syntax, object graph, cross-reference structures, decoding and diagnostics | File dialogs, UI prompts |
| Writer / serializer | Document creation and serialization, object numbering, xref/trailer output | UI save dialogs |
| Renderer | Convert supported page content into platform-neutral drawing operations | GDI+, `Graphics`, `Bitmap`, `Image`, `Control` |
| Resource layer | Font/image/resource identity, ownership and bounded decoding | WinForms resource types |
| Diagnostics/options | Explicit feature support, limits, parse errors, unsupported features and policy | UI message boxes |
| Async/lifecycle | Cancellation, progress, stream ownership, disposal and thread-safety contracts | UI synchronization-context assumptions |

Rendering must use library-owned geometry/value types and a platform-neutral render-target or display-command abstraction. The eventual WinForms adapters may translate those commands into GDI+/other platform drawing operations, but that adapter code belongs outside the core. The API must not expose a `System.Drawing` type even as a convenience overload.

## 6. Security and unsupported-input policy

The core must be defensive by default. M03 must turn the following policy into explicit options, defaults and tests before parser implementation:

- Bound input size, object count, nesting/recursion depth, decoded stream size, image dimensions/pixels, page count, parser work and memory use.
- Check arithmetic and lengths before allocation or decompression. Never trust offsets, lengths, declared counts or object references from the file.
- Support cancellation and deterministic diagnostics for malformed, unsupported, over-limit and cancelled operations.
- Do not silently discard unsupported objects or content. Preserve unknown objects where safely possible; otherwise report what cannot be preserved.
- Initially reject encrypted/password-protected documents with a clear unsupported-feature diagnostic. Do not imply decryption support.
- No JavaScript execution, embedded file launch, external URI fetch, automatic network access, or automatic execution of document actions.
- No implicit access to file paths when a stream has been supplied. Document stream ownership explicitly.
- No claims of PDF/A, PDF/X, PDF/UA, tagged-PDF, digital-signature, encryption, or general PDF-version conformance without an implemented and validated feature matrix.

The exact initial PDF version/features, supported cross-reference variants, filters, fonts, image formats, annotations/forms, transparency and unknown-object round-trip policy remain an explicit M03/M04 design gate. This review does not invent a conformance claim or silently narrow the user's requested scope.

## 7. Tests, solution and CI integration contract

- Add `Source/Unit Tests/Core/Krypton.PDF.Engine.Tests/Krypton.PDF.Engine.Tests.csproj` in the PDF foundation implementation, targeting `net472` and using the existing NUnit test infrastructure.
- Add the test project to `Source/Unit Tests/Krypton.UnitTests.slnx`; add the runtime project and appropriate test project visibility/build configuration to the full suite solution where repository conventions require it.
- Core tests must run headlessly and must not create WinForms controls or require an STA/message loop.
- Add architecture tests that inspect assembly references and project/package metadata to reject WinForms, WindowsDesktop, GDI+/System.Drawing and forbidden third-party PDF dependencies; reject reverse references from core to UI assemblies.
- Add a recording render target for deterministic renderer tests. Do not use screenshots as a substitute for core geometry/command tests.
- Test the net472 reference path and each UI consumer TFM. Verify the aggregate package contents and dependency groups.
- Use `Source/Unit Tests/README.md` for commands and output conventions. Do not redirect suite project outputs with `-o` into temporary folders under `Bin\`.
- Follow root `AGENTS.md`: full IDE Build Solution on `Krypton Toolkit Suite 2022 - VS2022.slnx` is required for code changes. Record if Visual Studio is unavailable; a CLI build does not replace it.

## 8. ADR disposition

| ADR | Disposition in M01 | Decision |
|---|---|---|
| ADR-001 — Dedicated PDF core | Resolved (recommended contract) | `Core/Krypton.PDF.Engine`, assembly/root namespace `Krypton.PDF.Engine`, signed, no project references, initially non-packable and bundled by aggregate package |
| ADR-002 — Core TFMs | Resolved (recommended contract) | `netstandard2.0` only; explicitly neutralise inherited Windows Forms/multi-target defaults; prove net472 reference in M02 |
| ADR-003 — Language version | Resolved | C# 7.3 for shared production source |
| ADR-004 — Rendering abstraction | Resolved at boundary level | Library-owned geometry and platform-neutral render target/display commands; no System.Drawing in core API |
| ADR-005 — Initial PDF feature subset | Open; M03 gate | Define explicit feature/version matrix and encrypted/unsupported handling before parser coding |
| ADR-006 — Writer strategy | Open; M04 gate | Decide full rewrite/incremental update and unknown-object preservation after parser/object model design |
| ADR-007 — UI integration and packaging | Resolved as integration contract | Utilities and Dialogs reference core; aggregate package bundles it; designer assemblies remain separate; exact solution/package edits occur with project creation |

No public PDF API is approved by M01. M02 owns the detailed public API proposal and review.

## 9. M02/M03/M04 implementation gates

Before M02 is considered complete:

1. Create the smallest possible `netstandard2.0` project spike and reference it from a net472 test/consumer project.
2. Verify evaluated properties: `TargetFramework`, `TargetFrameworks`, `UseWindowsForms`, `LangVersion`, `SignAssembly`, `OutputPath`, `OutDir`, `UseCommonOutputDirectory`.
3. Inspect assembly references to ensure no WindowsDesktop, WinForms, GDI+, or System.Drawing reference.
4. Verify signing and XML documentation output.
5. Review the document model/API proposal before parser or writer implementation.

M03 must approve the parser feature matrix, malformed-input/resource limits and encrypted/unsupported-file policy. M04 must approve writer update semantics, unknown-object preservation and interoperability tests.

## 10. M01 completion status

**Architecture recommendation documented; user review required.** No production project, source code, solution entry, test project, package file or CI workflow has been changed in this milestone. No build or test has been run. The local working tree and Visual Studio availability remain unverified.

The repository owner approved this architecture on 2026-12-24. M02 implementation proceeded only after that explicit approval. The M02 project/model implementation and its outstanding validation are recorded separately in [M02 Implementation Review](M02-IMPLEMENTATION-REVIEW.md).
