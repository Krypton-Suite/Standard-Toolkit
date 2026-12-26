# Milestone Index

All work remains on `4751-feature-request-kryptonpdfeditor-control-test`, overriding the example branch suggestions in the general master prompt.

| ID | Milestone | Outcome | Prerequisites | Scope |
|---|---|---|---|---|
| M00 | Repository investigation and baseline | Inventory, project graph, build/test baseline | — | Planning |
| M01 | Architecture and project contracts | Approved core/UI boundaries, TFM/package strategy and ADRs | M00 | PDF foundation |
| M02 | PDF core contracts and document model | Platform-neutral model and API contracts | M01 | PDF foundation |
| M03 | Parser and safe loading | Bounded parser for explicit initial feature subset | M02 | PDF foundation |
| M04 | Writer and serialization | Deterministic PDF creation/save | M02, parser contracts | PDF foundation |
| M05 | Rendering foundation | Shared platform-neutral renderer | M02, M03 | PDF foundation |
| M06 | Read-only KryptonPDFViewer | Viewer in Dialogs using shared core | M05 | #4751 |
| M07 | KryptonPDFEditor | Editor in Utilities using shared core | M04, M05 | #4751 |
| M08 | WinForms design-time integration | Toolbox/designer support and serialization | M06, M07 | #4751 |
| M09 | Reporting model and provider-neutral data access | Versioned model and ADO.NET abstractions | M01, M02 | Later expansion |
| M10 | Reporting execution, pagination and PDF output | Headless report-to-PDF pipeline | M09, M04, M05 | Later expansion |
| M11 | Visual report designer and preview | Designer over shared report model | M09, M10 | Later expansion |
| M12 | Integration, hardening and Version 120 readiness | Full validation and release evidence | Approved deliverables | Release gate |

## Gates

A: M00 evidence and M01 architecture approval.  
B: M02 model/API review before parser/writer.  
C: M03/M04/M05 share one model and resource system.  
D: M06/M07 consume core; viewer is proven read-only.  
E: M08 designer load/save/reopen and serialization.  
F: M09–M11 require explicit approval as a reporting expansion.  
G: M12 verifies only the actually approved scope.

Reporting is not a prerequisite for closing the original editor/viewer request. Native Crystal `.rpt` compatibility is out of scope.
