<p align="right">
  <strong>🇺🇸 English</strong> · <a href="./README.de.md">🇩🇪 Deutsch</a>
</p>

# RenderCode (`v1.0.0`) — Official Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v1.0.0-0f4c81)](https://renderlabels.com/rendercode/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/rendercode/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/rendercode-1.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Clean-Room Zero-Dependency Rust 1D/2D Barcode SDK — 73 Symbologies & GS1/EPC/Swiss-QR Profiles**
>
> 🌐 **Product Page:** https://renderlabels.com/rendercode/ · 📖 **Manual:** https://renderlabels.com/rendercode/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/rendercode/#playground

![RenderCode Preview](./samples/previews/preview.svg)

## Overview & Core Capabilities

- 73 symbologies & profiles (50 core symbology engines + 23 GS1/HIBC/payment/postal profiles)
- SVG, PNG, and raw module matrix rendering with zero external dependencies
- Drop-in Zint C-API compatibility shim header (rendercode_zint_compat.h)
- 100% offline RFC 8032 Ed25519 license verification

- **Supported Platforms:** `win-x64, linux-x64, linux-x86, linux-arm64, linux-armhf, wasm32`
- **Language Bindings:** `C, C++, C#/.NET, Go, Python, Node.js/WASM, PHP, Java, Rust`
- **Offline Licensing:** RFC 8032 Ed25519 (`RENDERCODE-1....`) — zero phone-home, zero telemetry, 100% air-gap ready.

## Industry Use Cases & Enterprise Scenarios

| Industry / Use Case | Typical Production Workflow |
|---|---|
| **GS1 Supply Chain** | GS1-128, GS1 DataMatrix (ECC200), ITF-14 & EAN/UPC shipping & retail codes |
| **European Payments** | EPC QR (SEPA GiroCode) & Swiss QR-Bill payment slips with exact quiet zones |
| **Healthcare & UDI** | HIBC LIC/PAS & ISO/IEC 16022 medical device identification barcodes |
| **Drop-In Zint Migration** | C-ABI compatibility shim (`rendercode_zint_compat.h`) with 0 GPL/LGPL deps |

## 60-Second Quickstart

```bash
# 1. Clone this showcase repository
git clone https://github.com/inetconnector/rendercode-barcode-showcase.git
cd rendercode-barcode-showcase

# 2. Download the official multi-architecture SDK archive from renderlabels.com
#    https://renderlabels.com/rendercode/rendercode-sdk-1.0.0.zip

# 3. Run the Python quickstart
python examples/python/quickstart.py

# 4. Run the enterprise scenario demo
python examples/scenarios/enterprise_scenario.py
```

## Integration Architecture

```mermaid
flowchart LR
  In["Synthetic Input<br/>samples/inputs/gs1_datamatrix.json"] --> App["Host Application<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stable C-ABI / WASM-ABI<br/>RenderCode v1.0.0"]
  ABI --> Out["Deterministic Output<br/>SVG / PDF / JSON / Validation"]
```

See [docs/ARCHITECTURE.md](./docs/ARCHITECTURE.md) for integration details.

## Verified Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Interface | p50 | p95 | Throughput |
|---|---|---:|---:|---:|
| QR Code encode+SVG | `Python ctypes -> rendercode.dll` | 89.9 µs | 97.5 µs | **11,008.4 ops/s** |
| Code 128 encode+SVG | `Python ctypes -> rendercode.dll` | 12.8 µs | 13.7 µs | **75,200.7 ops/s** |
| DataMatrix ECC200 encode+SVG | `Python ctypes -> rendercode.dll` | 27.6 µs | 28.2 µs | **36,043.2 ops/s** |

## Standards, Conformance & Scope Boundaries

| Standard / Specification | Status |
|---|---|
| `GS1-128` | Implemented / Profile Verified |
| `GS1 DataMatrix (ECC200)` | Implemented / Profile Verified |
| `ISO/IEC 18004 (QR Code)` | Implemented / Profile Verified |
| `ISO/IEC 16022 (Data Matrix)` | Implemented / Profile Verified |
| `ISO/IEC 15417 (Code 128)` | Implemented / Profile Verified |
| `ISO/IEC 15438 (PDF417)` | Implemented / Profile Verified |
| `ISO/IEC 24778 (Aztec)` | Implemented / Profile Verified |
| `EPC QR / Swiss QR` | Implemented / Profile Verified |

**Transparent Scope Boundaries:**
- Digital software raster quality audit verified; calibrated physical ISO/IEC 15415/15416 optical hardware verifiers are outside software scope (BLK-RC-PHYS).
- No macOS .dylib binary shipped.

## Licensing, 14-Day Trial Key & Official Links

- **Showcase Demo Code in this Repo:** MIT License ([LICENSE](./LICENSE))
- **Commercial SDK Binaries & 14-Day Trial Key:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/rendercode-1.0.0.cdx.json
- **Umbrella Suite Hub (All 12 SDKs):** https://github.com/inetconnector/renderlabels-suite-showcase
