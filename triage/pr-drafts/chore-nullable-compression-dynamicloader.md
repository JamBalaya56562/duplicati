Title: Enable nullable in the Compression and DynamicLoader libraries

Part of #5166

Enables nullable reference types in two more libraries, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers:

- `Duplicati.Library.Compression`: `FileArchiveDirectory` clears its folder on `Dispose`, so the folder is nullable and read through a property that throws `ObjectDisposedException` after that.
- `Duplicati.Library.DynamicLoader`: the loaders already return null for a url, key or file extension that no module supports, and the return types now say so. The options dictionaries are `Dictionary<string, string?>`, the type `BackendFactory.Register` already takes. `GetActualException` keeps the `TargetInvocationException` when it has no inner exception, instead of returning null.

Three places wrapped that null and dereferenced it later, which gave "Object reference not set to an instance of an object". They now throw `Backend not supported: <url>` (help id `BackendNotSupported`, the text `UnfreezeHandler` already uses):

- the destination test and list endpoints (`SharedRemoteOperation.GetBackendAsync` and the source and restore destination providers),
- the backend pool in `BackendManager.Handler`.

A new test, `DestinationTestReportsAnUnsupportedSchemeV2_Async`, posts `nosuchbackend://folder` to `/api/v2/destination/test`. It fails before this change (status `error`, "Object reference not set to an instance of an object") and passes after it.

Both projects build with no warnings, and the solution builds with no new warnings. The tests that reach these classes pass locally (176 in 19 classes, among them `BackendLoaderSchemeTests`, `ParityLoaderTests`, `CompressionTests`, `TarZstdCompressionTests`, `CentralDirectoryZipReaderTests`, `SourceProviderOptionValidationTests`, `RemoteFilenameSuffixTests` and `ToolTests`, plus 50 for the backend manager and encryption).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
