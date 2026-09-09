## Summary
For #6767, which is closed.

A write the SMB server refuses reports no bytes written. When the byte counts were compared first, a refused write was reported as "difference between bytes read and bytes written" instead of with the status the server gave, such as `STATUS_IO_TIMEOUT`. https://github.com/duplicati/duplicati/commit/77224c22cda03623198aa4e3d74b54980fe6452d checks the status first. This PR only adds tests that keep it that way.

## Testing
- New `SMBShareConnectionWriteFailureTests`, with no network (the file store is a proxy that answers writes with a fixed status and byte count):
  - `AWriteTheServerRefusesIsReportedWithItsStatus`: a refused write is reported with its status.
  - `AShortWriteIsReportedAsADifference`: a successful write of fewer bytes is still reported as a difference.
- With the order of the checks put back as before 77224c22, the first test fails. On master both pass.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
