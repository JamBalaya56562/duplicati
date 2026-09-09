Title: Remove the destinations the combined log test leaves behind

`TheCombinedLogHoldsTheBackupLogAndTheServerLogOfTheBackup_Async` replaces two destination folders, `failing-target` and `other-target`, with files so that their runs fail. It removed them before it started but not after it ended, so the files stayed in the shared test data folder.

`McpTokenIsLimitedToItsScope_Async` uses `other-target` for its own destination folder. It removes the folder if it is there, but not a file, so when it ran after the combined log test it failed when creating the folder:

```
System.IO.IOException : Cannot create '...\duplicati_testdata\other-target' because a file or directory with the same name already exists.
```

The combined log test now removes both destinations, files or folders, when it ends as well as when it starts.

Tested locally on Windows: on master, running the combined log test and then the MCP test fails the MCP test with the error above, and the two files are left behind. With this change both pass in the same order, and nothing is left behind.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
