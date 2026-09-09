Title: Use System.Text.Json for the usage reports and the ServerUtil output

The usage reporter and `--json` in ServerUtil now write JSON with `System.Text.Json`. The usage reporter no longer references `Newtonsoft.Json`.

The tests that pin the output were written first and passed on the old code as well.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
