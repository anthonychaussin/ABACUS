# Versioning Strategy

This repository follows Semantic Versioning (SemVer): `MAJOR.MINOR.PATCH`.

## Rules

1. `MAJOR`: increment for breaking API changes (signature removals/renames, behavior changes that require consumer code changes).
2. `MINOR`: increment for backward-compatible additions (new modules, new methods, optional parameters, new capabilities).
3. `PATCH`: increment for backward-compatible fixes only (bug fixes, docs/source packaging fixes, non-breaking internal improvements).

## Package Cohesion

1. All publishable packages in this repository are versioned together.
2. A release tag `vX.Y.Z` maps to package version `X.Y.Z` for every NuGet package produced from this repo.
3. If only one module changes, all packages still receive the same version to keep the SDK surface coherent.

## Pre-release

1. Pre-release builds use SemVer prerelease suffixes, for example: `1.4.0-preview.1`.
2. Stable release is published only when the prerelease suffix is removed.

## Branch and Release Flow

1. Development occurs on regular feature branches.
2. Publishing is triggered by a push to `master` (Trusted Publishing / OIDC — see `docs` guide in the project store, or Microsoft Learn «Trusted Publishing»).
3. CI computes the package version as **`max(VersionPrefix, last_tag + patch)`** (SemVer order via `sort -V`):
   - `VersionPrefix` comes from `Directory.Build.props` (bump it for intentional MINOR/MAJOR releases, e.g. `0.1.0`).
   - `last_tag + patch` is the latest `vX.Y.Z` tag with the patch component incremented (e.g. `v0.0.5` → `0.0.6`).
   - Example: `VersionPrefix=0.1.0` and last tag `v0.0.5` → publish **`0.1.0`** (not `0.0.6`).
4. CI publishes NuGet artifacts with `NuGet/login` (OIDC temporary API key) then creates the matching release tag `vX.Y.Z` automatically.
5. Long-lived `NUGET_API_KEY` secrets are not used for push; only `NUGET_USER` (nuget.org profile name) is required for the OIDC exchange.

## Required Metadata Before Public Release

1. Replace `https://TODO-REPLACE.invalid/abacus-dotnet-sdk` in `Directory.Build.props` with the real repository URL.
2. Keep `LICENSE` and `README.md` included in every package.
3. Ensure SourceLink is valid for the target Git hosting provider (currently configured for GitHub).
