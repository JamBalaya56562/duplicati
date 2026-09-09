Title: Use System.Text.Json for the other backends that share the web helper

Box, OneDrive and SharePoint, Jottacloud and Google now read and write JSON with `System.Text.Json`, like Backblaze B2. Dropbox and OpenStack already did, except for what they read through the shared helper. That was the last use of `Newtonsoft.Json` there, so the helper no longer has a choice of library.

- A value that can be null, such as the size of a file in Box or the quota in OneDrive, is now nullable.
- A string can still be sent as a number, such as an id.
- The names in lower case are gone from the enums for Microsoft Graph, as the case is ignored now.

The new tests compare the JSON of the requests and read the replies, including missing values, errors and replies that are not JSON. They pass with the code before and after this change. Not tested against real accounts.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
