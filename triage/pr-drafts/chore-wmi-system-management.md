Title: Use System.Management for WMI

This replaces `Microsoft.Management.Infrastructure`, which #7244 introduced, with `System.Management`. It keeps the main point of that change, which was to stop using `wmic.exe`.

`Microsoft.Management.Infrastructure` is the newer design, but its last stable release is 3.0.0 from November 2023. `System.Management` is part of .NET and gets a release with each .NET update. It is also installed already, as a dependency of the Google libraries, so this removes one dependency (0.3 MB).

- The queries and the method calls are the same as before.
- `System.Management` has only a stub in the default output, with the Windows implementation in `runtimes/win`. `WindowsModules.Runtime.targets` now copies those files too, because a build with `-r win-x64` got the stub. The release uses `dotnet publish`, which already picks the right file.

Tested on Windows 11 with Hyper-V: the list of machines and files, the parent disks, the error messages, the volumes and the power state are the same with both libraries. Restored machines, one with a chain of three disks and one with two checkpoints, were registered as a copy and in the original location. A shadow copy was created, read and deleted. Not tested on Windows Server or with a battery.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
