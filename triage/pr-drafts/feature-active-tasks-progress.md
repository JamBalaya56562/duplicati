# Report the progress of each running task

Part of #2775

Step 3 of the plan in #2775, after #<2d>.

The progress source held one handler, for the task that started last. A task running beside it could not report its progress. Now there is one handler per task next to it. The runner adds a task's handler when the task starts from the queue and removes it when the task finishes.

- `/api/v1/progressstate` takes an optional `taskid`. Without it, it reports the task that started last, as before.
- The server state lists every running task in `ActiveTasks`. `ActiveTask` stays the first of them, because the tray icon, ServerUtil and the old UI read it.
- The system status adds `TaskProgress`, the progress of each running task. `Progress` stays the first of them.
- The progress that the MCP task tools wait on is now the progress of the task they asked for.

Nothing changes while one task runs at a time. A finished task still keeps its last progress while it is the task that started last.

Checked on Windows:
- `ActiveTasksTests.TheRunnerReportsTheProgressOfEachRunningTask` runs two tasks through `Runner.RunAsync`, one beside the other. It fails on the old runner code (`Expected: 2 But was: null`) and passes after the change.
- New tests for the system status, the server state, `/progressstate` with a `taskid`, and `TaskWaitService.GetProgress` pass.
- 35 tests in `ActiveTasksTests`, `TaskWaitServiceTests` and `EarlyStopRequestTests` pass.
- No new warnings in the changed files.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
