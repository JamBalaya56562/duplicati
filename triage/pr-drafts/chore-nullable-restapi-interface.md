Title: Enable nullable in the RestAPI and Interface libraries

Part of #5166

Enables nullable reference types in two more libraries, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers.

`Duplicati.Library.Interface` is used by every other library, so it is annotated from what the implementations already return or accept, and the implementations and callers are updated to match:

- Result interfaces: the sub-results (`CompactResults`, `DeleteResults`, `RepairResults`, `LockResults`, `RestoreTestResults`, `RecreateDatabaseResults`, `RestoreResults`, `PurgeResults`, `VacuumResults`), `BackendStatistics`, the fileset labels, the file sizes and the folder entry metadata are nullable, as the IPC wrappers and the database records already return `null` for them.
- `ICommandLineArgument`: the default value, aliases, valid values and deprecation message are nullable, as many options are declared without them.
- `IGenericModule.Configure` takes `IDictionary<string, string?>`, and `IWebModule` takes and returns `string?` values, as most implementations already declared. The few that did not (the SSH key modules, `S3IAM`, the PostgreSQL, disk image, Filen and backup list modules, and the Office 365 and Google Workspace web modules) are changed to match.
- `IGenericCallbackModule.OnFinish` and `IReportModule.OnOperationCompletedAsync` take a nullable result and exception, as the engine passes them.
- `ReportLogEntry`, `ReportProgressSnapshot`, `TooManyRequestException` and `IArchiveReader.OpenRead` are annotated as documented.

In `Duplicati.Library.RestAPI`, the database models mark the columns that can be NULL as nullable (`ExternalID`, `RunAfterBackupID`, the notification backup and log ids). The NOT NULL text columns are read as non-null; their properties use `= null!` as they are set by the database reader or the JSON deserializer. `LiveControls`, `UpdatePollThread`, `LogWriteHandler` and `SpecialFolders` are annotated for the fields they set later or the values they may not have.

The annotations showed one bug, which is fixed here:

- A temporary backup without metadata could not be registered: `Backup.Clone()` passed the missing metadata to the `Dictionary` constructor, which threw an `ArgumentNullException`. This happens for an imported configuration that has no metadata, and the remote control import sets the metadata to `null` on purpose. The clone now keeps the missing metadata. `TemporaryBackupWithoutMetadataIsListed` fails without the fix.

Smaller changes in behaviour, without tests:
- The update notification uses an empty message when the update has no display name, instead of trying to store `null` in a NOT NULL column.
- `LogWriteHandler.SetServerFile` does not try to create a folder for a log file whose path has no folder.

Both projects build with no warnings, and the solution builds with no new warnings. The tests that reach these changes pass locally (425 in 36 classes, among them `ServerApiIntegrationTests`, `BackupEnabledTests`, `MaskingUnmaskingTest`, `SourceMaskingTests`, `LiveControlsEventOrderTests`, `PauseScheduleTests`, `AutoInstallUpdateTests`, `ImportExportTests`, `RelativeDbPathTests`, `PostgreSQLWebModuleTests`, `ReportModuleTests` and `RestoreCallbackModuleTests`).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
