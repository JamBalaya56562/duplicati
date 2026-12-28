# Ask for the two-factor code on the login page and set it up in the old UI

出すのは `feature/two-factor-login` の PR がマージされたあと（理由: その API の上に作っていて、積んだ PR は出さない。#8672 とも `settings.html` が競合する）。ngclient の PR（別セッション）が `Fixes duplicati/duplicati#4622`、こちらは `Part of`。画面の写真は出すときに撮り直す。

---

Part of #4622

The UI side of two-factor authentication for the login page and the old UI (ngax).

- **Login page** (`login.html`, used by both UIs): a field for the code appears when the server says it needs one (`totpRequired` of `auth/status`), and when a login is refused with `A two-factor code is required`. In that case the password stays and no error is shown.
- **ngax settings**: a section "Two-factor authentication" shows the state, starts a setup and shows the key for the authenticator app, turns it on with a code and off with a code. These act right away, not with the Save button, like the remote control section.

There is no QR code: ngax has no library that draws one, so the key is typed or pasted into the app.

## Tests

- `loginPages.spec.ts`: no field on a server without two-factor authentication; the field up front and the code in the request; the field after a refused login, without an alert.
- `ngaxTwoFactor.spec.ts`: turning on (with a wrong code first), turning off, cancelling a setup. The server answers are played by the test, because a test cannot leave the shared server with two-factor authentication on.
- By hand, against a started server and without played answers: set up in the settings with a code computed from the shown key, then a new browser session shows the field, a wrong code fails and the right code logs in.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
