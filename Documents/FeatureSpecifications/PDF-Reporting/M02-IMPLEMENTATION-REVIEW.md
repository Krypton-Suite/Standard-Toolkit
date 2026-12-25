# M02 — PDF Core Contracts and Document Model

**Repository:** `Krypton-Suite/Standard-Toolkit`  
**Issue:** #4751  
**Branch:** `4751-feature-request-kryptonpdfeditor-control-test`  
**Scope:** Foundational project, in-memory model, geometry, metadata, diagnostics, and NUnit architecture/model tests.

## 1. Implemented

### Runtime project

Created `Source/Krypton Components/Utilities/Krypton.PDF.Engine/Krypton.PDF.Engine.csproj`:

- Assembly/root namespace: `Krypton.PDF.Engine`.
- Target framework: `netstandard2.0` only.
- C# language version: 7.3.
- Explicitly clears inherited `TargetFrameworks`, disables WinForms and preserialized WinForms resources, and keeps the shared Krypton versioning/output/strong-name imports.
- Strong-named with `$(KryptonStrongNameKeyFile)`.
- No PackageReference or ProjectReference.
- `IsPackable=false`; aggregate packaging is explicit.

### Public API introduced

| Type | Responsibility |
|---|---|
| `PdfDocument` | In-memory document identity, page collection, metadata, add/insert/remove/move/duplicate, deep clone, disposal |
| `PdfPage` | Stable page identity, media box, crop box, clockwise quarter-turn rotation |
| `PdfDocumentMetadata` | Title, author, subject, keywords, creator, producer, creation/modification timestamps with UTC offsets |
| `PdfSize` | Positive finite page dimensions in points; Letter and A4 presets |
| `PdfPoint` | Finite point in PDF user space |
| `PdfRectangle` | Positive finite rectangle, edges, containment, validity and value equality |
| `PdfPageRotation` | 0, 90, 180, 270 clockwise rotation |
| `PdfDiagnostic` / `PdfDiagnosticSeverity` | Stable diagnostic code, message and severity |
| `PdfException` | Base exception with immutable diagnostic collection |
| `PdfValidationException` | Invalid document/operation state |
| `PdfUnsupportedFeatureException` | Unsupported feature context |
| `PdfLimitExceededException` | Resource/complexity limit context |

### Behavioural contracts

- One point is 1/72 inch. Geometry uses double precision.
- Coordinates use the unrotated PDF page coordinate system with bottom-left origin.
- MediaBox must be valid and contain CropBox. Both boxes reject default/invalid value-type instances.
- Rotation is restricted to clockwise quarter turns.
- The page collection is read-only to callers, while page geometry and document metadata are mutable.
- Page removal does not dispose the page object; M02 owns no external page resources.
- Cloning copies metadata and page geometry but creates new document and page identities.
- Document disposal is idempotent, clears its page collection and prevents subsequent document operations.
- Documents are not thread-safe; callers must externally synchronize concurrent access.
- No parser, writer, renderer, print service, file access, fonts, images, or native handles are implemented. Creation and modification timestamps use DateTimeOffset to preserve supplied offsets.

## 2. Solution, test and package integration

- Added `Krypton.PDF.Engine` to the full suite solution under `/Source/Core/`.
- Added `Krypton.PDF.Engine.Tests` to the full suite solution and `Source/Unit Tests/Krypton.UnitTests.slnx` under `/Core/`.
- Test project targets net472, does not enable WinForms, and references only the PDF core. NUnit packages come from the repository's shared test targets.
- Added the PDF project reference to `Krypton.Standard.Toolkit`.
- Added explicit aggregate-package inclusion for `Krypton.PDF.Engine.dll`, XML documentation and optional PDB from the single `netstandard2.0` output into each aggregate TFM's `lib/{tfm}/` directory.
- Updated the aggregate package description.

The package entries use `$(KryptonBuildOutputRoot)$(Configuration)\netstandard2.0\` because the core has one TFM while the aggregate package has several consumer TFMs. The produced nupkg must still be inspected after a real pack; project wiring is not proof of package contents.

## 3. Static API review follow-up

A source-level review of the committed model identified one boundary-validation improvement:

- `PdfDocument.AddPage(PdfSize)` and `InsertPage(int, PdfSize)` now explicitly reject invalid value-type instances such as `default(PdfSize)` with `ArgumentException` and parameter name `size`.
- Added NUnit coverage confirming both operations reject the invalid value and leave the document page collection unchanged.
- This is a defensive API-boundary check; it does not change the accepted geometry model or introduce parser/writer/rendering contracts.

The source-level review did not identify a reason to pull M03–M05 operation options, stream ownership, or resource abstractions into M02. **Owner review of the public API and all local validation gates remain outstanding.**

## 4. NUnit coverage added

- Geometry constructor validation, standard sizes, containment and value equality.
- Default invalid rectangle handling.
- Document defaults, page add/insert/remove/move order, read-only collection.
- MediaBox/CropBox containment and rotation validation.
- Metadata normalization and clone semantics.
- Document disposal and invalid index/null handling.
- Diagnostic values and exception context.
- Assembly reference and public API boundary checks for WinForms, WindowsDesktop/WPF, System.Drawing and Krypton UI references.

Tests have been authored but **not executed** in this environment.

## 5. Deliberate deferrals

The following are not implemented because their contracts must be shaped alongside the operations that consume them:

- `PdfLoadOptions` and parser resource limits: M03 must define exact defaults and supported syntax.
- `PdfSaveOptions` and incremental/full-rewrite semantics: M04 must define them with the writer strategy.
- `PdfRenderOptions`, font/image providers and render-target interfaces: M05 must define them with actual rendering capabilities.
- Cancellation and progress parameters on load/save/render operations: introduce them on the corresponding operation APIs rather than publishing unused generic abstractions.
- Stream ownership: no stream is accepted in M02; ownership and `leaveOpen` semantics must be explicit in M03/M04.
- Resource identity, font/image lifetimes and clone/copy semantics: define when resource objects are introduced.
- Full PDF standards/version feature matrix, encryption and unknown-object preservation: M03/M04 gates.

This is an intentional avoidance of speculative public API, not a claim that these requirements are unnecessary.

## 6. Build feedback and correction

The first Visual Studio Debug solution build exposed a test-project configuration defect:

- `Source/Unit Tests/Directory.Build.targets` injects `System.Drawing` and `System.Windows.Forms` global usings into every test project.
- The PDF test project correctly disables WinForms, so the generated `Krypton.PDF.Engine.Tests.GlobalUsings.g.cs` failed with CS0234 because `System.Windows.Forms` was unavailable.
- The shared test target now conditions those two platform-specific global usings on `KryptonPlatformNeutralTestProject != true`.
- `Krypton.PDF.Engine.Tests.csproj` sets `KryptonPlatformNeutralTestProject=true`, preserving NUnit's shared global using while keeping the PDF test assembly platform-neutral.

This is a targeted build fix; it does not add a WinForms reference or weaken the core/test architecture boundary. The solution build must be rerun to confirm it resolves the reported error.

## 7. Validation status and limitations

**Not validated yet.** This work was committed through GitHub repository operations. No local checkout or shell/MSBuild/Visual Studio session was available to this implementation pass. Therefore:

- No project restore/build was run.
- No NUnit test was run.
- No net472 consumer build spike was run.
- No evaluated MSBuild property dump was captured.
- No assembly reference inspection of a built DLL was performed.
- No NuGet pack or nupkg-content inspection was performed.
- The mandatory full Visual Studio IDE Build Solution was not run.
- No build-log screenshot or local PR description was created.
- No TestForm or separate consumer demo was added because this milestone adds no user-visible control or UI behaviour. Those are required in the viewer/editor milestones.
- No Changelog entry was added because M02 is an internal foundation milestone, not a completed consumer-facing feature. Add release notes when the feature is delivered.

Before M02 can be marked complete, run the test and full-solution builds from a local checkout following root `AGENTS.md` and `Source/Unit Tests/README.md`, resolve any failures/warnings, inspect the produced package, and capture the required local build evidence.

## 8. Next gates

M03 may begin only after M02 validation is reviewed. M03 must define and implement the parser feature matrix, safe input/resource limits, malformed-input handling, encryption policy, diagnostics and cancellation. M04 and M05 own writer and renderer operation-specific options/contracts. No viewer/editor or reporting work is started by this handover.
