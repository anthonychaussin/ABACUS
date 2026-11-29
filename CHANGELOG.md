# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0] - 2026-11-29

### Added

- CRM V2026 OpenAPI coverage and facade methods for:
  - `FreeFields` on `Subjects` (create/patch payloads)
  - `SubjectSearch` fuzzy lookup (`SearchSubjectsAsync` / `SubjectSearchRequest`)
  - `IssueTemplates` (list/get)
  - `Issues` (list/get/create/patch/delete)
  - `NewsletterSubscribers` (list/get/create/delete)
  - `Newsletters` (list/get; available in V2024-V2026)
  - `Issues({id})/Description` HTML stream retrieval
- Unit tests covering the new CRM paths and OData function encoding.

### Notes

- Banking (`PaymentCentres`, …) and Service Management (`ServiceContracts`, …) V2026 entity sets are not wrapped yet: this repository has no modules for those domains.
- The full Abacus API Hub OpenAPI dump (~26 MB) remains session-bound; CRM V2026 paths were curated from official Neuerungen V2026 documentation into `sources/openapi/ABACUS.CRM.yaml`.

[0.1.0]: https://github.com/anthonychaussin/ABACUS/compare/v0.0.5...HEAD
