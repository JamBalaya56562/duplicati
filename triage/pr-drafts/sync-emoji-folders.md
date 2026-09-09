Folder names with an emoji (two UTF-16 units each) went wrong in two places, which #8167 and #8168 fixed, each with its own unit test:

- #8167: the destination URL encoded each half of such a character on its own, so a file destination got folders named with U+FFFD.
- #8168: the inventory cut such a folder off one character too late, so under `UseLocalState` it listed `📁/sub` as `ub` and `📁📁/a/deep.txt` as a file of `📁📁`.

This PR only adds a test that syncs such folders end to end, now that both are in.

## Testing

New `SyncHandlerTests.TestSyncUseLocalStateKeepsFoldersWithCharactersOutsideTheBmpAsync`: two runs with `UseLocalState` and `sync-then-delete` to a file destination, with the folders `📁` and `📁📁`. The folder names on the destination are kept, and the second run uploads only the two new files, leaves the three others alone and deletes nothing.

- With the change of #8167 to `UrlEncoding.cs` undone, the folders on the destination are `"��", "����"` and the test fails.
- With the change of #8168 to `LocalSyncDatabase.cs` undone, the second run deletes a file (`FilesDeleted` is 1) and the test fails.
- On master it passes, together with the other `SyncHandlerTests` and `LocalSyncDatabaseTests` (59, one skipped as before).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
