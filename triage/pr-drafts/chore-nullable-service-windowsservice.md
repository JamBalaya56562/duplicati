Title: Enable nullable in Service and WindowsService

Part of #5166

Enables nullable reference types in the service wrapper and the Windows service, following the plan in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers.

- `Runner`: the started and stopped callbacks, the log callback and the secret arguments are optional, as their defaults already say. The server process is only set once it has started, so the wait loop and the ping read it through a local.
- `Main` of the Windows service no longer checks its arguments for `null`; the runtime passes an empty array, and the checks made every later use look possibly null.
- The folder of the running assembly falls back to an empty string, as in `PreloadSettingsLoader` and the other projects.
- The service manager calls take `null` where Windows accepts it.

Smaller changes in behaviour, without tests:
- If the server process cannot be started, or the wait starts before it, the wrapper reports a clear error instead of a null reference, and retries as before.

Both projects build with no new warnings, on master and on a merge with the other nullable branches. No unit test reaches these two projects. A run of the Windows service, installing it and checking that the server starts and answers, would cover them.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
