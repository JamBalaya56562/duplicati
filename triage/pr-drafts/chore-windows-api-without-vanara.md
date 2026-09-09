Title: Call the Windows API directly instead of through Vanara

Vanara declares most of the Windows API, but only two small parts of the code used it: the access to disk devices, and enabling the backup privilege. They now declare the few functions they call.

This removes four packages, and 3.6 MB from the Windows packages.

Reading was compared before and after with a mounted ISO file: the size, the sector size, and aligned and unaligned reads are the same. The tests for the privilege pass. Writing to a disk needs administrator rights and was not run locally; the disk image tests in the CI cover it.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
