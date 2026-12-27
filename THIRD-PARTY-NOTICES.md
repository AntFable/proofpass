# Third-party notices

Original ProofPass code and associated software documentation: MIT, copyright (c) 2026 Anthony Douglas. The scope is defined in LICENCE-DECISION.md; original branding/artwork and standalone non-code assets are excluded. This release is source-only; generated third-party runtime assets are intentionally omitted.

Bundled in this source tree: DM Sans, Lora and IBM Plex Sans font files under SIL Open Font License 1.1; original copyright/terms are retained in `dist/fonts/*OFL.txt`. WebView2 SDK legal notice files are retained for reference; SDK binaries are not included. Application icon/SVGs are original project assets; no third-party graphic is embedded.

Acquired only during explicit contributor setup, not included in this source-prep archive:
- [PDF.js / pdfjs-dist 6.5.438](https://www.npmjs.com/package/pdfjs-dist/v/6.5.438), Mozilla, Apache-2.0. The exact public tarball SHA-512 and imported individual byte hashes appear in `scripts/vendor-lock.json`; fetched distribution license and subcomponent notices are placed under `dist/vendor/pdf/` unchanged. Adobe CMap, PDFium/Foxit fonts, Liberation (GPLv2 with font exception), and QuickJS, qcms, OpenJPEG, JBIG2 and PDF.js WASM-related files have their own supplied licence terms; inspect these notices before public redistribution. GPLv2 font and compiled WASM corresponding-source obligations require separate review before binary release. We do not assert that notices alone meet every downstream obligation.
- [fflate 0.8.4](https://www.npmjs.com/package/fflate/v/0.8.4), MIT; unchanged browser ESM source and license are hydrated from the official package. 
- [Microsoft WebView2 SDK 1.0.4402.50](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4402.50), SDK archive SHA-256 CE932A5FC2E49A050839434EEC3D31F8FF0B7CB8E2FFCC79CB541B256F4B1F2B. The Windows build script verifies Microsoft compiler, NuGet, SDK and loader. `WEBVIEW2-LICENSE.txt` and `WEBVIEW2-NOTICE.txt` retain package terms. Runtime installed separately by user. No Microsoft binaries or custom executable are included; public binary release requires licence/signing review.

Contributors should not commit hydrated dependencies, SDKs, executables or test logs. Third-party terms are independent from the application MIT licence.
