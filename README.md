# M_Hub Manager

<!-- M-PROJECT-UPDATE:BEGIN -->
## Latest project update — 2026-12-18

Windows application manager, not an MGU catalog app. Preview build 21 passed automated silent installation and removal tests; interactive, recovery and physical MGU validation remain pending. No new approved launcher icon was located in this repository.

[Source history](https://github.com/nunovelasco-creator/M_Hub/commits/main) · [Releases](https://github.com/nunovelasco-creator/M_Hub/releases)
<!-- M-PROJECT-UPDATE:END -->


<!-- M-DISTRIBUTION:BEGIN -->
## M_STORE distribution

**Status checked on 2026-12-18:** Windows application manager, not an MGU catalog app. See the preview artifacts and limitations below.

[Current catalog](https://github.com/nunovelasco-creator/M_STORE/blob/main/catalog.json) · [Sync status](https://github.com/nunovelasco-creator/M_STORE/blob/main/status.json) · [Integration policy](https://github.com/nunovelasco-creator/M_STORE/blob/main/UPSTREAM_POLICY.md)

The live catalog takes precedence over this dated snapshot.
<!-- M-DISTRIBUTION:END -->

<!-- M-DOCS:BEGIN -->
## Current status

> Automatically generated from source, releases and catalog. This does not imply physical MGU validation. The descriptive sections below preserve project history.

- **Latest change on main:** [0ff0ff1a](https://github.com/nunovelasco-creator/M_Hub/commit/0ff0ff1a3de2875b75f37e689eb7fb5b4645b86f) — 2026-12-17
- **Code and history:** [Commits](https://github.com/nunovelasco-creator/M_Hub/commits/main) · [Releases](https://github.com/nunovelasco-creator/M_Hub/releases) · [Tests / Actions](https://github.com/nunovelasco-creator/M_Hub/actions)

### Source versions

| Component | Version | Source |
|---|---|---|
| M&#95;Hub | 0.2.0 | [Manifest](https://github.com/nunovelasco-creator/M_Hub/blob/main/M_Hub.csproj) |

### Recent releases

No versioned releases have been published in this repository yet.
- [See versions actually available in M_STORE](https://github.com/nunovelasco-creator/M_STORE#current-status)

### Recent changes

- [0ff0ff1a](https://github.com/nunovelasco-creator/M_Hub/commit/0ff0ff1a3de2875b75f37e689eb7fb5b4645b86f) · 2026-12-17 — docs: complete English-only README translation
- [a19b3ae5](https://github.com/nunovelasco-creator/M_Hub/commit/a19b3ae5c651d85f4b25c8fbd3ca1e7d36515158) · 2026-12-17 — docs: use English-only README content and templates
- [8778c11d](https://github.com/nunovelasco-creator/M_Hub/commit/8778c11d311a7a947976b12b3b652efdcf9ba430) · 2026-12-17 — docs: record verified M&#95;STORE distribution status
- [b36cc03b](https://github.com/nunovelasco-creator/M_Hub/commit/b36cc03b6b7ddeeafd60c86391db5dc96ca8f3fc) · 2026-12-16 — Automate README status and project homepage after changes and releases
- [78cc79db](https://github.com/nunovelasco-creator/M_Hub/commit/78cc79dbf32a4e643b5235e49fc5aa53334d8076) · 2026-12-08 — docs: reference verified Windows preview build 21 and current artifact
- [befc3491](https://github.com/nunovelasco-creator/M_Hub/commit/befc3491c1cdae2a0340083fe148c09c7fa5028e) · 2026-12-07 — Document successful Windows installer smoke test and current preview artifact
- [a7682731](https://github.com/nunovelasco-creator/M_Hub/commit/a7682731450cda5bcb3875dc5c7877bd5aad84f3) · 2026-12-07 — CI: smoke test actual preview installation and removal before packaging
- [6aa7304e](https://github.com/nunovelasco-creator/M_Hub/commit/6aa7304e8f442ba986ee30e8d94da32cbfcb3f40) · 2026-12-07 — Document successful preview installer build and checksum verification

<!-- M-DOCS:END -->

BMW iDrive 7 and 8 application manager in development. Physical compatibility has not yet been validated.

## Installing the preview (Windows 10/11 x64)

1. Sign in to GitHub and open [Windows build 21](https://github.com/nunovelasco-creator/M_Hub/actions/runs/47836300084).
2. Download [M_Hub-preview-packages](https://github.com/nunovelasco-creator/M_Hub/actions/runs/47836300084/artifacts/16065979553) and extract the ZIP.
3. Before running the installer or extracting the portable version, compare SHA-256 hashes with the included manifest (`Get-FileHash -Algorithm SHA256 -LiteralPath .\M_Hub_Setup_x64.exe`). The build is self-contained and does not require a separate .NET installation.
4. Run the preview installer or the extracted portable M_Hub.exe. Use synthetic profiles and credentials only, without connecting to a vehicle.
5. Uninstall through Windows Settings > Apps. Do not delete profile data without confirming a recoverable backup exists.

## Validation and security

Build 21 and Vault integrity smoke tests passed. These tests do not establish complete SSH key recovery, effective permissions across all Windows versions, or physical ID7/ID8 compatibility.

Never publish passwords, private keys or plaintext backups. Backup synchronization requires a verified private repository and authenticated encrypted archives. Do not use the preview to modify vehicle applications.

## Delivery status

Build 21 produced preview packages, including the installer and checksums, and passed automated silent installation and removal tests. Interactive UI validation, final manuals, full recovery tests and physical validation remain pending. See [GitHub Actions](https://github.com/nunovelasco-creator/M_Hub/actions) for build results.
