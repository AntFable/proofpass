# Source and binary release checklist

- [x] Owner selected MIT for original ProofPass code, copyright (c) 2026 Anthony Douglas.
- [x] Owner approved public source release; separate original artwork and third-party rights remain excluded from MIT.
- [x] Targeted secret/private-data audit of source and fixtures; no real documents, credentials, generated dependency files or executable.
- [ ] Verify version-pinned upstream asset SHA-512 and exact file hashes, local OFL font notices, and compatible third-party terms. Resolve Liberation GPLv2 font corresponding-source and other compiled WASM obligations before public vendor/binary distribution; current source-prep omits generated vendor assets.
- [ ] `python scripts/prepare-vendor.py`, `--verify-only`; `node --test tests/*.test.mjs`; synthetic browser parser smoke; manual mobile/keyboard/contrast review.
- [ ] Rebuild and independently test native wrapper with verified signed Microsoft SDK and runtime on Windows, including actual user Save/Open/close and cancellation. Do not bypass unsigned-app warnings. A public binary release needs approved signing and release process.
- [ ] Set up maintainership, private vulnerability reporting, contribution policy, and CI with pinned actions and least privilege; publish useful initial issues, not fake activity.
- [x] Owner approved public visibility of this source repository. MIT scope is documented in LICENSE and LICENCE-DECISION.md; no binary release is included.
