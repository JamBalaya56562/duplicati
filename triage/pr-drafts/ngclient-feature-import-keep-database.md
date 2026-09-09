Title: Offer to keep the local database of an imported configuration

Fixes duplicati/duplicati#2885

The import page has a choice "Use the existing local database", off by default. With it, an imported backup keeps using the local database named in the configuration file instead of starting with a new one. The choice is shown only when the server supports it (`v1:backup:import-keep-database-path`).

The database is also kept when the backup is edited before it is saved. This includes a change of the destination, because an export can leave out the passwords. It is not used if the operation is changed between Backup and Sync.

If the database is missing or another backup uses it, the server refuses the import and the reason is shown.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
