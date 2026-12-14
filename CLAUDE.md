# CLAUDE.md

Guidance for working in this repository. The full, authoritative CEF-upgrade
procedure lives in **[UPGRADE.md](UPGRADE.md)** — this file is orientation plus
the non-obvious gotchas that trip up an upgrade.

## What this repo is

A fork of [OutSystems/CefGlue](https://github.com/OutSystems/CefGlue) — a .NET
binding for the Chromium Embedded Framework (CEF), providing **Avalonia** and
**WPF** browser controls. Requires the **.NET 10 SDK**.

Layout is **flat**: the repo root directly contains the projects
(`CefGlue/`, `CefGlue.Common/`, `CefGlue.Avalonia/`, `CefGlue.WPF/`,
`CefGlue.Interop.Gen/`, `CefRuntime/`, `CefGlue.Tests/`, …) and the solution
`Xilium.CefGlue.slnx`. There is **no nested `CefGlue/CefGlue/` solution folder**.

The `.slnx` has **no `x64` solution configuration** — build/restore/test from
the repo root and do **not** pass `-p:Platform=x64` at the solution level
(project-level platform is fine).

## Build & test

```bash
dotnet restore Xilium.CefGlue.slnx
dotnet build   Xilium.CefGlue.slnx -c Release
dotnet test    CefGlue.Tests/CefGlue.Tests.csproj -c Release
```

- **`CefGlue` (core), `CefGlue.Common.Shared`, `CefGlue.BrowserProcess.Core`
  build without the redist packages.** Everything downstream of `CefGlue.Common`
  (Avalonia/WPF/Demos/Tests) can only *restore* once the `cef.runtime.*` packages
  for the current version exist (see below) — **including the Windows ones**
  (`cef.runtime.win-x64`/`win-arm64`), which this fork builds itself as of CEF 154.0.33.
- **Tests: all 148 pass, 1 skipped on Windows** (149 total) as of CEF 158.0.7. The tests
  pin **NUnit 3.12**: `[Platform(...)]` throws "Unknown framework version" on .NET 10 and
  **silently drops the whole fixture** from discovery (watch the total, not just failures),
  and `Assert.Ignore` is reported as a *failure* under the assembly-wide `[Timeout]` — use
  `[ExcludeOnWindows("reason")]` to skip. `TestBase` sets
  `CefSettings.BrowserSubprocessPath` (CEF can't self-host `testhost.exe`) and a
  valid `RootCachePath` (the Chrome runtime crashes if a request-context
  `CachePath` isn't a child of `RootCachePath`) — keep both.

## Upgrading CEF — the gotchas

Do the full procedure in [UPGRADE.md](UPGRADE.md). The parts that bite:

### 1. Check the CEF CDN — it is the only external gate

All runtime packages are fork-built (`cef.runtime.{win,linux,osx}-*`), so no third-party
nuget package paces an upgrade any more. The only requirement is that the CDN has the
needed architectures for the version you want:

```bash
curl -s https://cef-builds.spotifycdn.com/index.json
```

Confirm a build exists for `windows64`, `windowsarm64`, `linux64`, `linuxarm64`, `macosx64`
and `macosarm64` before starting. Windows packages are fork-built from CEF 154.0.33 on;
before that the repo depended on `chromiumembeddedframework.runtime*` (same maintainer as
CefSharp), which lagged CEF stable by days and published only some patches per major —
that dependency is gone.

### 2. Version bookkeeping — two families, set by hand

| File | Property | Scheme | Example (156) |
|------|----------|--------|---------------|
| `cef-version.json` | `cefglue_version` (managed `CefGlue.Next.*`) | `{CefMajor}.{ChromeBuild}.{ChromePatch}` | `158.8127.108` |
| `CefVersion.props` | `CefRuntimePackageVersion` (redist `cef.runtime.*`) | the CEF version `{CefMajor}.{CefMinor}.{CefPatch}` | `158.0.7` |

`upgrade-cef.ps1` derives and writes `cef-version.json`; **`CefRuntimePackageVersion`
is NOT auto-derived — bump it by hand.** A fresh upgrade is a base release. To
**republish the same CEF binaries** with a build-script fix (nuget versions are
immutable), use the **x10 patch scheme**: multiply the last component by 10 and add
the patch number — managed `158.8127.108 → 158.8127.1081`, redist `158.0.7 → 158.0.71`.

### 3. Headers — overlay both platforms; don't chase enums

- Download the **`linux64` AND `windows64` minimal** packages and overlay **both**
  into `CefGlue.Interop.Gen/include/` (do not mirror-delete). The Windows-specific
  headers (`cef_sandbox_win.h`, `internal/cef_*_win.h`, `wrapper/cef_library_loader.h`)
  ship **only** in the windows package. `CefGlue.Interop.Gen/.gitignore` curates
  which headers are tracked (excludes `base/`, `capi/`, `test/`, `views/`).
- The enums in `CefGlue/Enums/*.cs` are **hand-written and deliberately partial**
  (they've lagged the header since CEF 134). New CEF values that are appends
  before a `*_NUM_VALUES` sentinel or renames **don't shift existing ordinals**, so
  binary layout is safe — **do not add them during an upgrade** unless something
  references them.

### 4. Regenerate interop; fix the generator, never the `.g.cs`

```bash
cd CefGlue.Interop.Gen
python -B cefglue_interop_gen.py --cpp-header-dir include --cefglue-dir ../CefGlue/ --no-backup
```

**A new CEF class aborts the generator** with
`ERROR! Class role must be defined. Class name <X>` — `schema_cef3.py`'s `classdef`
is a hand-maintained registry, so every class in the headers needs an entry
(`ROLE_HANDLER` for a client/callback class, `ROLE_PROXY` for a library one).
Registering it emits `Classes.g/<X>.g.cs` + `Interop/Classes.g/<x>_t.g.cs`, and
**the hand-written half is yours to write**: the thunks in
`CefGlue/Classes.Handlers/<X>.cs`, the `get_<x>` thunk on whichever class exposes it,
and any `cef_*_t` structs the new signatures reference (those are hand-written in
`CefGlue/Interop/Structs/`, not generated). Verify a new struct's layout against the
headers before trusting it — `cl /I CefGlue.Interop.Gen` on a tiny `offsetof`/`sizeof`
program is the only check that catches a wrong field order, because the runtime
API-hash check does not look at layout. CEF 158 needed all of this for
`CefInputHandler`.

Generated files (`CefGlue/Classes.g/*.g.cs`, `CefGlue/Interop/**/*.g.cs`,
`version.g.cs`) say *DO NOT MODIFY*. A clean patch upgrade usually changes **only
`version.g.cs`** (version constants + API hashes). If generated output is wrong,
fix **`CefGlue.Interop.Gen/make_interop.py`** and regenerate — do not hand-edit the
`.g.cs`. (The generator emits CRLF; see line endings below.)

### 5. Redist packages (`cef.runtime.*`) — fork-custom, built by CI or locally

**All six runtimes are fork-built** — Windows included, as of CEF 154.0.33. Normally CI
(`.github/workflows/build-cef-packages.yml`) produces them.

The **Windows** RIDs need no WSL (`make_cefredist_windows.ps1` runs under `powershell`
locally and `pwsh` on CI) but they do need **`bzip2`**: the `tar.exe` bundled with Windows
is a bsdtar built without bzip2 and **hangs forever at 0% CPU** on a `.tar.bz2` instead of
failing, so the script decompresses with bzip2 first (it ships with Git for Windows) and
hands tar a plain `.tar`.

```bash
# from CefRuntime/
dotnet pack CefRuntime.csproj --runtime win-x64     "/p:CefBuildVersion=<full+version>" -c Release
dotnet pack CefRuntime.csproj --runtime win-arm64   "/p:CefBuildVersion=<full+version>" -c Release
```

The Linux/macOS RIDs still use the bash scripts, which on Windows go through **WSL**:

```bash
# from CefRuntime/ — run each RID; use PowerShell so /p: isn't mangled by MSYS
dotnet pack CefRuntime.csproj --runtime linux-x64   "/p:CefBuildVersion=<full+version>" -c Release
dotnet pack CefRuntime.csproj --runtime linux-arm64 "/p:CefBuildVersion=<full+version>" -c Release
dotnet pack CefRuntime.csproj --runtime osx-x64     "/p:CefBuildVersion=<full+version>" -c Release
dotnet pack CefRuntime.csproj --runtime osx-arm64   "/p:CefBuildVersion=<full+version>" -c Release
```

- Output → `LocalPackages/` (a nuget source in `Nuget.config`). **Verify size:
  ~130–145 MB good, <1 MB broken.**
- WSL needs `curl tar strip bzip2 rsync`; **`linux-arm64` also needs
  `binutils-aarch64-linux-gnu`** (`aarch64-linux-gnu-strip`).
- The pack via WSL rewrites `make_cefredist_*.sh` line endings (CRLF→LF); revert
  that noise with `git checkout -- CefRuntime/make_cefredist_*.sh` afterward.
- After rebuilding a package, clear its stale extraction under `packages/cef.runtime.<rid>/<ver>`
  before re-restoring, or nuget reuses the old copy.

## Conventions

- **Line endings:** tracked `.cs`/`.py` files are **LF** in HEAD. Some editors flip
  them to CRLF and produce whole-file diffs. Verify with the git blob
  (`b"\r\n" in $(git cat-file -p HEAD:<file>)`), not `grep -cU $'\r'` (unreliable
  here). When an edit churns the whole file, normalize back to the file's original
  EOL (a byte-level replace preserving the existing ending works cleanly).
- **CEF proxy lifetime:** proxies are ref-counted (`AddRef`/`Release` on the native
  object). A proxy's `ToNative()` must `AddRef()` before handing the pointer to a
  native "in" parameter — CEF's `CToCpp::Wrap` consumes one reference. Skipping it
  frees the object under a live managed proxy (use-after-free crash).
- Commits follow **Conventional Commits** (`fix(...)`, `build(...)`, `test:` …).
