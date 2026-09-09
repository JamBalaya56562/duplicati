# Warn when an option has no effect because another option overrides it

Related to #1521

Follows #<PR of feat/option-needs-another-warning>, which added the warning for options that need another option. This adds the other shape: options that do nothing when another option is set as well.

| Option | Has no effect when this is also set | Why |
|---|---|---|
| `--throttle-disabled-backends` | `--throttle-disabled` | all throttling is already off |
| `--truncate-before-delete` | `--soft-delete-prefix` | the files are renamed, never deleted |
| `--restore-sparse-files` | `--restore-preallocate-size` | every block is written, so no holes are left |

The pairs are listed in `Options.OptionsOverriddenByAnother`, and the option check warns `The option --X has no effect when --Y is also set` when both are in effect. It is a warning, not an error.

Left out on purpose:

- `--throttle-disabled-backends` also does nothing when no throttle is set, but the server applies its own throttle without any option, so a warning would be wrong there.
- `--ftp-passive` and `--ftp-regular` are deprecated and already warn as such.
- `--run-skipped-on-ac-power` without `--disable-on-battery`: the scheduler removes these options before the engine sees them, and setting the first one in the server-wide settings for the jobs that use the second is a reasonable setup.

## Tests

`OptionOverriddenByAnotherTests` runs real backups: each pair gives exactly this warning, each option alone gives none, the overriding option turned off gives none, and every name in the list is a supported option. Without the new check in `Controller`, the three "together" cases fail. With it, these and the tests of the first part, `OptionsTests` and `CommandLineUnsupportedOptionTests` pass (85).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
