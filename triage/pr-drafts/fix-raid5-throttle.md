Title: fix(raid5): apply the speed limits and the progress to a RAID 5 destination

## Summary
A RAID 5 destination ignored `--throttle-upload` and `--throttle-download`, with a warning that the destination type does not support them. The progress of a transfer did not move either.

The limits are only applied to streams. RAID 5 splits a file into parts with a parity first, and checks the parts of a download before it uses them, so it cannot use the one stream of the caller as RAID 0 does.

## Changes
- Add the optional interface `IStreamWrappingBackend`: the backend opens its own streams, and passes each of them through a function of the caller that applies the limits and the progress.
- Use it for the parts of a RAID 5 destination, when all of its destinations support streams. Otherwise the warning is still shown.
- The parts share one limit. The parity counts for it, as it is uploaded too.
- Add tests to `Raid5BackendTests`.

A rebuild of missing parts with `--raid5-rebuild` is still not limited, as it runs during a listing.

## Verification
- `dotnet test Duplicati/UnitTest/Duplicati.UnitTest.csproj --filter "FullyQualifiedName~Raid5BackendTests"`: all pass locally on Windows. The new test for the limits fails when the interface is turned off.
- The tests for RAID 0, the shared limits and the remote filename suffix pass locally on Windows.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
