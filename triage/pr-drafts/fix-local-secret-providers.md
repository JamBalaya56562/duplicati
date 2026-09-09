Title: Fix reading secrets from the environment and pass, and writing them to a file

- **Environment:** on Linux and macOS, two variables can differ only by case, such as `http_proxy` and `HTTP_PROXY`. Reading any secret then failed with "An item with the same key has already been added". The exact name is now preferred, and other casing still works.
- **pass:** a warning from `gpg` on the error output was reported as a failure, even when the secret was read. The exit code now decides, and the error output is part of the message.
- **File:** a secret that could not be written to the file was still kept in memory, so it looked stored until the program was restarted. The file was also emptied before the new content was encrypted. The content is now prepared first, and the secret is only kept when it was written.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
