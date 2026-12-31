# Utilities <!-- omit from toc -->

Some useful and not so useful C# .NET utility classes.

## Build and Distribution <!-- omit from toc -->

- **Source Code**: [GitHub][github-link] for source, issues, and CI/CD pipelines.
- **Versioned Releases**: [GitHub Releases][releases-link] for version-tagged source archives and build artifacts.
- **NuGet Packages**: [NuGet Packages][nuget-link] for the published `ptr727.Utilities` library.

### Build Status <!-- omit from toc -->

[![Release Status][releasebuildstatus-shield]][actions-link]\
[![Last Commit][lastcommit-shield]][commits-link]\
[![Coverage][coverage-shield]][coverage-link]

### Releases <!-- omit from toc -->

A release is published when an automated dependency or code-generation update to a shipped input reaches `main`, or on demand. A human merge publishes nothing.

[![GitHub Release][releaseversion-shield]][releases-link]\
[![GitHub Pre-Release][prereleaseversion-shield]][releases-link]\
[![NuGet Release][nugetreleaseversion-shield]][nuget-link]

### Release Notes <!-- omit from toc -->

**Version: 4.3**:

- **Breaking**: The asynchronous `Download` methods throw `OperationCanceledException` when the caller's token is cancelled, instead of returning failure.
- **Breaking**: The asynchronous `FileEx` methods that take a token throw `OperationCanceledException` on every cancellation, instead of returning failure (after 4.3.2).

See [Release History][history] for complete release notes and older versions.

## Table of Contents <!-- omit from toc -->

- [Installation](#installation)
- [Questions or Issues](#questions-or-issues)
- [Contributing](#contributing)
- [3rd Party Tools](#3rd-party-tools)
- [License](#license)

## Installation

```shell
# Add the package to your project
dotnet add package ptr727.Utilities
```

```csharp
// Include the namespace
using ptr727.Utilities;
```

## Questions or Issues

- Report a bug on [GitHub Issues][issues-link]. This repository takes bug reports only.
- See [`CONTRIBUTING.md`][contributing] for what a report needs.

## Contributing

- **Who contributes**:
  - Only a collaborator, or one of the repository's own bots, opens a pull request, per [`CONTRIBUTING.md`][contributing].
- **Branching workflow**:
  - The repo uses a two-branch model with ruleset-enforced merge methods.
  - Feature branch -> `develop` via **squash merge** (develop is kept linear).
  - `develop` -> `main` via **merge commit** (preserves develop's commit list on main as the second parent of each release commit).
  - Dependabot targets `main` and `develop` in parallel via separate PRs.
  - See [`WORKFLOW.md`][workflow] for complete details.
- **Code style**:
  - See [`CODESTYLE.md`][codestyle] and [`.editorconfig`][editorconfig] for C# code style rules.
- **Local verification**:
  - See [`OPERATIONS.md`][operations] for the clean-compile, test, and lint commands.
- **Library design**:
  - See [`ARCHITECTURE.md`][architecture] for the project layout and the public-API contracts.

## 3rd Party Tools

The third-party tools, libraries, and actions this project depends on.

- [actionlint][actionlint-link]: GitHub Actions workflow linter.
- [AwesomeAssertions][awesomeassertions-link]: Assertion library for .NET tests.
- [Codecov][codecov-link]: Coverage reporting service.
- [CodeRabbit][coderabbit-link]: AI code review service.
- [CSharpier][csharpier-link]: C# code formatter.
- [cspell][cspell-link]: Spell checker.
- [Docker][docker-link]: Container build and runtime platform.
- [editorconfig-checker][editorconfig-checker-link]: Line-ending and whitespace linter.
- [GitHub Actions][github-actions-link]: CI and automation runner.
- [GitHub CLI][github-cli-link]: Command-line client for GitHub.
- [GitHub Copilot][copilot-link]: AI coding assistant and code reviewer.
- [GitHub Dependabot][dependabot-link]: Dependency update bot.
- [Husky.Net][husky-link]: Git hook manager for .NET.
- [markdownlint-cli2][markdownlint-link]: Markdown linter.
- [Microsoft.Extensions.Http.Resilience][resilience-link]: Resilience pipeline for HttpClient.
- [Microsoft.Extensions.Logging.Abstractions][logging-abstractions-link]: Logging abstractions for .NET.
- [Microsoft.Testing.Platform][testing-platform-link]: Test runner and extension host for .NET.
- [Nerdbank.GitVersioning][nbgv-link]: Version computation from git height.
- [NuGet Login][nuget-login-link]: GitHub action that exchanges an OIDC token for a short-lived NuGet API key.
- [Paths Filter][paths-filter-link]: GitHub action that filters jobs by changed paths.
- [Polly][polly-link]: Resilience and transient-fault-handling library for .NET.
- [Qodo][qodo-link]: AI code review service.
- [Serilog][serilog-link]: Structured logging library for .NET.
- [ShellCheck][shellcheck-link]: Shell script linter.
- [shfmt][shfmt-link]: Shell script formatter.
- [uv][uv-link]: Python package and project manager.
- [xUnit.Net][xunit-link]: Test framework for .NET.

## License

Licensed under the [MIT License][license]\
![GitHub License][license-shield]

<!-- Shields -->

[coverage-shield]: https://img.shields.io/codecov/c/github/ptr727/Utilities?logo=codecov&label=Coverage
[lastcommit-shield]: https://img.shields.io/github/last-commit/ptr727/Utilities?logo=github&label=Last%20Commit
[license-shield]: https://img.shields.io/github/license/ptr727/Utilities?label=License
[nugetreleaseversion-shield]: https://img.shields.io/nuget/v/ptr727.Utilities?logo=nuget&label=NuGet%20Release
[prereleaseversion-shield]: https://img.shields.io/github/v/release/ptr727/Utilities?include_prereleases&filter=*-g*&label=GitHub%20Pre-Release&logo=github
[releasebuildstatus-shield]: https://img.shields.io/github/actions/workflow/status/ptr727/Utilities/publish-release.yml?logo=github&label=Releases%20Build
[releaseversion-shield]: https://img.shields.io/github/v/release/ptr727/Utilities?logo=github&label=GitHub%20Release

<!-- Distribution -->

[actions-link]: https://github.com/ptr727/Utilities/actions
[commits-link]: https://github.com/ptr727/Utilities/commits/main
[github-link]: https://github.com/ptr727/Utilities
[issues-link]: https://github.com/ptr727/Utilities/issues
[nuget-link]: https://www.nuget.org/packages/ptr727.Utilities/
[releases-link]: https://github.com/ptr727/Utilities/releases

<!-- Repo -->

[architecture]: ./ARCHITECTURE.md
[codestyle]: ./CODESTYLE.md
[contributing]: ./CONTRIBUTING.md
[editorconfig]: ./.editorconfig
[history]: ./HISTORY.md
[license]: ./LICENSE
[operations]: ./OPERATIONS.md
[workflow]: ./WORKFLOW.md

<!-- External -->

[actionlint-link]: https://github.com/rhysd/actionlint
[awesomeassertions-link]: https://awesomeassertions.org/
[codecov-link]: https://about.codecov.io/
[coderabbit-link]: https://www.coderabbit.ai/
[copilot-link]: https://github.com/features/copilot
[coverage-link]: https://app.codecov.io/gh/ptr727/Utilities
[csharpier-link]: https://csharpier.com/
[cspell-link]: https://cspell.org
[dependabot-link]: https://github.com/dependabot
[docker-link]: https://www.docker.com/
[editorconfig-checker-link]: https://github.com/editorconfig-checker/editorconfig-checker
[github-actions-link]: https://github.com/actions
[github-cli-link]: https://cli.github.com/
[husky-link]: https://alirezanet.github.io/Husky.Net/
[logging-abstractions-link]: https://learn.microsoft.com/dotnet/core/extensions/logging
[markdownlint-link]: https://github.com/DavidAnson/markdownlint-cli2
[nbgv-link]: https://github.com/dotnet/Nerdbank.GitVersioning
[nuget-login-link]: https://github.com/NuGet/login
[paths-filter-link]: https://github.com/dorny/paths-filter
[polly-link]: https://www.pollydocs.org/
[qodo-link]: https://www.qodo.ai/
[resilience-link]: https://learn.microsoft.com/dotnet/core/resilience/http-resilience
[serilog-link]: https://serilog.net/
[shellcheck-link]: https://www.shellcheck.net/
[shfmt-link]: https://github.com/mvdan/sh
[testing-platform-link]: https://learn.microsoft.com/dotnet/core/testing/microsoft-testing-platform-intro
[uv-link]: https://docs.astral.sh/uv/
[xunit-link]: https://xunit.net/
