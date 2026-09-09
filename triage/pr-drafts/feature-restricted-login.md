Title: Add a restricted login that can not see or change the setup

Part of #2901. The change for ngclient follows once this is merged.

The server has one password, and it gives access to everything. Someone who only has to run backups and restore files can also export the configuration, with the passwords in it.

This adds a second password. It has one of the levels the MCP tokens have:

- Read: see the backups, the tasks and the notifications, and browse the files in a backup.
- Backup: also run backups, stop tasks, and pause and resume the server.
- Restore: also restore files, to the original location or below the folders the login is given, or as a download.

It is off until it is set, with `PUT /api/v2/restricted-login` or with `set-restricted-login` in ServerUtil. `auth/status` reports the level, so a user interface can follow it.

ngax gets a section in the settings to turn the login on, change it and remove it. With the restricted login, it leaves out the pages and actions that are refused.

How it is limited:

- An endpoint has to be marked for the restricted login. All others are refused, so a new endpoint is closed until someone decides otherwise. The same goes for the websocket services.
- The backups are returned without the settings, and with only the type of the destination. The user name and the address are otherwise left in the URL when the password is masked.
- A restore can not have extra options, as these can run a script. The only exception is `skip-existing-files`, which the restore page offers. The rules for the restore path are those of the MCP tokens, which are moved to a shared class.
- A login with the restricted password does not reset the delay after failed logins, so it can not be used to guess the other password faster.
- A change of the login ends its sessions.

Someone who can restore can read all files in the backups, and error messages can name the destination.

A request with a login that was revoked got a 500 and not a 401, because the exception was thrown before the exception handler. That is fixed here, as a client could not tell that it had to log in again.

The tests run against a real server. One of them calls every endpoint that needs a login, with each level, and expects a refusal from all but the listed ones.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
