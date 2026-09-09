Title: fix(restore): skip restored files with the legacy restore and --restore-all-files=unique

## Summary
With `--restore-all-files=unique`, a version skips the files whose content an earlier version has restored. This does nothing with `--restore-legacy`: every version restores all of its files again.

The legacy restore only recorded the files that were already in the target with the right content, not the files it had written itself.

## Changes
- Record the files that the legacy restore has written, once their hash is verified.
- With `--skip-restore-verification`, record a file if all of its blocks were written.
- A file that could not be restored is not recorded, so a later version still restores it.
- Add tests to `RestoreAllFilesTests`.

## Verification
- `dotnet test Duplicati/UnitTest/Duplicati.UnitTest.csproj --filter "FullyQualifiedName~RestoreAllFilesTests"`: all 17 pass locally on Windows, 2 of the 4 new cases fail without the fix.
- 109 other restore tests, including cases with `--restore-legacy`, pass locally on Windows.
- Not tested on Linux or macOS.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
