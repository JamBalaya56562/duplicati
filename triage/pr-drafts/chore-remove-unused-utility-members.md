Title: Remove unused members of UrlUtility and CallContextSettings

Related to #5166

Found while enabling nullable in the Utility library (#PR-OF-chore/nullable-utility; open after it is merged).

- `UrlUtility.SystemBrowser` was always `null`, and `UrlUtility.ErrorHandler` was never set anywhere in the repository, so the browser fallback and the error messages never ran. The url that was passed along only for those messages is removed with them. A blank browser program still means the default browser.
- `CallContextSettings<T>` kept a set of the active contexts that was never read.

The solution builds with no new warnings, and `OpenUrlWithSecretTests`, the `TempFile` tests and `UtilityTests` pass locally (149 tests).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
