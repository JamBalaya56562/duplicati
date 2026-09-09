Title: Let an import keep using the local database of the configuration

Part of #2885. The new UI needs the same choice, which follows in ngclient.

An imported configuration always gets a new local database, because an import is also a way to copy a backup, and two backups must not share a database. When the import is used to get a lost backup back, the old database is often still there, but it has to be selected again by hand, or be recreated.

This adds the choice the reporter suggested. It is off by default, so an import works as before.

- The import page has a checkbox "Use the existing local database". It also works when the backup is edited before it is saved.
- The import API takes `keep_database_path`, and reports it as `v1:backup:import-keep-database-path`.
- ServerUtil `import` has `--keep-database-path`, and `--database-path` for a database that was moved.

The import is refused, with the reason, if the file names no database, the database does not exist or cannot be read, or another backup uses it, also through its `--dbpath` option.

`POST /backups?existingdb=true` ignored the path in the request and always used the database of the command line. It now uses the path in the request, with the same checks when it is not the database of the command line.

The tests run against a real server: import with and without the choice, through the editor, with a database that is in use or missing, and a check that the versions are there right after the import.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
