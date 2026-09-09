Title: Enable nullable in the Utility library

Part of #5166

Enables nullable reference types in `Duplicati.Library.Utility`, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers. `Main` was planned as the other library of this pair, but it has more than 800 warnings on its own, so it follows in its own pull request.

The values that can be missing are marked as such:
- `CommandLineParser.ExtractOptions` and `FilterCollector.ExtractOptions` return `Dictionary<string, string?>`, as a flag given without a value (`--name`) is stored as `null`.
- `OSInfoHelper.PlatformString` is `string?`, as it is `null` when the program it runs fails. The server's system info and the Office 365 and Google Workspace descriptions already pass it on as it is.
- The registry value, the application data folder, the special folder filters, and the macOS and registry exclude lists are `null` when they are not found, and the filter groups already leave those out.
- `Sizeparser` and `Timeparser` accept `string?`, as they already treat an empty value as zero.
- `FilterExpression.Matches(filter, path)` and `Utility.RepeatedHashWithSalt(string, string)` accept `null`, as they already pass a missing filter on and hash a missing value as empty.
- `IFilter.Matches` gives a nullable match, as `FilterExpression` already declared.
- The implicit `string` conversions of `TempFile` and `TempFolder`, `JoinedFilterExpression.Join` and the path redaction in `SensitiveDataFilter` return a value when they are given one (`NotNullIfNotNull`).
- `CallContextSettings<T>` is limited to value types, as it is only used with one and keeps its values in a dictionary that cannot hold a `null` key.

The fields that are cleared on dispose (the stream of `OverrideableStream`, the hash of `HashCalculatingStream`, the path of `TempFile` and `TempFolder`) use `null!` with a comment, so their types say what they hold while the instance is used. Where a value is known, `!` is used with a comment: the hash after `TransformFinalBlock`, the text of the entries of a filter (only empty entries have none, and they are left out), the entry assembly name, and the temporary file of an upload while it is uploaded.

The annotations showed one change in behaviour, which is made here:
- Adding to a disposed `FileBackedList` threw a `NullReferenceException`. It now throws an `ObjectDisposedException`, as enumerating it already did. `AddingToADisposedListReportsThatItIsDisposed` fails without the change.

Other changes that keep the behaviour:
- When `Process.Start` returns no process (`OSInfoHelper`, `MacOSPowerSupplyState`), an exception is thrown in the same `try` that caught the `NullReferenceException` before, so the result is the same.
- The macOS exclude list returns `null` at once when the plist has no keys, where it threw and caught a `NullReferenceException` before.

The solution builds with no new warnings. The tests that reach these changes pass locally (353 in 19 classes, among them `FilterTest`, `FileBackedListTests`, `SensitiveDataFilterTests`, `TempFileUniqueNameTests`, `TimeSpanParserTests`, `UtilityTests`, `OptionsTests` and `OpenUrlWithSecretTests`).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
