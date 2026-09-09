Title: Remove the unused FileArchiveDirectory class

Related to #5166

`FileArchiveDirectory` in the Compression library exposed a folder as an archive for debugging. A search of the repository finds nothing that creates it, and the solution builds with no new warnings without it.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
