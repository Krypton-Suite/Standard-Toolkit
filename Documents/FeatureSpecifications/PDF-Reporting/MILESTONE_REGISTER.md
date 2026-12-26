# Milestone Register

Statuses: Not started · Prompt drafted · Prompt reviewed · Approved · In progress · Blocked · Implemented · Validation passed · Complete.

| ID | Status | Branch | Implementation evidence | Validation evidence | Handover |
|---|---|---|---|---|---|
| M00 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Initial inventory and instructions recorded; local working-tree/build baseline not verified | GitHub branch contents reviewed; no local build/test evidence | Local checkout/status baseline still required before source edits |
| M01 | Approved — architecture baseline accepted by owner | `4751-feature-request-kryptonpdfeditor-control-test` | [M01 Architecture Review](M01-ARCHITECTURE-REVIEW.md); ADR-001–004 and ADR-007 accepted; ADR-005/006 explicitly gated | GitHub source review only; no local build/IDE evidence | M02 creates the project and test reference; build verification remains outstanding |
| M02 | In progress — source committed; static review complete; WinForms global-using build defect corrected; owner API review and local validation pending | `4751-feature-request-kryptonpdfeditor-control-test` | [M02 Implementation Review](M02-IMPLEMENTATION-REVIEW.md); core project/model/diagnostics, NUnit tests, solution registration and aggregate package wiring committed; invalid default page-size inputs rejected; PDF tests opt out of shared WinForms global usings | First Visual Studio build failed on generated `System.Windows.Forms` global using; corrective change committed but not yet rebuilt; no successful test run, evaluated-property dump, assembly inspection, package inspection or full IDE build | Rerun full Visual Studio Debug build and PDF NUnit tests; owner reviews provisional public API; verify net472 reference and aggregate nupkg before M03 approval |
| M03 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Parser feature matrix and safety limits |
| M04 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Writer feature matrix and update semantics |
| M05 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Rendering contracts |
| M06 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Viewer demo/docs |
| M07 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Editor demo/docs |
| M08 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Designer verification |
| M09 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Reporting schema/provider |
| M10 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Execution/pagination/PDF |
| M11 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Visual/report round-trip |
| M12 | Prompt drafted | `4751-feature-request-kryptonpdfeditor-control-test` | Pending | Pending | Evidence-based release gate |

No milestone is Complete merely because code was written. Require builds, NUnit tests, architecture checks, documentation, applicable demos and the repository's full IDE build evidence. Explicitly record tests that were unavailable or skipped. A documentation-only architecture review is not a source-code build/test pass.
