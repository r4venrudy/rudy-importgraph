# ImportGraph architecture and input contract

`ImportGraph.Core` is a standard-library C# parser and graph engine. `ImportGraph.Cli` validates arguments, invokes the engine and renders results. Test fixture construction is separate from production parsing; Python only builds packages and drives integration checks.

## Pipeline

1. Enumerate a supplied flat directory, check file and work ceilings, and read explicit PE files.
2. Copy bytes; decode DOS/COFF/optional/section headers and reject ambiguous file or virtual extents.
3. Parse selected RVA-backed import, export, delay and CLR flag tables. The security directory is a file offset, not an RVA.
4. Index package module names case-insensitively and exported names case-sensitively. Ordinals remain distinct from names.
5. Resolve imports and forwarders, recording missing/explicit-external relationships and qualified machine mismatches.
6. Compute entry closure/shortest paths and strongly connected components; attach review findings and captured SHA-256 identities.
7. Serialize deterministic package-relative reports or compare bounded operator-supplied snapshots.

## Supported profile

PE32/PE32+ executable-image headers are accepted, with coherent known x86/x64/ARM64 magic and aligned, non-overlapping sections. Virtual zero-fill cannot supply metadata bytes. Exported data addresses may lie in mapped virtual sections without supplying metadata bytes. Export name pointers must be sorted and names unique. Export aliases may share an ordinal; zero address slots are gaps.

Names use printable ASCII and a terminating NUL within 512 bytes. Module basenames are at most 255 ASCII letters/digits/periods/underscores/hyphens and have `.dll` / `.exe` suffixes; a bare dependency stem receives `.dll`. Root package filenames must match this profile. Other driver/image forms may fail this preview's profile rather than being judged malicious.

Forwarders split at their final period into a module and name or `#ordinal`. Ordinals fit 16 bits. This static profile does not model ambiguous dotted function names. Forwarded edges participate in reachability and machine checks. Explicit external forwarders are unverified, not successful symbol bindings.

Eager lookup falls back to IAT only for unbound descriptors. Bound IATs lacking a lookup table are rejected. Delay descriptors with `RvaBased` set use RVAs; the preview also converts descriptor VA fields for PE32 images whose legacy lookup entries use standard import-name RVAs. Other legacy/bound delay layouts are unsupported. This is a conservative parser profile, not a replacement Windows loader.

CLR flags qualify x86 IL-only images without required/preferred 32-bit flags as AnyCPU. Full CLR metadata and managed assembly references are not analyzed. Unknown/hybrid machine combinations are informational; only ordinary known machine mismatches receive error severity.

## Reports and trust

Audit schema: `rudy.importgraph.audit/v1`. Fields include modules, raw artifact SHA-256 values, import/export metadata, package/forwarder/external edges, findings, component membership and shortest paths. File data is not serialized. Modules and findings are sorted deterministically. SHA-256 binds captured bytes; it is not a publisher signature.

Diff schema: `rudy.importgraph.diff/v1`. Comparison considers module hashes and finding identity, not a complete semantic ABI equivalence relation. Snapshots are bounded to eight MiB, 256 module identities, 100000 findings and 64 JSON levels. Duplicate fields, malformed identities and unknown schemas are rejected. Very large audit reports may exceed the preview's comparison-input ceiling.

Header mitigation findings inspect NX_COMPAT, DYNAMIC_BASE, RELOCS_STRIPPED and section write/execute bits. Certificate framing checks file extent/alignment and record lengths; certificate payloads, chains and Authenticode trust are outside the contract.

Host pointers and reflection-based mutation by an embedding process are outside the trust boundary. Directory reads detect ordinary length/time/link changes but do not defeat hostile concurrent writers that restore metadata. All supplied PE files are parsed before entry-closure filtering; an invalid unused file still rejects the package.

## References

- [Microsoft PE/COFF format](https://learn.microsoft.com/en-us/windows/win32/debug/pe-format)
- [System.Reflection.PortableExecutable PEReader](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.portableexecutable.pereader)
- [OASIS SARIF 2.1.0](https://docs.oasis-open.org/sarif/sarif/v2.1.0/os/sarif-v2.1.0-os.html)
