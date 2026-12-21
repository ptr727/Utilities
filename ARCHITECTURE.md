# Architecture

How the **Utilities** library is laid out and what its public surface promises. [`AGENTS.md`](./AGENTS.md) is the agent entry point, [`GOVERNANCE.md`](./GOVERNANCE.md) holds the cross-cutting rules, [`CODESTYLE.md`](./CODESTYLE.md) the code style, and [`OPERATIONS.md`](./OPERATIONS.md) how the repo is run.

The library is published as the NuGet package `ptr727.Utilities` and consumed directly from `main`, so every public type and member is a released contract. A change to one is a change to what consumers already depend on, and the conventions below are what a consumer is entitled to assume.

## Projects

- **`Utilities`** ([`Utilities/Utilities.csproj`](./Utilities/Utilities.csproj)): the library, and the only packable project. It targets .NET 10.0 and .NET 11.0, and the package carries one assembly per target framework. Its source is the publisher's shipped input, so a change here republishes the package.
- **`Sandbox`** ([`Sandbox/Sandbox.csproj`](./Sandbox/Sandbox.csproj)): a console app for experimentation, on .NET 11.0. Never packaged or published, and never referenced by the library.
- **`UtilitiesTests`** ([`UtilitiesTests/UtilitiesTests.csproj`](./UtilitiesTests/UtilitiesTests.csproj)): the xUnit v3 suite, asserting through AwesomeAssertions and running on native Microsoft.Testing.Platform. It runs once per library target framework, so each packaged assembly is tested on its own runtime.

Shared MSBuild configuration lives in `Directory.Build.props` and every package version in `Directory.Packages.props`, both at the solution root. A `.csproj` carries a property only where it is project-specific or overrides the shared default, and a `PackageReference` carries no `Version` attribute.

## Public API Conventions

These are behavioral contracts rather than formatting rules, which is why they live here and not in [`CODESTYLE.md`](./CODESTYLE.md). A new public member follows them, and an existing one changes only as a deliberate, recorded break.

- **I/O methods return `bool`** for success or failure, and hand back any additional result through an `out` parameter. They do not signal ordinary I/O failure by throwing. The async `Download` methods throw `OperationCanceledException` when the caller's token is cancelled, as do the async `FileEx` methods that take a token. The `FileEx` methods also honor `FileEx.Options.Cancel`. Cancellation is not an I/O failure. A request timeout still returns failure.
- **Async methods carry the `Async` suffix** and take an optional `CancellationToken cancellationToken = default`, passed through to the underlying call rather than ignored. An async overload returning several values returns a tuple, since `out` parameters are unavailable there.
- **`Download`** reuses a thread-safe `Lazy<HttpClient>`. `GetContentInfo()` reads with `HttpCompletionOption.ResponseHeadersRead`, so asking for a size never fetches the body, while `DownloadString()` buffers the whole response and a large body belongs in `DownloadFile()` instead. A download to a file truncates and rewrites the destination in place, so its permissions, ownership, and any links to it survive. The destination is truncated once the response headers are accepted rather than once the body has arrived, so a request that fails before that leaves it untouched, while one that fails partway through the body leaves a short file.
- **`FileEx`** wraps its I/O in retry logic configured through the static `FileEx.Options`, a `FileExOptions`, and honors cancellation from both `FileEx.Options.Cancel` and the method's own token parameter.
- **`StringCompression`** uses Deflate and takes a configurable compression level. It works in strings rather than streams, so a caller hands it no stream to own.
- **`StringHistory`** retains at most `MaxFirstLines` from the head and `MaxLastLines` from the tail. Zero on a single side retains no lines on that side, and zero on both is the one unrestricted mode. Either limit rejects a negative value, as does `SetLimits()`, and assigning one re-partitions the lines already stored, so the history never holds more than the limits then in force allow, except that an assignment leaving both limits at zero enters the unrestricted mode and discards nothing. Re-partitioning only discards: once a line has been dropped the head is closed, so a later, larger `MaxFirstLines` never promotes a retained tail line into it. `SetLimits()` applies both limits in one re-partition, which assigning the two properties in turn cannot do.
- **`CompressExtensions`** uses the C# `extension` block form inside a static class for its string helpers, and the internal `LogExtensions` does the same for the logger helpers.
- **Logging is a seam, never a dependency.** The library depends on `Microsoft.Extensions.Logging.Abstractions` and takes an `ILoggerFactory` through `LogOptions`. It references no logging framework or sink, so a consumer chooses its own. `Serilog` appears only in `Sandbox` and the tests, where an application legitimately picks one.
