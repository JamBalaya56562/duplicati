Title: Show the restricted login only what it can use

Fixes duplicati/duplicati#2901

The server can have a second password for a login that only follows the backups, runs them or restores files. This adds the pages for it:

- The settings page has a section to turn the login on, change it and remove it. It is shown only when the server supports it (`v2:restricted-login`).
- With that login, the menu, the home page, the restore pages and the about page leave out what the server refuses. A link to a refused page opens the home page.
- A restore goes to the original location, to one of the folders the login is given, or to a download. The folder is typed, as this login can not browse the server.
- Notifications are only hidden in the window, because the login can not remove them from the server.

Nothing changes for the full login or for older servers. The level is not asked for through the console, where the pages stay as they are.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
