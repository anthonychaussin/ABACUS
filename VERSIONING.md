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
2. Publishing is triggered by publishing a GitHub release tagged `vX.Y.Z` (Trusted Publishing / OIDC — see `docs` guide in the project store, or Microsoft Learn «Trusted Publishing»).
3. The package version is the release tag without its leading `v`. Choose the MAJOR, MINOR or PATCH increment when creating the release.
4. A push to `master` only builds, tests and packs a verification build; nothing is published.
5. Long-lived `NUGET_API_KEY` secrets are not used for push; only `NUGET_USER` (nuget.org profile name) is required for the OIDC exchange.

## Required Metadata Before Public Release

1. Keep `RepositoryUrl` / `PublishRepositoryUrl` correct in `Directory.Build.props` (SourceLink is provided by the .NET SDK).
2. Keep `LICENSE` and `README.md` included in every package.
3. Packages target `net11.0`; consumers need a .NET 11+ runtime / TFM.
