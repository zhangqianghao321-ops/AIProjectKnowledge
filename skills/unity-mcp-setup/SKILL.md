---
name: unity-mcp-setup
description: Diagnose or stabilize Unity MCP HTTP connectivity for a project when setup, timeout, fetch failure, or domain-reload recovery is the task.
---

# Unity MCP Setup

1. Read the target project's `AGENTS.md` or `CLAUDE.md` and matching `project-profiles/*.md`.
2. Read [`../../issues/unity/unity-mcp-usage.md`](../../issues/unity/unity-mcp-usage.md) completely; it is the canonical connection and recovery guide.
3. Obtain the endpoint and stable Node path from the project profile/configuration. Never copy a port from another project.
4. Keep Unity UserSettings, `.mcp.json`, and `.codex/config.toml` on the same host/port, using each client's required URL form.
5. Run the short preflight and obey the canonical one-reconnect stop condition. Treat direct HTTP tool results as authoritative.

Do not modify Unity project settings, packages, business code, or local authentication tokens unless the user separately authorizes them.
