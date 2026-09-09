# Check every running task when asking if a backup runs

Part of #2775

Third part of step 2 of the plan in #2775, after #<2b>.

`QueueRunnerServiceExtensions.GetActiveTaskForBackup` returns the running task of a backup. The places that ask if a backup runs now look through all running tasks instead of the current task only:
- `GET /api/v1/backup/{id}/isactive`
- Deleting a backup, which refuses a running backup unless forced
- Swapping the primary destination, which refuses a running backup
- Starting a backup, which returns the running task instead of queueing another
- The folder status service, the scheduler's list of queued backups, queueing restore tests, and the MCP backup list

`ExecuteGetIsActive`, `ExecuteDelete` and `ExecuteMakePrimary` are now `internal` so the tests can call them. Nothing changes while one task runs at a time.

A forced delete still pauses the server to abort the backup, which pauses every running task. That fits one task at a time, and will be looked at with the step that runs tasks side by side.

Checked on Windows:
- Four new tests in `ActiveTasksTests` use a queue with two running tasks, where the second runs backup 2. Before the change, backup 2 was reported as not active, its delete went ahead, its destinations were swapped and starting it queued a new task. After the change, they pass.
- 475 of 476 tests in the related groups pass (`ActiveTasksTests`, `FolderStatus`, `Scheduler`, `RestoreTest`, `Mcp`, `MakePrimary`, `TaskQueueService`, `BackupTaskService`, `ServerApiIntegrationTests`). The one failure, `Test_ImageFileRestore_FullDisk_VirtualDisk("disk.vhd")`, timed out creating its qemu Docker container on the local machine and does not use the queue.
- `Duplicati.slnx` builds with no warnings other than the NU1903 that master already has.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
