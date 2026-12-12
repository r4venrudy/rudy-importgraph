<p align="center"><img src="assets/banner.svg" alt="Rudy ImportGraph — inspect DLL chains, explain broken bindings" width="100%"></p>
<p align="center"><a href="https://rudy.systems">Rudy Systems</a> · <a href="https://github.com/r4venrudy/rudy-importgraph/releases">Downloads</a> · <a href="docs/FORMAT.md">Architecture and contracts</a> · <a href="#quick-start">Quick start</a></p>

# Rudy ImportGraph

**Audit the dependency chain a Windows release declares before shipping it.** ImportGraph is a C# library and command-line tool that reads PE import/export tables offline, binds package-local symbols, follows export forwarders and explains missing dependencies, machine mismatches and header hardening concerns.

A DLL can exist in your release and still export the wrong symbol, forward it into a missing DLL, or target the wrong machine. ImportGraph follows those relationships through a supplied flat package directory and emits a reviewable graph, findings and captured-file identities. It reads bytes without loading the inspected binaries.

**v0.1.0-preview · C# / .NET 10 · Windows / Linux / macOS · MIT · Standard library only**

## What it does

| Layer | Capability |
| --- | --- |
| Binary reader | PE32/PE32+ headers, non-overlapping sections and checked RVA-to-file mapping. |
| Imports | Named and ordinal lookup, unbound IAT fallback, eager and delay-load dependencies, bounded PE32 legacy descriptor VA conversion. |
| Exports | Aliases, ordinal gaps, exact case-sensitive symbol names and bounded forwarder chains. |
| Closure | Case-insensitive package DLL names, missing modules/symbols, qualified machine mismatch checks, AnyCPU flags, shortest paths and strongly connected components. |
| Review | Declared DEP/ASLR gaps, stripped relocations with DYNAMIC_BASE, writable/executable section declarations and certificate-record framing. |
| Evidence | SHA-256 of captured bytes, deterministic JSON, SARIF 2.1.0, escaped DOT graphs and module/finding snapshot comparisons. |
| Deployment | Explicit external DLL allowances and findings/drift exit gates. |

## Quick start

Download a [preview archive](https://github.com/r4venrudy/rudy-importgraph/releases/tag/v0.1.0-preview), compare its SHA-256 against `SHA256SUMS.txt`, and extract it. Install the **.NET 10 runtime**. Use the ZIP on Windows (`bin\importgraph.cmd`) or the executable shell wrapper in the TAR on Linux/macOS (`bin/importgraph`). The same managed binaries work across these systems.

The supplied examples are **inert parser metadata fixtures**, not runnable applications. Inspect them with the tool; do not launch their `.exe` files.

```sh
dotnet lib/importgraph.dll audit --root examples/clean --entry app.exe --format json
dotnet lib/importgraph.dll audit --root examples/forwarded --entry app.exe --format dot
dotnet lib/importgraph.dll audit --root examples/broken --entry app.exe --format sarif
dotnet lib/importgraph.dll audit --root examples/wrong-architecture --entry app.exe
```

The first two commands exit 0. The latter two intentionally exit 1: the broken package lacks an imported export, and the last package crosses x64/x86.

For a real release, explicitly name dependencies supplied outside your package:

```sh
dotnet lib/importgraph.dll audit --root ./release --entry app.exe --external kernel32.dll --external user32.dll --format json
```

Repeat `--external` for each approved external DLL. No system-DLL list is assumed. If a named DLL exists inside the supplied package, its exports are still checked; an external allowance cannot bypass that check. External exports remain **unverified**, including when reached through a forwarder.

## Compare releases

```sh
dotnet lib/importgraph.dll audit --root ./before --format json > before.json
dotnet lib/importgraph.dll audit --root ./after --format json > after.json
dotnet lib/importgraph.dll compare --before before.json --after after.json --format json
```

Snapshots must be current ImportGraph audit reports. Comparisons report added, removed and byte-changed module identities plus finding additions/removals. Module names are matched case-insensitively. A byte change is evidence of a different artifact, not necessarily an ABI break. A supplied snapshot is an operator reference, not an authenticated attestation.

| Exit | Meaning |
| --- | --- |
| 0 | Audit gate is clear, comparison is unchanged, or `--fail-on never` was selected for audit. |
| 1 | Audit findings reach the selected threshold, or comparison detects drift. A complete report is emitted. |
| 2 | Invalid/unsupported input, arguments or I/O. Invalid input produces diagnostics on stderr. |

`audit --fail-on error` is the default. Use `warning` to gate header hardening findings or `never` to collect evidence without a findings gate. Dependency cycles are reported as informational strongly connected components, not as exploits or ordered cycle witnesses.

## Install the .NET tool package

The release also contains `Rudy.ImportGraph.Tool.0.1.0-preview.nupkg`. With the .NET 10 **SDK** installed, put it in a local package directory:

```sh
dotnet tool install Rudy.ImportGraph.Tool --version 0.1.0-preview --tool-path ./tools --add-source ./packages --configfile NuGet.Config
./tools/rudy-importgraph --version
./tools/rudy-importgraph audit --root ./release --format json
```

On Windows invoke `tools\rudy-importgraph.exe`. Installation is tested against an isolated local package source. The NuGet package is a downloadable release asset; it is not claimed to be published on nuget.org.

## Build and validate

Use the .NET 10 SDK. `global.json` selects 10.0.402 or a newer patch in that feature band; CI pins 10.0.403. NuGet sources are cleared and the core has no third-party dependencies. Python is release/test infrastructure.

```sh
dotnet build -c Release
dotnet run --project tests/ImportGraph.Tests -c Release
dotnet run --project examples/FixtureBuilder -c Release -- artifacts/fixtures
python tools/package.py
python tests/package.py
```

Validation includes an independently compiled native DLL pair compared with LLVM on Linux CI, PEReader header comparisons, actual compiled managed PE images, aliases/ordinals/forwarders, strict CLI checks, 1500 seeded byte mutations, truncations and aggregate parser budgets. Packaging tests extract and execute the managed tool and install its NuGet package into an isolated tool directory. CI runs on Windows, Ubuntu and macOS. These are bounded validation samples, not a correctness or performance proof.

## Analysis boundaries

The resolution model is deliberately **package-local**. It does not reproduce the Windows loader's KnownDLLs, API sets, SxS manifests, registry/search-order behavior, dynamic loading, hybrid ISA emulation or .NET assembly-reference binding. These gaps are explicit external dependencies or documented profile limits, not silent claims of complete loadability.

Only top-level `.dll` / `.exe` files in the supplied directory are considered. Links, case-colliding basenames, unsupported metadata and overlapping sections are rejected. File lengths and modification times are checked around reads, and parsed bytes are copied and hashed. Keep the package immutable during analysis; reads across a directory are not an atomic filesystem snapshot.

The preview accepts at most 256 PE files, 16 MiB per file and 128 MiB total; 8192 directory entries; 96 sections; 512 imported libraries per image; 16384 imported symbols and 16384 export address slots per image; and 100000 imported-symbol/export-slot entries across the package. Names are bounded ASCII, metadata RVAs must be file-backed, forwarder traversal stops after 32 hops, and saved snapshots are limited to eight MiB / 64 JSON levels. Full details are in [the format contract](docs/FORMAT.md).

Certificate records indicate only framed certificate data. Signatures, Authenticode digests, trust chains and revocation are not verified. Header flags and section declarations are review indicators; runtime mitigations and exploitability are not established.

---

<p align="center"><strong>RUDY SYSTEMS</strong><br>Systems engineering · Security research · Reviewable evidence<br><a href="https://rudy.systems">rudy.systems</a></p>
