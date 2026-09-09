# Warn about report options without a destination, but not server-wide ones

Fixes #1521

The last of three steps for #1521, after #<PR of feat/option-needs-another-warning> (options that need another option) and #<PR of feat/option-overridden-warning> (options another option overrides).

## Report options without a destination

A report module does nothing without a destination, so all its other options have no effect without one. A module can now say which of its options turn it on, with the new optional interface `IOptionActivatedModule`, and the option check warns about the module's other options when none of these is set:

| Module | Turned on by |
|---|---|
| Mail | `--send-mail-to` |
| XMPP | `--send-xmpp-to` |
| Telegram | `--send-telegram-channel-id` |
| HTTP | one of `--send-http-url`, `--send-http-form-urls`, `--send-http-json-urls` |
| HTTP status report | `--http-report-status-url` |
| Prometheus | one of `--prometheus-textfile`, `--prometheus-pushgateway-url` |

A module that does not say (an empty list, the default in `ReportHelper`) is not checked, so other `ReportHelper` subclasses keep working. Options that several parts declare on purpose (`Options.KnownDuplicates`) are left out.

## Server-wide settings

The server-wide settings are applied to every job. Keeping the mail server in the server-wide settings and setting the recipient in some jobs is a reasonable setup, and it would make the other jobs warn on every run. The server now passes the internal option `options-from-server-settings` with the names of the options that have their value from the server-wide settings only (neither the job nor the run sets them). None of the warnings about options without effect is given for those, from any of the three steps. Such a value still counts as set for the options that need it, and an option the job sets is still warned about when a server-wide value overrides it. The option is set where the job is run, not in `ApplyOptions`, so it does not end up in an exported command line.

## Left out of #1521

- Options whose effect depends on the destination or the server at run time: `--ftp-absolute-path` and `--ftp-relative-path`, the bucket creation options of S3 and Google Cloud Storage, `--quota-warning-threshold`, `--repair-refresh-lock-info`, and the server's `--register-remote-control` options.
- Options that depend on the operating system or the kind of source: `--hardlink-policy`, `--prevent-empty-source`.
- Options that already stop with an error (`--restore-all-files` without `--restore-path`, an S3 KMS key without `aws:kms`), or already warn: deprecated options such as `--ftp-passive`, and the options of a parity module when no `--parity-module` is chosen, which are reported as unsupported.
- `--throttle-disabled-backends` without a throttle: the server applies its throttle without an option.
- `--run-skipped-on-ac-power` without `--disable-on-battery`: the scheduler removes both before the engine sees them, and the first in the server-wide settings with the second in some jobs is a reasonable setup.

## Tests

`OptionActivatedModuleTests`:

- an option of each of the six modules without its destination gives exactly the expected warning, and with a destination (a local Prometheus text file) gives none;
- values from the server-wide settings give no warning, still count as set for the options that need them, and do not hide an override of an option the job sets;
- `Runner.GetOptionsFromServerSettings` passes only the server-wide options that neither the job nor the run sets;
- a parity option without a parity module is reported as unsupported, as before.

With the `Controller` of the previous step, the six module cases and the server-wide case fail (7). With this change, these and the existing tests of the report modules, the option warnings and the runner options pass (260). The line in `Runner` that sets the option for a run is not covered by a test.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
