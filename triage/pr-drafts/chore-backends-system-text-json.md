Title: Use System.Text.Json in the Tahoe-LAFS, Rclone and command line backends

These three backends only read JSON, and now do it with `System.Text.Json`. Their references to `Newtonsoft.Json` are gone.

Files and folders are read as before. Text after the list is still ignored (rclone writes some with `--progress`), and a list command may still leave a comma after the last file or put numbers in quotes.

Two things differ for the command line backend: a size with decimals (`12.0`) and `IsDir` in quotes are no longer accepted. The error names the output of the command.

New tests cover the listings of all three. Not tested against a real Tahoe-LAFS server or with a real rclone.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
