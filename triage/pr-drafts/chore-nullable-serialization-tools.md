Title: Enable nullable in Server.Serialization and Tools

Part of #5166

Enables nullable reference types in two more projects, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers. `Duplicati.Tools` only holds a placeholder class and needs no change.

The `Server.Serialization` interfaces are annotated from what the server's own implementations already hold:

- `IBackup`: the ID and the database path are `null` until a new backup is saved (the import and the copy to a temporary backup clear the ID on purpose). The description, tags, sources and metadata, which an import or a request can leave out, are nullable as `Server.Database.Backup` declares them.
- `ISchedule` tags, repeat, rule and allowed days, `IFilter.Expression`, and `IDynamicModule.Lookups` follow the server classes in the same way.
- `INotification`: the backup, log entry, message ID and log tag are nullable, as the database columns allow `NULL`.
- `ISetting`: the filter and the value are nullable, as the code already checks them for `null` before saving.

Callers that work on a stored backup use its ID and database path with a comment saying why it is set. The output DTOs that only copy these values follow them, except `BackupDto.ID`, which a listed backup always has.

Smaller changes in behaviour, without tests:
- Saving a backup without sources fails with "The backup has no sources" instead of a null reference.
- The metadata helpers in `Runner` start from an empty dictionary when the backup has none, as the run itself already does.
- Deleting a backup that has no ID no longer treats a missing current task as the task to abort.

The solution builds with no new warnings. The tests that reach these changes pass locally (104 in 13 classes, among them `BackupEnabledTests`, `BackupRunAfterTests`, `SchedulerSkipNextRunTests`, `SchedulerTests`, `FolderStatusServiceTests`, `GlobalPasswordOptionMaskingTests`, `ImportExportTests` and `NotificationQueryTests`).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
