# CEF Version Upgrade Guide

This document describes the complete process for upgrading the CEF (Chromium Embedded Framework) version used in this repository.

## Quick Upgrade (Automated)

Use the provided upgrade scripts to automate Steps 2–6 of the manual process below.

**Windows (PowerShell):**
```powershell
.\upgrade-cef.ps1 144.0.13+g9f739aa+chromium-144.0.7559.133
```

**Linux / macOS (bash):**
```bash
./upgrade-cef.sh 144.0.13+g9f739aa+chromium-144.0.7559.133
```

The scripts will:
- Parse the version string into its components
- Update `cef-version.json`
- Update the default version in `.github/workflows/build-cef-packages.yml`
- Download the CEF C API headers from cef-builds.spotifycdn.com
- Regenerate the interop bindings via `cefglue_interop_gen.py`

After the scripts complete, continue with the **manual steps** below:
- [Step 5 — Handle API Breaking Changes](#step-5-handle-api-breaking-changes)
- [Step 6 — Build CEF Redistribution Packages](#step-6-build-cef-redistribution-packages)
- [Step 7 — Clean Up Old Build Artifacts](#step-7-clean-up-old-build-artifacts)
- [Step 8 — Build and Test the Full Solution](#step-8-build-and-test-the-full-solution)
- [Step 9 — Update Documentation](#step-9-update-documentation)

### Script Options

| Option | PowerShell | Bash | Effect |
|--------|-----------|------|--------|
| Skip header download | `-SkipDownload` | `--skip-download` | Don't download CEF C API headers |
| Skip interop regen | `-SkipInterop` | `--skip-interop` | Don't regenerate interop bindings |
| Build after update | `-Build` | `--build` | Run `dotnet build` at the end |

---

## Prerequisites

- .NET 8.0 SDK
- Git
- For building CEF redistribution packages:
  - `curl` and `tar` with bzip2 support
  - On **Windows**: `bzip2` on `PATH` (ships with Git for Windows). The bundled
    `tar.exe` is a bsdtar built without bzip2 and hangs on a `.tar.bz2`, so the Windows
    staging script decompresses with bzip2 and unpacks the plain `.tar` with `tar.exe`.
  - `strip` (binutils) — for stripping debug symbols from Linux binaries
  - `nuget.exe` (or Mono on Linux/macOS)
- For running the interop generator:
  - Python 3.x

## Version Configuration

All CEF version information is centralized in a single file:

**[cef-version.json](cef-version.json)**

```json
{
    "cef_version": "144.0.13",
    "cef_build_version": "144.0.13+g9f739aa+chromium-144.0.7559.133",
    "chromium_version": "144.0.7559.133",
    "cefglue_version": "144.7559.133",
    "cef_git_hash": "g9f739aa"
}
```

This file is consumed by:

| Consumer | How it reads the version |
|----------|------------------------|
| `Directory.Build.props` | Via `CefVersion.props` MSBuild import (regex parsing) |
| `build-local-packages.ps1` | PowerShell `ConvertFrom-Json` |
| `CefRuntime/make_cefredist_linux.sh` | `grep` + `sed` |
| `CefRuntime/make_cefredist_osx.sh` | `grep` + `sed` |
| `.github/workflows/build-cef-packages.yml` | `cefbuildversion` workflow input (set when triggering manually) |

## Step-by-Step Upgrade Process (Manual / Full Reference)

> **Note:** Steps 2–4 are automated by `upgrade-cef.ps1` / `upgrade-cef.sh` (see [Quick Upgrade](#quick-upgrade-automated) above).

### Step 1: Determine the New CEF Version

1. Visit [https://cef-builds.spotifycdn.com/index.html](https://cef-builds.spotifycdn.com/index.html)
2. Find the desired CEF release (e.g., "Current Stable Build"). Confirm the CDN has builds for every architecture this fork ships: `windows64`, `windowsarm64`, `linux64`, `linuxarm64`, `macosx64`, `macosarm64`. Since CEF 154.0.33 all runtime packages are fork-built, so no third-party nuget package gates the upgrade.
3. Note the full build version string, e.g.:
   ```
   144.0.13+g9f739aa+chromium-144.0.7559.133
   ```
4. Extract the components:
   - **CEF Version**: `144.0.13`
   - **Git Hash**: `g9f739aa`
   - **Chromium Version**: `144.0.7559.133`
   - **CefGlue Version**: `{CEF_MAJOR}.{CHROME_BUILD}.{CHROME_PATCH}` → `144.7559.133`

### Step 2: Update `cef-version.json`

Edit the file at the repository root:

```json
{
    "cef_version": "<NEW_CEF_VERSION>",
    "cef_build_version": "<FULL_BUILD_STRING>",
    "chromium_version": "<CHROMIUM_VERSION>",
    "cefglue_version": "<CEFGLUE_VERSION>",
    "cef_git_hash": "<GIT_HASH>"
}
```

This single change propagates to:
- `Directory.Build.props` (via `CefVersion.props` import)
- `build-local-packages.ps1`
- `CefRuntime/make_cefredist_linux.sh`
- `CefRuntime/make_cefredist_osx.sh`

### Step 3: Download New CEF C API Headers

The CefGlue interop layer is generated from CEF's C API headers. Download the new headers:

1. Go to [https://cef-builds.spotifycdn.com/index.html](https://cef-builds.spotifycdn.com/index.html)
2. Download the **minimal** distribution. Most headers are cross-platform, but a few are
   platform-specific (e.g. `cef_sandbox_win.h`, `internal/cef_*_win.h`,
   `wrapper/cef_library_loader.h`) and ship **only** in the matching platform's package.
   This repo tracks the Windows-specific headers, so download **both** the `linux64` and
   `windows64` minimal packages and overlay both into the include dir.
3. Extract the archives
4. Copy the `include/` directory contents into `CefGlue.Interop.Gen/include/` — overlay
   (do **not** mirror-delete), so headers from both platforms are kept.

```bash
CEF_BUILD_VERSION="144.0.13+g9f739aa+chromium-144.0.7559.133"
ENCODED_VERSION=$(echo "$CEF_BUILD_VERSION" | sed 's/+/%2B/g')

# Linux headers (cross-platform + linux-specific)
curl -o cef-linux.tar.bz2 "https://cef-builds.spotifycdn.com/cef_binary_${ENCODED_VERSION}_linux64_minimal.tar.bz2"
mkdir -p cef_linux && tar -jxf cef-linux.tar.bz2 -C cef_linux
cp -r cef_linux/*/include/* CefGlue.Interop.Gen/include/

# Windows headers (win-specific files that are not in the linux package)
curl -o cef-windows.tar.bz2 "https://cef-builds.spotifycdn.com/cef_binary_${ENCODED_VERSION}_windows64_minimal.tar.bz2"
mkdir -p cef_windows && tar -jxf cef-windows.tar.bz2 -C cef_windows
cp -r cef_windows/*/include/* CefGlue.Interop.Gen/include/
```

### Step 4: Regenerate Interop Bindings

Run the interop generator to update the C# bindings from the new headers:

```bash
cd CefGlue.Interop.Gen
python3 -B cefglue_interop_gen.py --cpp-header-dir include --cefglue-dir ../CefGlue/ --no-backup
```

If the generator aborts with `ERROR! Class role must be defined. Class name <X>`, CEF has
added a class. `CefGlue.Interop.Gen/schema_cef3.py` holds a hand-maintained `classdef`
registry, so add an entry for it (`ROLE_HANDLER` for a client/callback class,
`ROLE_PROXY` for a library one) and regenerate. The generated half is then complete, but
the hand-written half is not: write the thunks in `CefGlue/Classes.Handlers/<X>.cs`, the
`get_<x>` thunk on whichever class returns it, and any `cef_*_t` structs the new
signatures reference (those live hand-written in `CefGlue/Interop/Structs/`). Check a new
struct's layout against the headers with a small `sizeof`/`offsetof` program compiled
against `CefGlue.Interop.Gen/include` — the runtime API-hash check does not validate
struct layout, so a wrong field order fails silently until a callback fires.

This updates:
- `CefGlue/Interop/version.g.cs` — CEF version constants and API hashes
- `CefGlue/Classes.g/` — Auto-generated CEF class wrappers
- `CefGlue/Enums/` — CEF enum definitions (if changed)
- `CefGlue/Structs/` — CEF struct definitions (if changed)

### Step 5: Handle API Breaking Changes

After regenerating interop bindings, the build may fail due to CEF API changes:

1. **Build the solution** to identify compilation errors (run from the repository root;
   the `.slnx` has no `x64` solution configuration, so do **not** pass `-p:Platform=x64`
   at the solution level):
   ```bash
   dotnet build Xilium.CefGlue.slnx -c Release
   ```

2. **Review CEF release notes** for breaking changes:
   - Check the [CEF changelog](https://bitbucket.org/nickhutchinson/chromiumembedded/wiki/BranchesAndBuilding)
   - Review removed/changed/added APIs

3. **Fix compilation errors** in:
   - `CefGlue/Classes.Handlers/` — Handler implementations
   - `CefGlue/Classes.Proxies/` — Proxy class implementations
   - `CefGlue/Wrapper/` — Wrapper classes
   - `CefGlue.Common/` — Common browser adapter code
   - `CefGlue.Avalonia/` — Avalonia-specific code
   - `CefGlue.WPF/` — WPF-specific code

### Step 6: Build CEF Redistribution Packages

Build the platform-specific CEF binary NuGet packages:

#### Option A: Using the GitHub Actions workflow (recommended)

Trigger the workflow manually from the Actions tab, providing the full CEF build version string as the `cefbuildversion` input. The workflow builds packages for all platforms (Linux x64, Linux ARM64, macOS x64, macOS ARM64) and uploads them as artifacts.

#### Option B: Building locally

```bash
cd CefRuntime

# Windows x64 / ARM64 (no WSL; needs bzip2 on PATH — see Prerequisites)
dotnet pack CefRuntime.csproj --runtime win-x64 /p:CefBuildVersion=<FULL_BUILD_STRING>
dotnet pack CefRuntime.csproj --runtime win-arm64 /p:CefBuildVersion=<FULL_BUILD_STRING>

# Linux x64
dotnet pack CefRuntime.csproj --runtime linux-x64 /p:CefBuildVersion=<FULL_BUILD_STRING>

# Linux ARM64 (requires the aarch64 cross binutils: apt install binutils-aarch64-linux-gnu)
dotnet pack CefRuntime.csproj --runtime linux-arm64 /p:CefBuildVersion=<FULL_BUILD_STRING>

# macOS x64
dotnet pack CefRuntime.csproj --runtime osx-x64 /p:CefBuildVersion=<FULL_BUILD_STRING>

# macOS ARM64
dotnet pack CefRuntime.csproj --runtime osx-arm64 /p:CefBuildVersion=<FULL_BUILD_STRING>
```

Packages are output to the `LocalPackages/` directory, which is configured as a NuGet source in `Nuget.config`.

### Step 7: Clean Up Old Build Artifacts

Remove any stale NuGet packages from a previous version:

```bash
rm -f LocalPackages/cef.runtime.*.nupkg
```

### Step 8: Build and Test the Full Solution

Run from the repository root (the `.slnx` has no `x64` solution configuration, so do not
pass `-p:Platform=x64` at the solution level):

```bash
# Restore packages (picks up new CEF redist packages from LocalPackages)
dotnet restore Xilium.CefGlue.slnx

# Build
dotnet build Xilium.CefGlue.slnx -c Release

# Run tests
dotnet test CefGlue.Tests/CefGlue.Tests.csproj -c Release

# Run demo to verify runtime behavior
dotnet run --project CefGlue.Demo.Avalonia -c Release
```

### Step 9: Update Documentation

1. Update `README.md`:
   - Title and description with new CEF version
   - Version table
   - Any new platform support or known issues

2. Commit all changes:
   ```bash
   git add -A
   git commit -m "Upgrade CEF to <NEW_VERSION>"
   ```

## Version Mapping Reference

The version numbers follow this pattern:

| Component | Format | Example |
|-----------|--------|---------|
| CEF Version | `MAJOR.MINOR.PATCH` | `144.0.13` |
| CEF Build Version | `CEF_VERSION+gHASH+chromium-CHROME_VERSION` | `144.0.13+g9f739aa+chromium-144.0.7559.133` |
| Chromium Version | `MAJOR.MINOR.BUILD.PATCH` | `144.0.7559.133` |
| CefGlue Version (`cefglue_version`, managed `CefGlue.Next.*`) | `CEF_MAJOR.CHROME_BUILD.CHROME_PATCH` | `144.7559.133` |
| Redist version (`CefRuntimePackageVersion`, `cef.runtime.*`, all six RIDs incl. `win-x64`/`win-arm64`) | `CEF_MAJOR.CEF_MINOR.CEF_PATCH` (= the CEF version) | `144.0.13` |

### Patch releases (republishing the same CEF binaries)

NuGet package versions are **immutable** — a published version can't be overwritten. To ship a
build-script/packaging fix for the same CEF binaries, publish a **patch** version. Both families
use a SemVer 2.0.0 3-part scheme: **multiply the last component by 10 to open a patch digit, and
strip the trailing `0` for the base (patch 0)**:

| Family | Base (patch 0) | Patch 1 | Patch 2 |
|--------|----------------|---------|---------|
| Managed `CefGlue.Next.*` (`cefglue_version`) | `149.7827.201` | `149.7827.2011` | `149.7827.2012` |
| Redist `cef.runtime.*` (`CefRuntimePackageVersion`) | `149.0.6` | `149.0.61` | `149.0.62` |

To cut a patch: bump `cefglue_version` in `cef-version.json` and `CefRuntimePackageVersion` in
`CefVersion.props` to the matching `*10 + N` forms, rebuild/republish, and deprecate/unlist the
superseded versions on nuget.org. (A fresh CEF upgrade is always a base release / patch 0.)

> Monotonicity note: this relies on the first component — the chromium major — incrementing on
> every CEF release (this fork ships one CEF version per chromium major). Do **not** adopt a
> second CEF patch within the same chromium major *after* publishing a patch (e.g. patch
> `149.0.6` → `149.0.61`, then adopt CEF `149.0.7` → `149.0.7`), or version ordering would break.

## Files Modified During an Upgrade

| File | What changes | Auto/Manual |
|------|-------------|-------------|
| `cef-version.json` | All version numbers | **Manual** (single source of truth) |
| `.github/workflows/build-cef-packages.yml` | `cefbuildversion` workflow input default | **Manual** (set at trigger time or update default) |
| `Directory.Build.props` | Version properties | **Auto** (reads from `cef-version.json` via `CefVersion.props`) |
| `CefRuntime/make_cefredist_linux.sh` | Download URL | **Auto** (reads from `cef-version.json`) |
| `CefRuntime/make_cefredist_osx.sh` | Download URL | **Auto** (reads from `cef-version.json`) |
| `CefRuntime/make_cefredist_windows.ps1` | Download URL | **Auto** (reads from `cef-version.json`) |
| `build-local-packages.ps1` | `$CefVersion` variable | **Auto** (reads from `cef-version.json`) |
| `CefGlue/Interop/version.g.cs` | CEF version constants, API hashes | **Auto** (regenerated by `cefglue_interop_gen.py`) |
| `CefGlue.Interop.Gen/include/` | CEF C API headers | **Manual** (download from CEF builds) |
| `CefGlue/Classes.g/` | Generated interop classes | **Auto** (regenerated by `cefglue_interop_gen.py`) |
| `README.md` | Version references, release notes | **Manual** |

## Troubleshooting

### Build fails after interop regeneration

CEF may have added, removed, or changed API methods. Check:
- New abstract methods on handler classes that need implementation
- Changed method signatures in proxy classes
- New enum values or removed constants

### NuGet package not found during restore

Ensure:
1. `LocalPackages/` contains the `.nupkg` files for the new version
2. `Nuget.config` lists `LocalPackages` as a source
3. Run `dotnet nuget locals all --clear` to clear the NuGet cache

### CEF binary download fails

1. Verify the build version string is correct on [cef-builds.spotifycdn.com](https://cef-builds.spotifycdn.com/index.html)
2. Check that `+` characters are properly URL-encoded as `%2B` in download URLs
3. Try downloading manually to verify the URL works

### API hash mismatch at runtime

If you get an error about CEF API hash mismatch:
1. Ensure `version.g.cs` was regenerated with the correct CEF headers
2. Verify the CEF binaries match the version in `cef-version.json`
3. Clean and rebuild: `dotnet clean && dotnet build`

### Linux ARM64 issues

See [LINUX.md](LINUX.md) for ARM64-specific workarounds related to TLS (Thread Local Storage) limitations.
