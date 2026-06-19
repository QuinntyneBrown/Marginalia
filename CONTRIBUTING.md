# Contributing to Marginalia

Thanks for taking the time to contribute! This document explains how to get set up and the
conventions the project follows.

## Code of Conduct

This project is governed by the [Contributor Covenant](CODE_OF_CONDUCT.md). By
participating, you are expected to uphold it.

## Getting started

You will need the [.NET 10 SDK](https://dotnet.microsoft.com/download) (the exact band is
pinned in [`global.json`](global.json)).

```bash
git clone https://github.com/quinntyne/Marginalia.git
cd Marginalia
dotnet build
dotnet test
```

Run the tool against a target without installing it:

```bash
dotnet run --project src/Marginalia -- ./some/path --no-open
```

## Project layout

```
src/Marginalia        The CLI and library
tests/Marginalia.Tests Unit tests (xUnit)
```

The code follows a small, focused design: each responsibility lives behind an interface
(`ISourceFileLocator`, `ITypeExtractor`, `IMarkdownRenderer`, `IReportWriter`,
`IClipboardService`, `IEditorLauncher`) and `ScanService` orchestrates them. New behaviour
should slot in as a new collaborator rather than swelling an existing one.

## Coding standards

- Formatting and analysis are enforced by [`.editorconfig`](.editorconfig) and the .NET
  analyzers. `dotnet build` should be **warning-free**.
- Prefer clear, dependency-injected services over static helpers.
- Keep the generated Markdown free of any tool-specific markers.
- Public APIs carry XML documentation.

## Tests

- Every behavioural change needs a test. The pure components (locator, extractor, renderer)
  are fully unit-testable without touching the clipboard or editor.
- Run the full suite with `dotnet test` before opening a pull request.

## Commit messages & pull requests

- Write commit messages in the imperative mood ("Add record struct support").
- Keep pull requests focused and describe the motivation, not just the change.
- Make sure CI is green. Update [`CHANGELOG.md`](CHANGELOG.md) under **Unreleased** when your
  change is user-visible.

## Reporting bugs & requesting features

Open an issue with a clear title, what you expected, what happened, and a minimal repro
where possible.
