# Warn when an option has no effect without another option

Related to #1521

Some options only do something together with another option, and their help text says so, but setting one alone went by without a word. The option check now warns about these:

| Option | Has no effect unless |
|---|---|
| `--retention-policy-minimum-versions` | `--retention-policy` |
| `--deleted-files` | `--changed-files` |
| `--sync-snapshot-disable-hardlinks` | `--sync-snapshot-folders` |
| `--sync-keep-snapshots` | `--sync-snapshot-folders` |

The pairs are listed in `Options.OptionsThatNeedAnother`, so more can be added in one place. The check warns only when the option is set to a value that changes anything (not empty, not its default, or a boolean that is on) and the option it needs is not. It is a warning, not an error, so a saved job with such a combination keeps running, and the warning is `The option --X has no effect unless --Y is also set`.

Left out on purpose:

- `--restore-all-files` already stops the restore when `--restore-path` is missing.
- `--disable-throttle-backends` and `--restore-sparse-files` depend on an option being *absent* (or on any one of several throttle options), which does not fit the "needs another option" shape.

This is the first of three steps for #1521. The next adds the "needs any one of" and "has no effect together with" shapes for the options above and a few more, and the last lets modules declare the options that only work together with their main option (such as the mail and HTTP report options), and closes the issue.

## Tests

`OptionNeedsAnotherTests` runs real backups through the controller:

- each of the four options alone gives exactly this one warning, naming both options;
- each together with the option it needs gives none (`--sync-snapshot-folders` once as `true` and once without a value);
- the options at their defaults give none;
- every name in the list is a supported option, so a misspelled name cannot silently never warn.

Without the new check in `Controller`, the four "alone" cases fail and the rest pass. With it, all 10 pass, together with `CommandLineUnsupportedOptionTests` and `OptionsTests` (77).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
