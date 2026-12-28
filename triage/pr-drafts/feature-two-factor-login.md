# Let a login with the password also need a code from an authenticator app

出すのは #8672（制限付きログイン）のマージ後。理由: `LoginProvider.cs` と `Auth.cs` の同じ行を変えていて競合する（12-31 に `git merge-tree` で確認。ほかの 77 本とは競合しない）。rebase のときに決めること: 制限付きのパスワードでのログインにもコードを求めるか（案: 求める。`VerifyPasswordAndCodeAsync` の中で両方のパスワードを見る）。出したあと、Issue #4622 に「この PR が何をして何を残すか」を書く。

---

Part of #4622

The server can now ask for a time-based one-time code (TOTP, RFC 6238) on top of the password. Nothing changes until it is turned on through the API. The login pages (ngax and ngclient) and the ServerUtil come in later PRs; this is the server part they need.

## What it does

- `POST auth/login` and `POST auth/issuesignintoken` take an optional `TotpCode`. When two-factor authentication is on and the request has no code, the answer is 401 with the message `A two-factor code is required`, before anything is checked, so it is the same for a right and a wrong password and a client can ask for the code and try again. A wrong password or a wrong code gets the same `Failed to log in` as today, and counts as a failed attempt for the login throttle.
- A code is accepted for its own 30-second step and the one before and after it, and only once.
- `GET auth/totp` → `{ Enabled }`. `POST auth/totp/setup` makes a secret and returns it with its `otpauth://` URI (for a QR code); nothing is stored yet. `POST auth/totp/enable { Code }` stores it when the code shows that the app has it. `POST auth/totp/disable { Code }` removes it. All four need a login.
- `POST auth/status` tells a client that is not logged in whether a code is needed (`totpRequired`), so the login page can show the field up front.
- The secret is the setting `totp-secret`. It is not returned by or accepted through the settings endpoints, and it is encrypted in the database with the other secrets.
- `--webservice-disable-totp` removes the secret when the server starts. This is the way back in when the authenticator app is lost.

## Decisions to look at

- **Signin tokens made on the machine are exempt.** The tray icon and the ServerUtil read the database to make a signin token; whoever can do that can also remove the secret, so a code would add nothing there.
- **A refresh token is not asked for a code again.** "Stay signed in" keeps working for its normal lifetime.
- **Turning it off needs a code**, not only a login, because that is the first thing a stolen session would do. Setting it up again while it is on is refused for the same reason.
- **No recovery codes.** Recovery is the start option, which needs access to the machine.
- **Anyone can see that two-factor authentication is on** (`auth/status`, and the 401 message). Hiding it would mean the login page always shows the field.
- The used step and a started setup are kept in memory, so after a restart a code of the last 30 seconds could be used once more.
- `DuplicatiServerClient` logs in with the password only, so it cannot log in to a server that has this on.

## Tests

- `TotpServiceTests`: the accepted steps with the RFC 6238 vector, what is not a code, the base32 encoder.
- `ServerApiIntegrationTests.Totp.cs` runs a real server: login without, with a wrong, with a used and with the right code; the same for signin tokens; setup, turning on and off; the endpoints need a login; the secret does not appear in the settings.
- With the check of the code replaced by a weaker one, `ALoginNeedsTheCodeWhenTwoFactorIsOn_Async` fails (`Expected: Unauthorized But was: OK`).
- By hand on a started server: codes from a separate TOTP implementation (Node's `crypto`) are accepted; with field encryption on, the database holds `enc-v1:…` and no plain secret, and a code still logs in after a restart; `--webservice-disable-totp` turns it off and it stays off.
- Not tested: a real authenticator app scanning the URI (no UI shows it yet).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
