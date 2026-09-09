Title: Use System.Text.Json for Backblaze B2

The web helper that the backends share can now read and write JSON with `System.Text.Json`, so the backends can move away from `Newtonsoft.Json` one at a time. Backblaze B2 is the first one. The other backends are not changed.

The options keep what a backend may rely on: the case of the names is ignored, numbers can be in strings, and characters such as `&` or `é` are not escaped.

The new tests compare the JSON of each request and read the replies, including errors, an empty body and a body that is not JSON. They pass with the code before and after this change. Not tested against a real B2 account.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
