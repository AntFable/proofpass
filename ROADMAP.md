# Contribution priorities

The initial aim is a genuinely useful evidence workbench for public-interest, education and professional reviewers, not feature volume. All examples and fixtures must be fictional.

| Priority | Contribution | Acceptance evidence |
|---|---|---|
| P0 | Adversarial numeric and negation cases | False exact matches stay ambiguous; preserve nearby-unit distinctions and duplicate numeric contexts. Add deterministic tests. |
| P0 | Hostile parser regression corpus | Small synthetic damaged PDFs/DOCX, bounded resources, clear errors; no external URLs or state replacement. Document test coverage. |
| P0 | Accessible keyboard review | Logical focus after pane changes, controls readable at 320px and zoom, text labels plus colour; independently check screen reader landmarks. |
| P1 | Location accuracy | Improve source context extraction conservatively; retain true PDF page/DOCX paragraph labels and explicit limitations; never invent sources. |
| P1 | Export and reopening | Better stale-verdict guidance, audit provenance and bounded schema validation. Demonstrate roundtrip with synthetic data and no leakage. |
| P1 | Build and dependency integrity | Reproduce native source package in a clean Windows environment, versioned asset provenance, full dependency notices, signed binary release only after approval. |
| P2 | Cross-platform usability | Evaluate native options and offline export with explicit data boundaries; avoid adding a cloud storage dependency. |

First public release gate: MIT is selected for original code; confirm remaining ownership and asset rights; check third-party obligations; make clean tree public only after explicit approval; enable private vulnerability reporting and maintainership. Publish transparent issue descriptions, not artificial contribution activity or generated engagement. Accept meaningful external improvements rather than manufacturing commit volume.
