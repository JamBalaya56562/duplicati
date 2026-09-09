# documentation: the restore option --unfreeze (after duplicati#8123 is released)

Add to `duplicati-programs/command-line-interface-cli.md`, at the end of "Restoring from archive storage" (added by documentation #61), with the canary version that first has #8123:

From canary X, the restore command can do this by itself with `--unfreeze`: it first asks for the archived volumes it reads to be brought back, as the `unfreeze` command does, and then checks their state every `--unfreeze-check-interval` (15 minutes by default) until all of them can be read, however long that takes, before it restores anything. A volume that is found in archive storage again is asked for again. Stopping the restore while it waits ends it with a warning and restores nothing. A restore with `--dry-run` asks for nothing and does not wait.

Check the texts against the released help (`--unfreeze`, `--unfreeze-check-interval`) before opening the PR.
