# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- Target framework raised from `net10.0` to `net11.0` (SDK / packages require .NET 11).
- `VersionPrefix` bumped to `0.2.0`.
- `Microsoft.Extensions.*` aligned on 11.0.0; Core drops PackageReferences now provided by the .NET 11 shared framework (avoids NU1510), keeping `Microsoft.Extensions.Http`.
- CI publish workflow uses `dotnet-version: 11.0.x`.
- Test stack updated (`Microsoft.NET.Test.Sdk` 18.12.0, `xunit.runner.visualstudio` 4.0.1, `coverlet.collector` 10.1.1).
- NSwag clients generate with `/JsonLibrary:SystemTextJson`; `Newtonsoft.Json` package references removed from all modules.
- Committed `**/Generated/*.g.cs` NSwag snapshots removed (regenerated into `obj/` at build time).
- SourceLink packages removed; the .NET SDK embeds SourceLink when `PublishRepositoryUrl` is set.

### Fixed

- `AbacusRateLimitHandler` / `AbacusReadRetryHandler` delays now use `Task.Delay(..., TimeProvider, ...)` so injected clocks are honored.

### Improved

- `AbacusHttpClientFactory.Create` uses `SocketsHttpHandler` with a pooled-connection lifetime of 2 minutes (HTTP/2-friendly defaults on .NET 11).

## [0.1.0] - 2026-11-29

### Added

- `ABACUS.ServiceManagement` with the V2026 `ServiceObjectIssues` and `ServiceObjectChecklistElements` endpoints.

- CRM V2026 OpenAPI coverage and facade methods for:
  - `FreeFields` on `Subjects` (create/patch payloads)
  - `SubjectSearch` fuzzy lookup (`SearchSubjectsAsync` / `SubjectSearchRequest`)
  - `IssueTemplates` (list/get)
  - `Issues` (list/get/create/patch/delete)
  - `NewsletterSubscribers` (list/get/create/delete)
- Unit tests covering the new CRM paths and OData function encoding.

### Notes

- Banking (`PaymentCentres`, …) and Service Management (`ServiceContracts`, …) V2026 entity sets are not wrapped yet: this repository has no modules for those domains.
- The full Abacus API Hub OpenAPI dump (~26 MB) remains session-bound; CRM V2026 paths were curated from official Neuerungen V2026 documentation into `sources/openapi/ABACUS.CRM.yaml`.

[0.1.0]: https://github.com/anthonychaussin/ABACUS/compare/v0.0.5...HEAD
