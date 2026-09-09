Title: Enable nullable in the UnitTest project

Part of #5166

Enables nullable reference types in the UnitTest project, the last project in #5166, and removes the per-file `#nullable enable` lines that the project setting now covers.

- Option dictionaries are `Dictionary<string, string?>`, as the library APIs take them. Dictionaries passed to APIs that take non-nullable values (metadata, database options, secrets) stay `Dictionary<string, string>`.
- Fields set in `SetUp` are `null!`. Each `!` has a comment saying why the value is known, and tests that pass `null` on purpose say so.
- Test backends that wrap another backend now fail when it cannot be loaded, instead of failing later with a null reference.

The solution builds with no warnings. The test classes with changes that affect behaviour pass.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
