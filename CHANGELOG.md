# Changelog

All notable changes to **StangaNetLib.Money** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]


## [2.0.0] - 2026-12-18

### Removed
- **Breaking:** drop the `net8.0` and `net9.0` target frameworks — .NET 8 and .NET 9 reached end of support on 2026-11-10. Projects on .NET 8/9 can keep using 1.0.0; the 1.x line is deprecated and receives no further updates.

### Changed
- Target `net10.0` and `net11.0`; build with .NET SDK 11. No public API changes.
- Update dependencies: `StangaNetLib.Core` 1.0.1 → 2.0.0.
- Update test dependencies.

## [1.0.0] - 2026-10-23

### Added
- Initial release: `Money` value object with EUR-first minor-unit arithmetic, allocate/split, parse/format (IT), and structural equality.

[Unreleased]: https://github.com/StangaNet/StangaNetLib.Money/compare/v2.0.0...HEAD
[2.0.0]: https://github.com/StangaNet/StangaNetLib.Money/compare/v1.0.0...v2.0.0
[1.0.0]: https://github.com/StangaNet/StangaNetLib.Money/releases/tag/v1.0.0
