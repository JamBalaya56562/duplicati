Title: Fix recipients and characters that were lost in the reports

- A mail recipient with a comma in the quoted name, such as `"Sample, Peter" <peter@example.com>`, was split in two, and `Sample` was used as a recipient of its own.
- With `--send-xmpp-to="first@example.com, second@example.com"`, the second recipient did not get the report because of the space.
- The HTTP report encoded the message in blocks of 2048 characters. An emoji on the edge of a block was replaced with two unknown characters.
- The logged SMTP conversation ended with a number of null characters.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
