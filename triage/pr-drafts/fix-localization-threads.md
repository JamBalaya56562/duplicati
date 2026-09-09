Title: Load the translations of several languages at the same time

The loaded translations are kept in a dictionary that was changed without a lock. The server translates each request to the language of the browser, so requests in different languages at the same time could fail with "Operations that change non-concurrent collections must have exclusive access". It is now a dictionary that several threads can use.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
