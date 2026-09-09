Title: Enable nullable in CommandLine and BackendTool

Part of #5166

Enables nullable reference types in the command line tool and the backend tool, following the plan in #5166, and removes the per-file `#nullable enable` line that the project setting now covers.

- The options dictionaries are `Dictionary<string, string?>`, as the option parser and `Library.Main` already use: an option given without a value is `null`. `OAuthServerAllowList.RestrictFromOptions` takes the same type so the tools can pass their options.
- The filter is nullable in the command handlers, which already check it for `null`.
- A finished backup always has backend statistics, and the list operation always fills in the file sizes; these are used with a comment saying why.

Smaller changes in behaviour, without tests:
- The "Found {0} related log messages" line of `affected` shows the number of log messages instead of the number of files.
- A `--source` without a value in a parameters file is skipped instead of adding a `null` source.
- A missing embedded help text fails with a clear message instead of a null argument.

Both projects build with no new warnings, on master and on a merge with the other nullable branches. The tests that reach these changes pass locally (79 in 12 classes, among them `BackendToolTests`, `CommandLineHelpExampleTests`, `CommandLinePeriodicOutputTests`, `Issue4812`, `RestorePathWithoutValueTests`, `TestFiltersFileExtensionTests` and `OAuthServerAllowListTests`).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
