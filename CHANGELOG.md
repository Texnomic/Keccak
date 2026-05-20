# Changelog

All notable changes to this project are documented in this file. The format
follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and this
project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.0.0] - 2026-05-20

### Added
- Initial public release.
- `Keccak` static helpers (`Hash224` / `Hash256` / `Hash384` / `Hash512`, plus
  size-parameterised `Hash` / `HashTo`).
- Incremental `KeccakHasher` ref struct with allocation-free `Update` /
  `Finish` over Span APIs.
- Allocation-free `KeccakF1600` permutation with 24 unrolled rounds.
- KAT-verified across the empty input, `"abc"`, and the 1-million-`a`
  long-message vector for all four digest sizes, plus incremental-vs-one-shot
  equivalence.

[Unreleased]: https://github.com/texnomic/Keccak/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/texnomic/Keccak/releases/tag/v1.0.0
