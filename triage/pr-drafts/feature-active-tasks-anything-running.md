# Check every running task when asking if anything runs

Part of #2775

Last part of step 2 of the plan in #2775, after #<2c>.

These places now check all running tasks (`IQueueRunnerService.GetActiveTasks()`) instead of only the current task:
- The server status. `ActiveTask` has room for one task, so it shows the first running task. The status icon shows a running task when any task runs.
- The progress in the system status. It is reported when it belongs to any running task.
- The action to run when the queue is empty (`QueueCompletionActionService`).
- The update install. Starting, the busy check of the automatic install, and the final check before the helper runs all share one `IsTaskRunning()`.

After this, only the queue itself calls `GetCurrentTask()`. Nothing changes while one task runs at a time.

Checked on Windows:
- Four new tests use a queue where a task runs side by side while the queue's own slot is empty:
  - `ActiveTasksTests.TheProgressOfATaskRunningSideBySideIsReported`
  - `ActiveTasksTests.ATaskRunningSideBySideIsShownAsTheActiveTask`
  - `AutoInstallUpdateTests.TheInstallWaitsForATaskRunningSideBySide`
  - `QueueCompletionActionTests.ActionIsAcceptedWhileATaskRunsSideBySide`

  They fail on the old service code and pass after the change.
- 110 related tests pass (`ActiveTasksTests`, `AutoInstallUpdateTests`, `QueueCompletionAction`, `UpdateInstall`, `SystemStatus`, `ServerState`, `StatusService`); 3 are skipped.
- `Duplicati.slnx` builds with no warnings other than the NU1903 that master already has.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
