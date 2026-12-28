# Let ServerUtil log in with a two-factor code

出すのは `feature/two-factor-login` の PR がマージされたあと（理由: その API の上に作っていて、積んだ PR は出さない）。rebase してテストを流し直す。

---

Part of #4622

A server with two-factor authentication on refuses a login with the password alone, so `serverutil --password …` against another machine stopped at `A two-factor code is required`. The code is now passed with `--totp-code`. On a terminal it is asked for when the server says that it is needed; where the input is not a terminal, the error names the option.

On the machine of the server nothing changes: ServerUtil logs in with a signin token it makes from the database, and a saved login (`serverutil login`) needs no code afterwards.

## Tests

- `ServerUtilLogsInWithATwoFactorCode_Async` runs a real server: no code and a wrong code fail and save nothing, the right code logs in, and the next command uses the saved login.
- Without sending the code the test fails (`Expected: 0 But was: 2`).
- Not tested: the prompt on a terminal (the tests have none).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
