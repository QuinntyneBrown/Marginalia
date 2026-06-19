# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2026-06-19

### Added

- Initial release.
- Scan a directory (or a file, whose containing folder is scanned) and produce a Markdown
  inventory of every type (class, interface, enum, struct, record, record struct, delegate)
  with an empty Notes column.
- Roslyn-based extraction that handles nested types, generics, and file-scoped, block, and
  nested namespaces.
- Output is copied to the clipboard and opened in VS Code automatically; both can be
  disabled with `--no-clipboard` and `--no-open`.
- Title derived from the solution, project, or folder name, overridable with `--title`.
- Configurable directory and generated-file exclusions via the options pattern.

[Unreleased]: https://github.com/quinntyne/Marginalia/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/quinntyne/Marginalia/releases/tag/v0.1.0
