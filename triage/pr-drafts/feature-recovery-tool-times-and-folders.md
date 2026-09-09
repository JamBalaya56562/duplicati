Title: Restore modification times and empty folders with the recovery tool

A file restored with the recovery tool had the time of the restore as its modification time, and folders without files were not restored.

- Files get the modification time from the file list, which has whole seconds. It does not need the metadata block, so it also works when that block is lost. A file restored in damaged condition keeps the current time.
- Folders in the backup are created, unless a filter leaves them out.
- The folders now count for the common prefix that is removed from the paths, as in a regular restore. A backup of `source` with files only in `source/files` is now restored to `<target>/files/...`, where the recovery tool used to put the files directly in `<target>`.

Folder times, permissions, other attributes and symbolic links are still not restored; the help text now says so.

The new test compares the restored files and folders with those of a regular restore. It fails before the change and passes on Windows and Linux.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
