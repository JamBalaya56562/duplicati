# Allow a WebDAV folder to be used as a backup source

Part of #8308

The WebDAV backend now implements `IFolderEnabledBackend`. This lets a WebDAV share be selected as a backup source. CalDAV calendars and CardDAV address books are WebDAV collections, so they can be selected too: each event or contact is a `.ics` or `.vcf` file.
- `ListAsync(path)` sends PROPFIND with Depth 1 on the folder. It returns the entries of that folder only, and leaves out the folder itself, with or without its trailing slash.
- `GetEntryAsync(path)` sends PROPFIND with Depth 0, and returns null when the server answers 404.
- `HasCaseSensitivePaths` is false, as most servers compare paths exactly but IIS does not.

A path below the backend folder is now escaped one name at a time. So `a/b c.ics` is sent as `a/b%20c.ics`, where it used to be `a%2Fb%20c.ics`. A name without a slash is escaped as before.

Two things change for existing setups:
- **Sync**: the sync operation now treats a WebDAV destination as folder-enabled. It sends paths with sub-folders directly, instead of pointing the backend at each sub-folder. The sub-folders are still created with `EnsureFolderAsync`.
- **Slash in `--prefix`**: a backup whose `--prefix` contains a slash now sends it as a slash, not as `%2F`. I have not tried this with such a prefix.

The collection properties of a calendar or address book, such as its display name and colour, are not files, so they are not backed up. Restoring goes to local files; restoring straight to a backend is still a TODO in `RestoreDestinationProviderLoader`.

Checked on Windows:
- New `WebDavFolderSourceTests` (7) run the backend against an in-memory WebDAV server:
  - The source walks sub-folders and reads every file, with or without a trailing slash on the folder's own href.
  - A folder listing names only its own entries.
  - The root listing matches the existing one.
  - An entry is looked up by its path.
  - A file in a sub-folder is uploaded to that folder.
  - No request contains `%2F`.
  - With the old escaping, 6 of the 7 fail. The remaining one is the root listing, which does not depend on the escaping.
- 127 related tests pass (WebDAV, backend source, sync modification time, stalled upload). No new warnings in the changed files.
- WsgiDAV 4.4.1, with the command line client:
  - A tree with spaces, `#`, `+`, Japanese names and three levels of folders was backed up from `@C:\mount\|webdav://…`. The restored tree is identical to the original.
  - Three sync runs to the same server worked. The first mirrored the sub-folders. The second uploaded nothing. With `--sync-then-delete`, the third mirrored a deletion and a change.
- Radicale 3.9.3: a calendar with two events and an address book with one contact were backed up and restored. The restored files are identical to what the server returns for GET. The same backup with master fails with "No sources were available for the backup".

🤖 Generated with [Claude Code](https://claude.com/claude-code)
