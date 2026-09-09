# Add a backend that runs a command line tool

Fixes #1740

A `cmdline://` destination runs a command line tool for each operation, so a storage that has a command line tool but no backend of its own can be used. Each operation is a command in its own option:

| Option | Operation |
| --- | --- |
| `--cmdline-list-command` | list |
| `--cmdline-get-command` | download |
| `--cmdline-put-command` | upload |
| `--cmdline-delete-command` | delete |
| `--cmdline-create-folder-command` | create the folder (optional) |

- A command is split into arguments the way a command line is, and the first argument is the program. The program is started without a shell, with the arguments in `ArgumentList`, and nothing on standard input.
- The placeholders `{path}`, `{remotename}`, `{remotepath}` and `{localfile}` are filled in after the split, so a value is always one argument. A placeholder the operation has no value for, an unknown one or an unclosed brace is rejected when the backend is created. `{{` and `}}` are literal braces.
- The list command writes a JSON array in the format of `rclone lsjson`. `Name` is required; `Size`, `ModTime` and `IsDir` are optional.
- `--cmdline-success-exit-codes` (default `0`) and `--cmdline-missing-exit-codes` decide what an exit code means. A missing exit code from the list command is a missing folder, so the folder is created with the create folder command. From the download and delete commands, it is a missing file. Any other exit code fails with the error output of the tool in the message.
- The list command has `--list-timeout`, and the delete and create folder commands have `--short-timeout`. Uploads and downloads have no limit, as with rclone. A command that is stopped is killed with the processes it started.

The issue suggested a configuration file with a section for each operation. Options are used instead, so the commands can be set in the advanced options of the UI and are part of an exported configuration, as with rclone. There is no page in the UI for the destination yet.

The command line splitting is the same as `Rclone.ParseOptionTokens`. I kept a copy in the new backend rather than having one backend reference the other; it could move to `Utility` in a follow-up.

Checked on Windows:
- New `CommandLineBackendTests` (42). They use a fake tool, a batch file on Windows and a shell script elsewhere, that keeps the files in a local folder:
  - A backup through the tool creates the missing folder, and the database is recreated from it. The restored files match the source. A later backup deletes the files of the removed version, and a full verification passes.
  - Put, list, get and delete. A missing exit code gives `FolderMissingException` and `FileMissingException`. Another exit code fails with the error output, unless it is set as a success.
  - A command over the time limit is stopped with what it started: the tool writes a file after six seconds, and the file is never written. Without the kill, this test fails.
  - A name with spaces, quotes, `&` and `--` stays one argument.
  - The parsing of the commands, the exit codes and the list output, and the descriptions.
- With the missing exit code mapping removed, the backup test and the missing file test fail.
- The command line client: `help cmdline` shows the options. A backup to a folder that did not exist created it, and the restored files are byte for byte the source.
- Related tests pass (`BackendLoaderSchemeTests`, `RcloneArgumentInjectionTests`, `Raid0BackendTests`, `ParityLoaderTests`, `MaskingUnmaskingTest`). No warnings in the new project or the new test file.
- The shell script tool was run with `sh` for list, put, get, delete and the exit codes. The tests have not run on Linux or macOS here.

Docs: duplicati/documentation#DOCS

🤖 Generated with [Claude Code](https://claude.com/claude-code)
