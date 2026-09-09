# Offer the home folders of the users when the server is a service

Fixes #1739

The special folders in the source picker, such as Home and My Documents, are those of the account the server runs as. If the server is a service this is the system account, so the folders of the users are not among them.

The home folder of each user is now a special folder of its own, shown as "Home (alice)". They are listed if the server runs as LocalSystem on Windows, or as root elsewhere. A server that runs as a user lists the same folders as before.

- The users are read from the profile list on Windows, `/etc/passwd` (ids from 1000) on Linux, and `/Users` on macOS. On Linux, users that only exist in a directory service such as LDAP are not found.
- The source is saved as `%USER_HOME_alice%`, like the QNAP shared folders. A plain path does not work here, because the file tree in the web UI keeps each path only once. The token is also resolved when the server runs as a user, so a backup keeps working if the account of the service is changed.
- The list is made when the server starts, like the other special folders, so a new user shows up after a restart.

The issue suggests choosing a user context in the UI. I listed all users instead, as was suggested in the comments, because it needs no setting and works for a computer with several users. This does not add a choice of the service account to the installer.

Tests: new unit tests for the three sources of users. I also ran the server as a service on Windows (LocalSystem), and as root on Linux and macOS. The home folders were listed, and a backup of a folder in one of them worked on all three. On Linux the same backup still worked after the server was restarted as a normal user. On Linux and macOS they are not listed when the server runs as a normal user. I have not tested it as a launchd service on macOS, or with folders that macOS protects, such as Documents.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
