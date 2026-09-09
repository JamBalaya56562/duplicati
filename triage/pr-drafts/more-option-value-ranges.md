# Publish the ranges of more options

Part of duplicati/ngclient#126

#8165 published the range of `--backup-test-percentage` in the option metadata, and the review asked for the same on other options such as `--cpu-intensity`. This adds it to every option of `Options` whose accessor reads the value against fixed bounds:

| Option | Range | A value outside it |
|---|---|---|
| `--cpu-intensity` | 1 to 10 | is read as the nearest bound |
| `--restore-cache-evict` | 0 to 100 | is rejected |
| `--restore-test-sample-percent` | 0 to 100 | is rejected |
| `--keep-versions` | 0 or more | is read as 0 |
| `--retention-policy-minimum-versions` | 0 or more | is read as 0 |
| `--number-of-retries` | 0 or more | is read as 0 |
| `--backup-test-samples` | 0 or more | is read as 0 |
| `--concurrency-block-hashers` | 1 or more | is read as 1 |
| `--concurrency-compressors` | 1 or more | is read as 1 |
| `--concurrency-fileprocessors` | 1 or more | is read as 1 |
| `--sync-keep-snapshots` | 0 or more | is read as 0 |

An option with only a smallest value publishes no `Maximum`, which the JSON leaves out.

The bounds are constants used by both the definition and the accessor, so they cannot drift apart. Which values are accepted does not change. The documentation of `CommandLineArgumentRange` now says that, depending on the option, a value outside the range is rejected or moved to the nearest bound.

Options whose accessor checks nothing, such as the restore concurrency options, get no range, since the range only describes a check that is already made.

## Tests

- `OptionsTests`: for each option with two bounds, both bounds read back as given, and a value just outside is rejected, or for `--cpu-intensity` read as the bound. For each option with a smallest value, there is no `Maximum`, the smallest value and the one above it read back as given, and the one below it reads as the smallest.
- `ServerApiIntegrationTests.TheSystemInfoGivesTheRangesOfTheOptionsWithFixedBounds_Async`: `/api/v1/systeminfo` gives exactly these 12 ranges, the eight with only a `Minimum`, and no other option of the server or of a module has one.
- With the `Options.cs` of #8165, the new tests fail (no `ValueRange`), and so do the ones for the smallest values with the `Options.cs` of the first commit. With this change, `OptionsTests` and the system info tests pass (74).

🤖 Generated with [Claude Code](https://claude.com/claude-code)
