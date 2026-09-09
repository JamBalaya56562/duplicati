Title: Enable nullable in Server and GUI.TrayIcon

Part of #5166

Enables nullable reference types in the server host and the tray icon, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers.

- The options dictionaries are `Dictionary<string, string?>`, as the option parser already uses: an option given without a value is `null`. `SQLiteRC4Decrypter.GetEncryptionPassword`, `Connection.SetPreloadSettingsIfChanged` and the `HttpServerConnection` constructor take the same type, so the server and the tray icon can pass their options.
- `Server.Program.DuplicatiWebserver` is nullable: `Main` resets it to `null`, and the agent and the tray icon connection already read it with `?.`. `LiveControl` fails with a clear message before the server has started, and stopping does nothing if it never started. The tests read it through a helper that does the same.
- The parameters file, `tempdir`, log file and timezone options are read with `TryGetValue`. The filter and a `--source` without a value in a parameters file are handled as in the command line tool.
- Fields that are set before they are used (the tray menu items, the tray connection and password storage) are marked with a comment saying where they are set.

Smaller changes in behaviour, without tests:
- `--webservice-password` without a value is treated as an empty password, which fails as before with "Disabling password protection is not supported".
- An unknown SQLite version fails with a clear message instead of a null argument.
- `--log-file` without a value no longer passes a `null` path to the log handler.

Both projects build with no new warnings, on master and on a merge with the other nullable branches. The tests that reach these changes pass locally: 171 in 25 classes (3 skipped by their own platform checks), among them the `Tray*` tests, `SuspendResumeStateTests`, `PurgeTempFilesTests` and `EncryptedFieldsWarningTests`, and all 152 `ServerApiIntegrationTests`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
