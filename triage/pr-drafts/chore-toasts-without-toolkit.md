Title: Show Windows toasts without the notifications toolkit

`Microsoft.Toolkit.Uwp.Notifications` is archived. It also needs the Windows 10 target framework, which adds the .NET projection of the Windows Runtime (`Microsoft.Windows.SDK.NET.dll`, 23.6 MB) to every Windows package. The toasts were the only use of both.

The notifier now calls the Windows Runtime through its COM interfaces and registers the AppUserModelID and the click handler itself. Both have the same values as before, so the notification settings a user has made for Duplicati in Windows stay in effect. The toasts are now named "Duplicati" and have the Duplicati icon.

The output of the WindowsModules project goes from 42.9 MB to 16.7 MB, about 6.7 MB less in a compressed package.

Tested on Windows 11: a toast was shown without the old libraries, and activating it from another process reached the callback. New unit tests cover the activation and messages with characters that XML does not allow.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
