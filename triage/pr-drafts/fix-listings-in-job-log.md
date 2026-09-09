Title: Do not write listings to the job log

Listing the versions of a backup, opening a folder on the restore page and searching for files each run as an operation, and each of them added an entry to the log of the backup. Browsing a backup for a while filled the log with entries that have nothing in them, as mentioned in https://github.com/duplicati/duplicati/issues/8542#issuecomment-8056570924.

A listing is now only written if it has warnings or errors. The log of a sync job already leaves out the listings. Entries that are already in a log stay until the log retention removes them.

The new tests check the five kinds of listings, and that a listing that fails and a `test` are still written. The listing tests fail before the change.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
