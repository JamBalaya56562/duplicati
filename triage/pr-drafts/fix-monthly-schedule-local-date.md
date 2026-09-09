Title: Keep the local date and time of a schedule

Two kinds of schedules moved to another time and stayed there:

- A daily backup at 02:30 in New York or Berlin ran at 01:30 on the day daylight saving time starts, as 02:30 does not exist on that day, and then at 01:30 every day after it.
- A monthly backup on the 31st ran on the 28th after February, in every month.

Days, weeks, months and years are now added to the local date and time of the schedule. A run in the skipped hour is moved later, so 02:30 becomes 03:30 on that day, and the next run is at 02:30 again. A run on a day that the month does not have is on the last day of that month, and the next one is on the 31st again.

Only the next time is stored for a schedule. When that run is a moved one, the original day and time are stored with it, as `MovedFrom=31T02:30:00@<time of the run>` in the existing `Rule` field, and removed again after the run. They are only used for that run, so they are ignored when the time is edited. Saving a job without `Rule` keeps its value, as for the other fields of a schedule. The database schema is not changed.

A schedule that has already moved keeps its new time, as the original one was not stored. It has to be set again.

I ran a real server with a simulated clock across both changes. With a daily schedule at 02:30 in New York, it ran at 02:30, 03:30, 02:30 and 02:30 from March 8 to 11, and `master` at 02:30, 01:30, 01:30 and 01:30. With a monthly one on January 31, it ran on February 28, March 31 and April 30, and `master` on February 28, March 28 and April 28.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
