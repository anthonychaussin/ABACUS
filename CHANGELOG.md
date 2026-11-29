# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- Publish workflow uses NuGet.org Trusted Publishing (OIDC via `NuGet/login`); no long-lived `NUGET_API_KEY` for push.
- Package version is `max(VersionPrefix, last_tag+1)` so a bumped `VersionPrefix` (e.g. `0.1.0`) wins over a patch bump from older tags.
- `NuGet/login` `user` defaults to `anthonychaussin` (optional override via Actions variable `NUGET_USER`) so an empty secret no longer omits the required input.

## [0.1.0] - 2026-11-29

### Added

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
