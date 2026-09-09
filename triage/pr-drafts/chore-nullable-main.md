Title: Enable nullable in the Main library

Part of #5166

Enables nullable reference types in `Duplicati.Library.Main`, the library that was split off from the `Utility` pull request because it had more than 800 warnings on its own. The second commit removes the 110 per-file `#nullable enable` lines that the project setting now covers.

The values that can be missing are marked as such:
- `VolumeBase.ParseFilename` and `Parse` return `IParsedVolume?`, as a name that is not a Duplicati volume gives `null`. Where the name is known to be a volume (a listed or registered volume, or a name a writer made), `!` is used with a comment.
- The hashes of `IFileEntry`, `RemoteVolume` and `IIndexBlockVolume`, and the fields of the manifest, are nullable, as the readers and the database leave them out when they are not stored.
- `IMetahash.Values` and `Utility.WrapMetadata` take `Dictionary<string, string?>`, as `ISourceProviderEntry.GetMinorMetadata` already returns.
- `IMessageSink.BackendEvent` and the IPC callback take a nullable path, as `BasicResults` already sends one.
- `ListChangesAsync` takes nullable versions, as the handler already uses `1` and `0` for a missing one.
- The `Controller` constructor takes a nullable message sink, as the tests and other callers pass `null`. A missing sink is now an empty `MultiMessageSink`, so appending a sink and `TestFilterAsync` work without one (the latter dereferenced the sink).

The callers outside `Main` follow the annotations: the `BackendEvent` implementations of `RestAPI`, `AutoTune` and the tests take a nullable path, `UsnJournalService` takes a nullable filter (it already used `?.`), and `AnalyzeSizes` passes the options as `Dictionary<string, string?>`. In the tests, the option dictionaries given to `Controller` are `Dictionary<string, string?>`, the type `Options` already took, which is most of the 109 test files in the diff; the options a test reads back after setting them use `!`.

The fields set after construction (by `Reset`, `RunAsync` or when an entry is created) and the fields cleared on dispose use `null!` with a comment. Where a value is known, `!` is used with a comment that says why.

The annotations showed these changes in behaviour, all on input that should not occur:
- A volume or manifest whose JSON is `null` throws `InvalidDataException` or `InvalidManifestException` instead of a `NullReferenceException` later.
- A database row with a `NULL` volume name or path throws `Unexpected null value for ...`, as the other reads in `LocalDatabase` already do.
- `IndexVolumeWriter.AddBlock` before `StartVolume` throws `InvalidOperationException` instead of a `NullReferenceException`.
- `RenameFileAfterErrorAsync` with a name that is not a volume throws `InvalidOperationException` instead of a `NullReferenceException`.
- `Process.Start` returning no process in `ProcessController` throws `InvalidOperationException`.
- `ListAffectedAsync` with a `null` list now lists nothing, where it threw an `ArgumentNullException` from `Cast`.

`BackupDatabase.UpdateIndexVolumeAsync` is removed: it has no callers, and it returned early when given an index volume and dereferenced `null` otherwise.

The solution builds with no new warnings (only the existing CA1416 in `RcloneArgumentInjectionTests`). The tests that reach these changes pass locally (202 in 17 classes, among them `RepairHandlerTests`, `ChangeTrackingSourceProviderTests`, `UtilityExtraTests`, `IPCTests`, `SourceProviderOptionValidationTests`, `DirectListHandlerTests` and `LockingDeleteAndCompactTests`).

This branch is on top of the `Utility` change, which widens `FilterExpression.Matches` and `Utility.RepeatedHashWithSalt` to accept `null`, as `Main` passes them nullable values.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
