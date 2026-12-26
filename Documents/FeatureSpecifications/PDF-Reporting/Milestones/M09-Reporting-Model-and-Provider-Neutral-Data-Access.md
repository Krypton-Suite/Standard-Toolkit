# M09 — Reporting Model and Provider-Neutral Data Access

## Global constraints

- Work only on `4751-feature-request-kryptonpdfeditor-control-test`; re-check HEAD/working tree and preserve unrelated work. Read root `AGENTS.md`.
- Issue #4751 requires native `KryptonPDFEditor` in Utilities and a separate read-only `KryptonPDFViewer` in Dialogs, with no third-party PDF dependencies.
- Utilities and Dialogs are WinForms projects; Dialogs currently references Utilities. The PDF core must remain a separate platform-neutral project with no WinForms/System.Drawing/GDI+/UI/message-loop dependency.
- One shared PDF model/parser/writer/renderer serves programmatic use, both controls and later report output. Viewer remains strictly read-only.
- No third-party PDF engine, commercial SDK, browser-viewer implementation, external PDF CLI/app, proprietary copying or reverse engineering.
- Preserve net472 and C# 7.3 compatibility for shared production source unless an existing conditional modern-only path is justified. NUnit only; tests use the existing net472 NUnit infrastructure.
- Follow AGENTS.md: required full Visual Studio IDE build of `Source/Krypton Components/Krypton Toolkit Suite 2022 - VS2022.slnx`; CLI is supplemental. Update TestForm, consumer demos, Changelog, scoped docs and local PR/build-log evidence as required. Keep Documents/Development files out of PRs. Do not open a PR without explicit user approval.
- Do not claim unverified builds/tests/designer/standards compliance. Record skipped validation.


## Scope gate

This is a later extension, not required to deliver original issue #4751. Do not begin without explicit approval to expand into reporting.

## Objective

Create a WinForms-independent reporting core and versioned report definition model with provider-neutral ADO.NET data access.

## Scope

- Decide JSON/XML via ADR; schema version, validation, migration and unknown-element preservation.
- Model metadata, page settings, logical data sources, queries, parameters, fields/bindings, calculated fields, sections, groups, elements and execution-state separation.
- Use ADO.NET abstractions: DbConnection, DbCommand, DbParameter, DbDataReader, DbDataAdapter/DbProviderFactory as appropriate.
- Optional independently registerable providers (SQL Server, SQLite, Access where installed, PostgreSQL, MySQL, ODBC); no mandatory provider package in core.
- Runtime application injects connections/secrets; no credentials/live connections in report definitions, logs or designer code.
- Parameterised SQL only; read-only default; explicit write opt-in; timeouts, cancellation, row/memory limits and safe diagnostics.
- Schema discovery and preview are explicit, bounded and safe at design time.
- Define restricted formula grammar; never arbitrary C#/VB/.NET, reflection, scripts or dynamic assemblies. Formula execution may be completed in M10 if this milestone only establishes contracts.

## Tests

Schema round-trip/migration, unknown node preservation, provider registration, parameter binding, no secret serialization, mocked/in-memory provider, optional SQLite integration, timeout/cancellation/row limits and no live production DB.

## Acceptance

Headless reporting model and data access; provider-neutral core; no secret persistence; safe SQL parameter binding; explicit format/provider docs. No designer or pagination implementation in this milestone.
