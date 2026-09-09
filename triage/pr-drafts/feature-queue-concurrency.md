# Let the queue run more than one task at a time

Part of #2775

Step 4 of the plan in #2775, after #<step 3>.

A new server setting, `max-concurrent-tasks`, sets how many queued tasks may run at the same time. It is 1 when not set, so the queue works as it does now. A value that is not a positive number counts as 1.

When it is higher, the queue starts the first waiting task that may run beside the running ones:
- Two tasks for the same backup or the same local database never run together. A later task for another backup may start first, and the waiting task keeps its place.
- A task without a backup and a local database, such as a custom task, runs alone. Nothing after it starts until it has run.
- Raising the setting starts the waiting tasks that may now run.
- `Terminate(true)` waits for every running task.

`GetCurrentTask()` returns the task that started first, and `GetActiveTasks()` returns all running tasks in the order they started.

There is no UI for the setting yet; that is the last step of the plan.

Checked on Windows:
- New `QueueConcurrencyTests` run the real `QueueRunnerService` with tasks that wait in their start. On the old queue code, the four tests that need two tasks running together fail: different backups run together, a later task for another backup goes first, raising the setting, and terminating. All pass after the change.
- 133 related tests pass (queue, active tasks, task wait, early stop, database lock, server settings).
- No new warnings in the changed files.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
