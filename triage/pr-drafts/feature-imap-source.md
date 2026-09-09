# Add an IMAP mailbox as a backup source

Part of #8308

A source URL such as `imap://mail.example.com/` backs up the messages of an IMAP mailbox:
- Each folder becomes a folder, following the hierarchy the server gives. Each message becomes a file named `<uid>.eml`, with the message exactly as the server stores it (`BODY.PEEK[]`).
- The folders are opened with EXAMINE, so the backup does not change any flags. A message is not marked as read.
- A path in the URL backs up that folder and the folders below it, as in `imap://mail.example.com/Work`. Levels are separated by `/`, whatever separator the server uses.
- `--auth-username` and `--auth-password` sign in. With `--use-ssl` the connection uses TLS from the start on port 993. Without it, port 143 is used, with STARTTLS when the server offers it. The usual certificate options apply.
- A character that a file name cannot have on Windows is written as `%XX` in a folder name. So are a space or a dot at the end. For example, `Odd: name.` becomes `Odd%3A name%2E`. The paths are then the same on every operating system.

The folders and messages are listed when the backup starts, and each message is read when the backup reads its file. A unique id only names the same message while the UIDVALIDITY of the folder stays the same. Each message is therefore read with the UIDVALIDITY it was listed with. If the folder was recreated in between, the message is not read, and the backup warns about it.

The source lives in `SourceProvider/Builtin/IMAP`. MailKit was already a dependency of the send-mail module and is listed in the licenses; the same version is now also referenced by `SourceProvider.Builtin`. Restoring goes to `.eml` files. Restoring into a mailbox is not part of this PR. There is no UI for the source yet.

Two choices I would like your view on:
- **Scheme**: there is no `imaps://`, because the loader does not create a source provider for a scheme with an `s` added. TLS is chosen with `--use-ssl`, as for the other backends.
- **STARTTLS without `--use-ssl`**: STARTTLS is used only when the server offers it, as MailKit does by default. Requiring it would refuse servers without TLS, such as a local test server.

Checked on Windows:
- New `ImapSourceProviderTests` (12) cover the following, with a stand-in for the server:
  - the tree
  - reading a message by folder and unique id
  - picking a folder by the URL path
  - the port and credential options
  - creating the source through `SourceProviderLoader`
- New `ImapUidValidityTests` (3) connect MailKit to a scripted IMAP server:
  - The body is fetched with `BODY.PEEK[]`, and the folders are opened with EXAMINE only.
  - When the folder has a new UIDVALIDITY on the second EXAMINE, the message is not fetched. A whole backup then ends with a warning for that message and keeps the message of the unchanged folder.
  - With the UIDVALIDITY check removed, two of the three fail.
- 69 related tests pass (IMAP, source combiner, backend source, PostgreSQL source). No new warnings in the changed files.
- Dovecot 2.4.5 in Docker, with the command line client:
  - Six folders, including a Japanese name, `Odd: name.` and a parent that holds no messages, were backed up. So were six messages, one with a 400 KB attachment.
  - The restored files are byte for byte the messages fetched over IMAP. No message got the `\Seen` flag.
  - `--use-ssl` with `/Work` backed up only that folder.
  - Without a certificate option, the self-signed certificate stopped the backup.
  - After adding one message and deleting another, the next backup added 1 and deleted 1.
- Recreating a folder on Dovecot between the listing and the read, with a new message under the same unique id:
  - If another folder was opened in between, the read stops with the UIDVALIDITY error.
  - If the folder was still open, Dovecot closes the connection ("Mailbox was deleted under us"). The next read reconnects and stops with the UIDVALIDITY error.
  - The new message was never read in place of the old one.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
