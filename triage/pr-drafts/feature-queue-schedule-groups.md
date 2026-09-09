# Move a schedule for several backups on when all its runs finish

Part of #2775

Part of step 4 of the plan in #2775, after #<speed limits>. It needs #<tag lookup fix>, as a schedule for tags found no backups before it.

A schedule that runs several backups by tag was moved on when the last run it queued finished. While tasks ran one at a time, that run always finished last. When tasks run together, it can finish first, and the schedule was then moved on while its other runs were still going.

Now the scheduler counts the runs of the group. It moves the schedule on when the last of them has finished, been removed from the queue, or been skipped as no longer scheduled. A schedule for one backup works as before.

Checked on Windows, with the tag lookup fix applied:
- `SchedulerTagGroupTests.TheScheduleWaitsForEveryRunWhenTheLastQueuedRunFinishesFirst` fails on the old scheduler: the schedule moves on a day while the first run still goes. It passes after the change.
- `SchedulerTagGroupTests.TheScheduleMovesOnWhenTheLastRunOfTheGroupFinishesLast` passes on both, so the order of one task at a time still works.
- 251 scheduler and queue tests pass. No new warnings in the changed files.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
