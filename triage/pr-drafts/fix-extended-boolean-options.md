Title: Read extended boolean options like the other options

All boolean options accept `true`, `1`, `yes` and `on`, and are set when they have no value. The extended options, such as `--s3-ext-forcepathstyle`, did not:

- Without a value, the option was ignored without a message.
- With a value such as `1`, `yes` or `off`, the operation failed with "String '1' was not recognized as a valid Boolean".

They are now read in the same way. The options of the secret providers use the same code.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
