Title: Use the Windows Credential Manager without a package

The secret provider for the Windows Credential Manager needs three Windows functions: read, write, and free the result. They are now declared directly, so the `Meziantou.Framework.Win32.CredentialManager` package (0.3 MB) is gone.

Reading, writing and overwriting work the same. Only error texts changed: an error from Windows now has its message instead of only its number, and a secret that is too long is reported with the limit in characters.

There were no tests for this provider, so they are added here. They pass with the package and without it. Each test uses a name of its own and removes it.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
