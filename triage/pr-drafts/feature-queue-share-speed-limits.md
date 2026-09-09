# Share the server speed limits between running tasks

Part of #2775

Part of step 4 of the plan in #2775, after #<queue concurrency>.

Each task got the whole server upload and download limit. Two tasks running together could therefore use twice the limit. Now each running task gets an equal share of the server limit, and its own `--throttle-upload` / `--throttle-download` still apply when they are lower.

The queue sets the share count on every running task when a task starts or finishes, and applies the limits again. A task that has not started its operation yet takes its share when it does.

With one task at a time, the task gets the whole limit as before.

Checked on Windows:
- `ThrottleShareTests` check the limits a `RunnerData` gives its controller for 1, 2 and 3 shares. The cases for 2 and 3 shares fail on the old runner code and pass after the change.
- `QueueConcurrencyTests.TheRunningTasksShareTheServerSpeedLimitsAsync` checks that the queue gives two running tasks half each, and the remaining task all of it after the other finishes. It fails on the old queue code and passes after the change.
- 165 related tests pass. No new warnings in the changed files.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
