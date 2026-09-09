Title: Enable nullable in RecoveryTool and BackendTester

Part of #5166

Enables nullable reference types in the recovery tool and the backend tester, following the plan in #5166.

- The options dictionaries are `Dictionary<string, string?>`, as the option parser and `Library.Main` already use.
- A compression or encryption module that is not loaded now fails with a message naming the module, through a small helper in the recovery tool, instead of a null reference. The same goes for a file list that is not a Duplicati file and for a block that is missing from a volume.
- Values that are always set (the hash of a file entry, a file listed from the same archive, the file of a listed volume) are used with a comment saying why.

Smaller changes in behaviour, without tests:
- A numeric option given without a value (`--reruns`, `--offset`, `--max-open-archives` and the like) fails with a format error instead of a null argument.
- Restoring a file whose target has no folder part no longer tries to create a `null` folder.

Both projects build with no new warnings, on top of #NNNN (the CommandLine and BackendTool change, which makes `OAuthServerAllowList.RestrictFromOptions` take these dictionaries) and on a merge with the other nullable branches. The tests that reach these changes pass locally (63 in 14 classes, the `BackendTester*` and `RecoveryTool*` tests and `RemovedCompressionModuleTests`; one is skipped on Windows by design).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
