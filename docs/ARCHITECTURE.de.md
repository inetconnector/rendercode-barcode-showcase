# RenderCode v1.0.0 — Integrationsarchitektur

1. **Host-Anwendung** (Python, C#, Go, Rust, Java, PHP, C/C++ oder Browser-WASM) übergibt strukturierte Eingaben (`samples/inputs/gs1_datamatrix.json`).
2. **Stabile C-ABI / WASM-Grenze** (`rendercode`) arbeitet deterministisch und 100 % ohne Netzwerkkontakt.
3. **Offline-Ed25519-Lizenzierung** (`RENDERCODE-1....`) prüft Lizenzen vollständig air-gapped.
4. **Verifizierte Lieferkette:** BSI TR-03183-2 CycloneDX 1.6 SBOM unter https://renderlabels.com/sbom/.
