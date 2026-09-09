Title: Enable nullable in the Modules.Builtin and Snapshots libraries

Part of #5166

Enables nullable reference types in two more libraries, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers:

- `Duplicati.Library.Modules.Builtin`: the modules take their options as `IDictionary<string, string?>`, as `IGenericModule` and `IGenericCallbackModule` already declare. Options read in `Configure` are nullable fields, or start empty where the old code fell back to a default for an empty value (the report subject and body, the HTTP message parameter name, the Jabber recipient, the Telegram channel), so the defaults are chosen as before. `ReplaceTemplate` and `OnFinish` take a nullable result and exception, as the callers already pass.
- `Duplicati.Library.Snapshots`: `WindowsSnapshot` and `SnapshotUtility` take `string?` option values, `GetFilesystemEntry` and `HardlinkTargetID` return nullable values, as their implementations already could, and the Linux and macOS snapshot records mark the device and snapshot path as nullable until they are read. The VSS `SnapshotManager` and the USN journal check that they are not disposed before they use the provider or the volume handle, and the collections of `SnapshotManager` start empty instead of null.

The annotations showed two options that threw when given without a value; both are fixed here:

- `--send-http-accept-specified-ssl-hash` with no value threw a `NullReferenceException` from `Configure`. It now pins no hashes, as an empty value does. `CertificateHashOptionWithoutAValueIsAccepted` fails without the fix.
- `--vss-exclude-writers` with no value threw a `NullReferenceException` when the snapshot was created. It now excludes no writers, as an empty value does. `ExcludeWritersOptionWithoutAValueIsAccepted` fails without the fix on Windows.

`RunScript` and the Linux and macOS snapshot helpers now throw an `InvalidOperationException` when `Process.Start` returns no process, instead of failing later with a `NullReferenceException`. This path has no test.

Two places keep their behaviour with `!`: the metadata dictionaries returned by `GetMetadata` (the shared `ISystemIO` returns non-nullable values) and the template values handed to the result serializer, whose interface takes `Dictionary<string, string>`.

Both projects build with no warnings, and the solution builds with no new warnings. The tests that reach these classes pass locally on Windows (272 in 26 classes, among them `RunScriptTests`, `SendHttpMessageTargetsTests`, `SendHttpMessageTests`, `TemplateReportModuleTests`, `ReportPathRedactionTests`, `PrometheusReportTests`, `XmppTargetTests`, `WindowsSnapshotTests` and `WindowsSnapshotFailureTests`; 1 skipped by its platform condition). The Linux and macOS snapshot code was only compiled, not run.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
