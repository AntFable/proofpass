# Security and privacy policy (proposed)

ProofPass is private release preparation, not a production security guarantee. No public reporting channel is currently enabled. Retain findings locally and report to the owner directly until one is approved. When a public GitHub repository is authorised, enable private vulnerability reporting and link that verified channel here; do not use public issues for vulnerabilities or private records.

## Supported scope and boundaries

The reviewed reference version is 1.0.0. Application data is held in memory unless the user explicitly saves/export; outputs are unencrypted and may contain sensitive texts. Native wrapper intentionally blocks nonlocal requests, navigation, host objects, WebView messages and permissions; the local web build uses strict CSP. OS/runtime/browser traces are outside the application's privacy guarantee.

Report unsafe input execution (PDF/DOCX/text), unexpected network access, file-path traversal, quote/number false positives that could mislead, leakage in exports, stale verdict errors, denial of service/file limits, and dependencies with relevant security advisories. Use only synthetic reproductions: version/commit, OS/browser/runtime, steps, expected/actual, minimum harmless proof. Never submit confidential evidence, filenames, access tokens or live records. Do not test against other people's systems or data.

Recommended maintenance targets after publication: acknowledge security reports within seven days when possible; prioritise reproducible high-impact issues, share a fix or current status, and coordinate disclosure with affected maintainers. These are proposed service levels, not established commitments.

Before publishing a patch, validate no runtime network, file cap, hostile input, stale judgement and export tests. No remote service or analytics should be added silently. Distribute signed binaries only after an approved signing process; clearly label compilation and verification status.
