# ProofPass

**Private source-release candidate.** Original ProofPass code is MIT-licensed. The owner has approved the licence; making this repository publicly visible is a separate decision. The repository and its contents have not been publicly released.

ProofPass is an offline evidence-reading workbench for people who need to compare a draft report with its supporting documents. Load the draft and sources, find matching passages and figures, review each claim, record your judgement and export a transparent audit. An exact match is not proof that the claim is true.

## Try the workflow

1. Open the fictional example to see what exact, ambiguous and missing matches look like. Or choose your own draft and source documents.
2. Check each result against its source location, surrounding wording and any contradiction. Add a claim manually if automatic extraction missed it.
3. Save an editable review project if you want to reopen the analysis, or export CSV, Markdown or JSON for audit. Reopening a project rechecks evidence and marks saved judgements stale until reconfirmed.

ProofPass is deterministic and uses no AI model, account, tracking, uploaded document service or runtime cost. It intentionally avoids claims about underlying truth, causation or legal compliance. Suitable for evidence review, not an automated verification certificate.

## Build and test locally

Requirements: Python 3.9+ for dependency preparation and a current browser for the web reference build; Node 22+ for tests. On Windows, use an installed official Microsoft Edge WebView2 runtime and a signed .NET Framework compiler for the native wrapper.

```sh
# no npm install or scripts are executed; dependencies verified before extraction
python3 scripts/prepare-vendor.py
python3 scripts/prepare-vendor.py --verify-only
node --test tests/*.test.mjs
python3 -m http.server 8765 --bind 127.0.0.1
```

Open `http://127.0.0.1:8765/dist/` for the application, and `http://127.0.0.1:8765/tests/browser-fixtures/` for the synthetic TXT/DOCX/PDF parser smoke test. The application has no remote asset requests; localhost is just a development server. Stop it with Ctrl+C. Do not use `file://` for module scripts. The first dependency preparation contacts the public npm registry for exact `pdfjs-dist` 6.5.438 and `fflate` 0.8.4 archives; each archive's SHA-512 and **205 exact file SHA-256 values** are pinned. Package code is not run during setup. A verified cache is supported via `--cache-dir PATH` containing `pdfjs-dist.tgz` and `fflate.tgz`; `--verify-only` never accesses the network. Once hydrated, the app runs offline. Generated `dist/vendor/` must not be committed to the public source tree.

### Windows reference packaging

Use the official [WebView2 runtime](https://developer.microsoft.com/microsoft-edge/webview2/) and the official [WebView2 1.0.4402.50 SDK package](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4402.50) plus signed [NuGet.exe](https://www.nuget.org/downloads). Run the dependency verification first. Then, from PowerShell:

```powershell
python scripts/prepare-vendor.py --verify-only
.\Build-Windows.ps1 -SdkPackage C:\path\microsoft.web.webview2.1.0.4402.50.nupkg -NuGetExe C:\path\nuget.exe -OutputDirectory C:\path\new-proofpass-build
```

The script verifies the SDK archive SHA-256, SDK signatures, compiler/NuGet/loader Microsoft signatures and compiles the native x64 host in a new directory. The host is locally compiled and unsigned; do not bypass operating-system trust warnings. The native code is unchanged from the prior local-tested release; packaging here is source-only and must be revalidated on Windows. See `RELEASE-CHECKLIST.md` before distribution. The private source tree does not contain a portable executable or SDK binaries. Do not redistribute hydrated third-party vendor assets without checking their terms, including standard font and WASM source obligations (see `THIRD-PARTY-NOTICES.md`).

## Privacy and limits

Inputs: TXT, Markdown, CSV, DOCX and searchable PDF; 15 MiB per document, 400,000 extracted characters, 200 PDF pages, 12 sources, 1.2 million combined source characters, 150 claims; saved projects up to 12 MiB. OCR must be performed separately. Text extraction may not capture tables, diagrams, columns, image text, footnotes, headers or tracked-change meaning. Ambiguous or missing matches are not proof of inconsistency. All example material is fictional.

A saved project contains complete extracted draft/source text and human decisions in **unencrypted local JSON**. Exports may contain private excerpts. Files and project identifiers are not cryptographically authenticated. Save only to an appropriate local location. The Windows host denies nonlocal application navigation/resources, pop-ups, host objects, web messages and permission requests, uses a temporary InPrivate profile, and removes it on normal close on a best-effort basis. OS paging, runtime telemetry and file-history traces are not independently audited; this is not a forensic-no-traces guarantee. Never upload or share confidential source material for bug reports.

## Project structure

- `dist/`: original HTML, JS modules, CSS, local OFL fonts and SVGs; generated parser dependencies are omitted from source preparation and recreated by `scripts/`.
- `windows/`: native WinForms/WebView2 host and original icon.
- `tests/`: deterministic tests, synthetic parser fixtures and isolated native QA harness (not production runtime).
- `DESIGN.md`, `PRODUCT.md`: interaction and evidence principles.
- `CONTRIBUTING.md`, `SECURITY.md`, `ROADMAP.md`: contribution and responsible reporting process.
- `THIRD-PARTY-NOTICES.md`: dependency provenance and separate terms.

## Licence and distribution

Original ProofPass code and its associated software documentation are licensed under [MIT](LICENSE), copyright (c) 2026 Anthony Douglas. See [LICENCE-DECISION.md](LICENCE-DECISION.md) for scope: original branding artwork and separate non-code assets are not granted under MIT; third-party files retain their own terms (see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)). Public repository publication and a distributable Windows binary release remain separate approval gates.
