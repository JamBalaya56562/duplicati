Title: Use System.Text.Json for the reports and the result in the job log

The JSON reports, the reduced reports and the result stored in the job log are now written with `System.Text.Json`. The two projects no longer reference `Newtonsoft.Json`.

I compared the output of the old and the new code for all 33 result types, and for a real backup, list, test and restore. The data is the same, with these differences:

- A few properties are in another order.
- Characters outside the basic multilingual plane, such as emoji, are written as `\u` escapes.
- The callback of `--max-upload-per-run` is no longer written.

New tests pin the format.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
