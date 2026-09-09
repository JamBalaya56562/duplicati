Title: Enable nullable in the Logging and Common libraries

Part of #5166

Enables nullable reference types in two more libraries, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers:

- `Duplicati.Library.Logging`: the message id, the exception and the arguments of a log message can be null, and the log scopes, the context values of a `LogEntry` and the timer id are annotated to match. `CloseScope` sets the scope value directly, inside the lock it already holds, so the getter's fallback to the root scope is unchanged.
- `Duplicati.Library.Common`: `ISystemIO.GetSymlinkTarget`, `PathGetDirectoryName` and `GetPathRoot` return `string?`, as their implementations already could. The extended attributes, the ACL and the owner and group names read on Linux and macOS can be null, and so can the drive of a disposed `DefineDosDevice`.

The annotations showed two bugs, which are fixed here:

- Three information messages passed `null` as if it were the exception, but `WriteInformationMessage` has no exception parameter. The message became `null` and the real text an argument, so the log said `Error while formating: "" with arguments: [...]`. This affected the skipped-entry message (`SourceEntrySkipped`) and the Hyper-V and MS SQL snapshot policy messages. `SkippedEntryIsInformationNotAWarning` passed before only because it checked that the text contained the path; it now checks the whole message, and fails without the fix.
- `PathGetDirectoryName` on Windows passed the `null` from `Path.GetDirectoryName` to `RemoveExtendedDevicePathPrefix`, which threw a `NullReferenceException` for a root. It now returns `null`, as on Linux. The new `TestPathGetDirectoryNameOfARootIsNull` fails without the fix on Windows. `GetPathRoot` gets the same guard.

Callers that could pass a null value were annotated, or given a null check where the result is the same (`FileExists` of a null path, a warning filter lookup for a message without an id). Two places keep their behaviour with `!`, as a stricter check would change it: a `FileEntry` from a listing without a name, and the stored metadata passed to `SetMetadata` during a restore.

Both projects build with no warnings, and the solution builds with no new warnings. The tests that reach these classes pass locally (196 in 19 classes, among them `IOTests`, `Issue6426`, `LogIsLoggedTests`, `CombinedLogTests`, `ReducedReportFormatTests`, `NetworkTrafficLoggerTests`, `OptionsTests` and `RestoreHandlerTests`; 2 skipped by their platform conditions).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
