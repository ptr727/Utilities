# Utilities

Some useful and not so useful C# .NET utility classes.

## Release History

- v4.3:
  - Changed `Download.GetContentInfoAsync()`, `DownloadFileAsync()`, and `DownloadStringAsync()` to throw `OperationCanceledException` when the caller's token is cancelled, a breaking behavior change. They previously logged the cancellation at error level and returned failure. A request that times out in the `HttpClient` while the caller's token is not cancelled is still logged and returned as failure. The synchronous methods are unchanged. Callers that treated a `false` result as the cancellation signal must catch the exception instead.
  - Changed the asynchronous `FileEx` methods that take a token (`DeleteFileAsync()`, `DeleteDirectoryAsync()`, `DeleteInsideDirectoryAsync()`, `RenameFileAsync()`, `RenameFolderAsync()`, `WaitFileReadableAsync()`, and `CreateRandomFilledFileAsync()`) to throw `OperationCanceledException` on every cancellation. This is a breaking behavior change, and it ships in the 4.3 releases after 4.3.2. The change covers the caller's token and `FileEx.Options.Cancel`, seen before the call, during a retry delay, or inside the call. Previously most cancellations returned `false`, and a caller's token cancelled during a retry delay threw. Some calls ignored a cancellation and returned `true`. Examples are a call with `FileEx.Options.TestNoModify` set, and `CreateRandomFilledFileAsync()` with only `FileEx.Options.Cancel` cancelled. Ordinary I/O failure still returns `false`. The synchronous methods are unchanged. Callers that can cancel must catch the exception, rather than treat a `false` result as the cancellation signal.
  - Fixed `FileEx.DeleteInsideDirectory()`, `DeleteInsideDirectoryAsync()`, and `DeleteEmptyDirectories()` to log the error and return `false` when a directory cannot be listed. They previously threw the I/O exception. The recursive `DeleteDirectory()` and `DeleteDirectoryAsync()` overloads gain the same fix. `DeleteEmptyDirectories()` now also returns `false` for a directory that does not exist. `RenameFolder()` and `RenameFolderAsync()` now wait and retry before returning `false` when an existing destination cannot be listed. A destination that cannot be deleted already behaved that way. For an unlistable one, they previously returned `false` at once. This ships in the 4.3 releases after 4.3.4.
- v4.2:
  - Added a .NET 11.0 build of the package beside the .NET 10.0 one, and the package now carries one assembly per target framework. A .NET 11 consumer gets the build compiled as C# 15 against the .NET 11 libraries and analyzers. A .NET 10 consumer keeps the C# 14 build it had, and the public API is the same on both.
  - Moved the build to the .NET 11 SDK. The tests now run once per target framework, so each packaged assembly is exercised on its own runtime.
- v4.1:
  - Fixed `Download.DownloadFile()` and `DownloadFileAsync()` corrupting the destination file: both opened it with `File.OpenWrite()`, which does not truncate, so a download over a longer existing file left that file's trailing bytes after the downloaded content and reported success. Both now truncate the destination explicitly and rewrite it in place, which keeps its permissions, ownership, and any links to it. The truncation happens once the response headers are accepted rather than once the body has arrived, so a download that fails partway now leaves a short file where it previously left the original bytes behind the new ones.
  - Moved the NuGet.org push out of the shared release task and into this repository's own publisher, restoring publishing. Trusted publishing validates the OIDC token's `job_workflow_ref` claim against the repository owning the package, and a push made from a workflow another repository hosts is rejected at the token exchange, which is what failed the first release attempt after the release chain was adopted.
  - Added `StringHistory.SetLimits()`, which applies both limits in one re-partition. Assigning `MaxFirstLines` and `MaxLastLines` one after the other re-partitions twice, so the first assignment measures against the other limit's previous value and can discard lines the final pair would have retained. Which order avoids that, where either does, depends on the values and on what is stored, so no fixed ordering is safe.
  - Tightened the `StringHistory` limit contract: `MaxFirstLines` and `MaxLastLines` now document zero as retaining no lines on that side rather than as no limit (both at zero remains the unrestricted mode), reject a negative value with `ArgumentOutOfRangeException` at the constructor, at the property and in `SetLimits()` rather than at a later `AppendLine()`, and re-partition the lines already stored when assigned, so a limit set after appending is honored instead of ignored. `AppendLine()` changed with them: what is retained is now always a prefix of the appended lines followed by a suffix of them, so once a line has been discarded the head is trimmed but never refilled, and a later, larger `MaxFirstLines` raises the ceiling without adopting retained tail lines as first lines.
- v4.0:
  - Added `HttpClientFactory`, a reusable resilient HTTP client factory built on `Microsoft.Extensions.Http.Resilience` (Polly) with retry, circuit breaker, and connection pooling, tunable through the new `HttpClientOptions`. It exposes a shared singleton client, caller-owned clients, and the resilience handler for callers that build their own client with a custom base address or headers.
  - Added `AssemblyInfo`, an AOT-safe assembly and application identity helper whose `For<T>()` substitutes for `Assembly.GetExecutingAssembly()` (unreliable under Native AOT), and which supplies the consuming application name, version, and a default User-Agent.
  - Reworked `Download` to build its `HttpClient` through `HttpClientFactory`, so downloads now flow through the shared retry and circuit-breaker pipeline. The `TimeoutSeconds` property and all method signatures are unchanged.
  - Changed public members that exposed `List<T>` to safe collection types (a breaking API change): `FileEx.EnumerateDirectories()` / `EnumerateDirectory()` now return `Collection<T>` out parameters and accept `IEnumerable<string>`, and `StringHistory.StringList` is now a `ReadOnlyCollection<string>`.
  - Gated the library's reference AOT verification behind an explicit `PublishAot` opt-in, and turned the `Sandbox` project into a Native AOT smoke test (published and run as AOT) that proves the resilience pipeline and assembly-identity resolution work under Native AOT.
  - Renamed the NuGet package and root namespace from `InsaneGenius.Utilities` to `ptr727.Utilities`, a breaking change. Consumers must update their package reference and change `using InsaneGenius.Utilities;` directives to `using ptr727.Utilities;`. The assembly is now named `Utilities`.
  - Replaced the Serilog-coupled logging model with the backend-agnostic `Microsoft.Extensions.Logging` abstraction.
  - Removed the global Serilog `LogOptions.Logger` property (a breaking API change) in favor of a thread-safe, injectable `ILoggerFactory` configured via `LogOptions.SetFactory(...)` / `TrySetFactory(...)`. The library now depends only on `Microsoft.Extensions.Logging.Abstractions`.
  - Reworked `FileEx` and `Download` to resolve per-class cached loggers through `LogOptions.CreateLogger(...)` and to emit source-generated `[LoggerMessage]` messages, keeping the build clean under `AnalysisMode=All` and `TreatWarningsAsErrors`.
  - Moved the `LogAndHandle()` / `LogAndPropagate()` helpers onto `Microsoft.Extensions.Logging.ILogger` as internal extensions (exposed to tests via `InternalsVisibleTo`).
  - Renamed the public `Extensions` class to `CompressExtensions` (a breaking API change for direct references, though instance-style extension calls such as `value.Compress()` are unaffected), resolving the naming clash with the `Microsoft.Extensions` namespace.
  - Updated the `Sandbox` example to configure a Serilog console logger and inject it through a `SerilogLoggerFactory`.
  - Dropped the library's Serilog dependency and its `IL3058` AOT warning suppression.
- v3.6:
  - Reworked the CI/CD pipeline to the branch-scoped self-publishing model: `main` publishes stable releases and `develop` publishes prereleases, each branch publishing itself when a shipped input changes.
  - Switched NuGet publishing to keyless OIDC trusted publishing, removing the `NUGET_API_KEY` secret.
  - Added `WORKFLOW.md`, the canonical CI/CD specification, and `repo-config/`, the rulesets and repository settings as code.
  - Bundled the build output and NuGet packages into a `Utilities.7z` asset on each GitHub release.
- v3.5:
  - Re-synced the repository structure and agent documentation: added this `HISTORY.md` and a `CODESTYLE.md` .NET style guide, narrowed `.github/copilot-instructions.md` to the Copilot review runbook, and refreshed `AGENTS.md` conventions.
  - Corrected the versioning policy to bump `version.json` only for functional changes.
  - Swapped the recommended Todo VS Code add-on from Todo Tree to Better Todo Tree.
- v3.4:
  - .NET 10 and AOT support.
  - Removed `ProcessEx` process wrapper classes, use [CliWrap](https://github.com/Tyrrrz/CliWrap) instead.
  - Code cleanup with help from Copilot.
- v3.3:
  - Language tags split out into a separate dedicated library.
- v3.2 and earlier:
  - Utility classes for downloads, file and directory operations with retry logic, string compression, byte-size formatting, console helpers, and command-line parsing.
