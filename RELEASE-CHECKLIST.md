# Release checklist (publication not yet approved)

- [x] Owner selected MIT for original ProofPass code, copyright (c) 2026 Anthony Douglas.
- [ ] Confirm any employment/project permissions, artwork/name/icon rights and separate permission for public release.
- [ ] Re-run secret/private-data audit of the exact source tree; no real documents, accounts, tokens, previous history, remote URLs requiring access, generated dependency files or build artefacts.
- [ ] Verify version-pinned upstream asset SHA-512 and exact file hashes, local OFL font notices, and compatible third-party terms. Resolve Liberation GPLv2 font corresponding-source and other compiled WASM obligations before public vendor/binary distribution; current source-prep omits generated vendor assets.
- [ ] `python scripts/prepare-vendor.py`, `--verify-only`; `node --test tests/*.test.mjs`; synthetic browser parser smoke; manual mobile/keyboard/contrast review.
- [ ] Rebuild and independently test native wrapper with verified signed Microsoft SDK and runtime on Windows, including actual user Save/Open/close and cancellation. Do not bypass unsigned-app warnings. A public binary release needs approved signing and release process.
- [ ] Set up maintainership, private vulnerability reporting, contribution policy, and CI with pinned actions and least privilege; publish useful initial issues, not fake activity.
- [ ] Separately approve visibility and publication; this source preparation makes no external issue, upload or public release. The application MIT licence is documented in LICENSE and LICENCE-DECISION.md.
