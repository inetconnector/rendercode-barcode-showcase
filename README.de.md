<p align="right">
  <a href="./README.md">🇺🇸 English</a> · <strong>🇩🇪 Deutsch</strong>
</p>

# RenderCode (`v1.0.0`) — Offizielles Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/de/rendercode/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/de/rendercode/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/rendercode-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Clean-Room Zero-Dependency Rust 1D/2D Barcode-SDK — 73 Symbologien & GS1/EPC/Swiss-QR-Profile**
>
> 🌐 **Produktseite (DE):** https://renderlabels.com/de/rendercode/ · 📖 **Handbuch:** https://renderlabels.com/rendercode/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/rendercode/#playground

![RenderCode Preview](./samples/previews/preview.svg)

## Überblick & Kernfunktionen

- 73 symbologies & profiles (50 core symbology engines + 23 GS1/HIBC/payment/postal profiles)
- SVG, PNG, and raw module matrix rendering with zero external dependencies
- Drop-in Zint C-API compatibility shim header (rendercode_zint_compat.h)
- 100% offline RFC 8032 Ed25519 license verification

- **Unterstützte Plattformen:** `win-x64, linux-x64, linux-x86, linux-arm64, linux-armhf, wasm32`
- **Sprach-Bindings:** `C, C++, C#/.NET, Go, Python, Node.js/WASM, PHP, Java, Rust`
- **Offline-Lizenzierung:** RFC 8032 Ed25519 (`RENDERCODE-1....`) — kein Phone-Home, keine Telemetrie, 100 % Air-Gap-fähig.

## Branchen- & Einsatzszenarien

| Branche / Anwendungsfall | Typischer Produktions-Workflow |
|---|---|
| **GS1 Supply Chain** | GS1-128, GS1 DataMatrix (ECC200), ITF-14 & EAN/UPC für Logistik & Handel |
| **Europäischer Zahlungsverkehr** | EPC QR (SEPA GiroCode) & Swiss QR-Rechnung mit exakten Ruhezonen |
| **Gesundheitswesen & UDI** | HIBC LIC/PAS & ISO/IEC 16022 Medizinprodukte-Kennzeichnung |
| **Drop-In Zint-Migration** | C-ABI-Kompatibilitäts-Header (`rendercode_zint_compat.h`) ohne GPL/LGPL |

## 60-Sekunden-Schnellstart

```bash
# 1. Showcase-Repository klonen
git clone https://github.com/inetconnector/rendercode-barcode-showcase.git
cd rendercode-barcode-showcase

# 2. Offizielles Multi-Architektur-SDK von renderlabels.com laden
#    https://renderlabels.com/rendercode/rendercode-sdk-1.0.0.zip

# 3. Python-Schnellstart ausführen
python examples/python/quickstart.py

# 4. Branchen-Szenario ausführen
python examples/scenarios/enterprise_scenario.py
```

## Integrationsarchitektur

```mermaid
flowchart LR
  In["Synthetischer Input<br/>samples/inputs/gs1_datamatrix.json"] --> App["Host-App<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stabile C-ABI / WASM-ABI<br/>RenderCode v1.0.0"]
  ABI --> Out["Deterministischer Output<br/>SVG / PDF / JSON / Validierung"]
```

Siehe [docs/ARCHITECTURE.de.md](./docs/ARCHITECTURE.de.md) für Details.

## Verifizierte Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Schnittstelle | p50 | p95 | Durchsatz |
|---|---|---:|---:|---:|
| QR Code encode+SVG | `Python ctypes -> rendercode.dll` | 89.9 µs | 97.5 µs | **11,008.4 ops/s** |
| Code 128 encode+SVG | `Python ctypes -> rendercode.dll` | 12.8 µs | 13.7 µs | **75,200.7 ops/s** |
| DataMatrix ECC200 encode+SVG | `Python ctypes -> rendercode.dll` | 27.6 µs | 28.2 µs | **36,043.2 ops/s** |

## Standards, Konformität & Transparente Grenzen

| Standard / Spezifikation | Status |
|---|---|
| `GS1-128` | Implemented / Profile Verified |
| `GS1 DataMatrix (ECC200)` | Implemented / Profile Verified |
| `ISO/IEC 18004 (QR Code)` | Implemented / Profile Verified |
| `ISO/IEC 16022 (Data Matrix)` | Implemented / Profile Verified |
| `ISO/IEC 15417 (Code 128)` | Implemented / Profile Verified |
| `ISO/IEC 15438 (PDF417)` | Implemented / Profile Verified |
| `ISO/IEC 24778 (Aztec)` | Implemented / Profile Verified |
| `EPC QR / Swiss QR` | Implemented / Profile Verified |

**Transparente Leistungsgrenzen:**
- Digital software raster quality audit verified; calibrated physical ISO/IEC 15415/15416 optical hardware verifiers are outside software scope (BLK-RC-PHYS).
- No macOS .dylib binary shipped.

## Lizenzierung, 14-Tage-Testkey & Offizielle Links

- **Showcase-Code in diesem Repo:** MIT-Lizenz ([LICENSE](./LICENSE))
- **Kommerzielle SDK-Binärdateien & 14-Tage-Testkey:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/rendercode-1.0.0.cdx.json
- **Umbrella Suite Hub (alle 12 SDKs):** https://github.com/inetconnector/renderlabels-suite-showcase
