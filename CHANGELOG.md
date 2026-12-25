# Changelog

All notable changes to this project are documented in this file. The format
follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and this
project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Changed
- Target framework moved from `net10.0` to `net11.0`; `global.json` now pins
  the .NET SDK 11.0.100 feature band.

### Security
- Bumped `Microsoft.SourceLink.GitHub` from 8.0.0 to 11.0.101 so that the
  transitive `Microsoft.Build.Tasks.Git` 8.0.0 advisory (GHSA-23fw-v26w-5fgq,
  NU1902) no longer fails restore for projects referencing this one.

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
