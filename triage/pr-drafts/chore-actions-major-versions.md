Title: Update setup-dotnet, setup-node and stale to their latest major versions

- `actions/setup-dotnet` v5 → [v6](https://github.com/actions/setup-dotnet/releases/tag/v6.0.0)
- `actions/setup-node` v6 → [v7](https://github.com/actions/setup-node/releases/tag/v7.0.0)
- `actions/stale` v10 → [v11](https://github.com/actions/stale/releases/tag/v11.0.0)

The new versions move to ES modules and update their dependencies. They run on Node 24 as before, and every input the workflows use still exists. setup-node v7 no longer sets a dummy `NODE_AUTH_TOKEN`, which no workflow here uses.

The checks of this pull request run setup-dotnet and setup-node. The stale workflow only runs on its schedule, so its first run after the merge is the first test of v11.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
