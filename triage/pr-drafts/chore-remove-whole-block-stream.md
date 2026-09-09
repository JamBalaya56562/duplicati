Title: chore(encryption): remove the workaround for the SharpAESCrypt block bug

## Summary
SharpAESCrypt 3.0.0 dropped the end of data that was written in parts if it filled whole AES blocks. `WholeBlockStream` avoided this by passing on whole blocks only. Version 3.0.1 has the fix (duplicati/sharpaescrypt#2), so it is not needed anymore.

## Changes
- Remove `WholeBlockStream`.

## Verification
- `dotnet test Duplicati/UnitTest/Duplicati.UnitTest.csproj --filter "FullyQualifiedName~EncryptWhileWritingTests"`: all 12 pass locally on Windows with 3.0.1. With 3.0.0 and without the workaround, 3 of them fail, so they cover the bug.
- 76 other encryption tests pass locally on Windows.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
