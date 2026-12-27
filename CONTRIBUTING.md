# Contribution guide

ProofPass welcomes small, evidence-led contributions to the original MIT-licensed application code:

1. Start small: reproduce using the fictional example or create a synthetic draft/source pair. Never include personal information, work records, credentials, live case files, private filenames or screenshots of real evidence.
2. Run `python3 scripts/prepare-vendor.py`, `node --test tests/*.test.mjs` and the localhost browser fixture test; record exact browser/OS, expected/observed behaviour and what you could not check. Do not commit hydrated dependencies or generated outputs.
3. Add a focused regression test before changing the matching or parser code. Use the existing test runner and no runtime packages or AI APIs without a separately reviewed product decision.
4. Changes should retain source context, source provenance and precise human-verdict semantics. Never turn an exact match into an automatic judgement of truth. Avoid changing a previously reviewed judgement without explicit stale markers requiring reconfirmation.
5. UI changes must support keyboard navigation, visible focus, meaningful labels, 320px mobile width, contrast, and reduced motion. Include synthetic before/after images if useful; no external fonts or trackers.
6. Submit narrow changes and note limitations. Provide enough evidence for a reviewer to independently verify the regression and review local-data handling. Disclose material AI assistance and describe the checks you performed. Security issues follow SECURITY.md, not public issues.

## Useful first contributions

See ROADMAP.md. The best initial work targets evidence correctness, hostile parsing, reproducible fixtures, accessibility, and signed/reproducible builds instead of adding broad AI features. Contribute only material you are entitled to license under the project’s MIT terms. Identify third-party material and its terms explicitly; do not include assets without permission. Please discuss large changes through an issue before implementing them; small, tested corrections are welcome.
