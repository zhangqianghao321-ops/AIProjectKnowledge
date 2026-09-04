---
status: active
engine: unity
project_path: /Users/zhangqiang/Desktop/work/unity_jam
last_updated: 2026-09-04
confidence: high
---

# unity_jam

## Stable Project Facts

- Project path: `/Users/zhangqiang/Desktop/work/unity_jam`.
- Unity: `2022.3.62f3`.
- Unity MCP package: `com.ivanmurzak.unity.mcp` `0.82.4`.
- Unity MCP transport: streamable HTTP at `http://localhost:21886`.
- Stable CLI runtime on this machine: `/opt/homebrew/bin` Node 22.

## Configuration Entry Points

- Project MCP client: `.mcp.json` uses `http://localhost:21886/mcp`.
- Codex project config: `.codex/config.toml` uses base URL `http://localhost:21886`.
- Unity Editor local config: `UserSettings/AI-Game-Developer-Config.json` uses base host `http://localhost:21886` and `streamableHttp`.
- Project troubleshooting skill: `.agents/skills/unity-mcp-setup/SKILL.md`.

The three entries must keep the same host/port. Do not copy the port into another project profile, and do not copy the UserSettings authentication token.

## Verified Probe

- 2026-09-04: explicit Node 22 `status --url http://localhost:21886` connected successfully and identified the correct project.
- Direct `editor-application-get-state` returned structured success: Editor not playing, paused, compiling, or updating.
- Direct Console `Error` and `Exception` queries both returned structured success. Exceptions were empty; Error logs contained existing `NativeApi.showWithdrawPage` compile failures, so MCP connectivity was healthy but project compilation was not green at that snapshot.

## Knowledge Sources

- `/Users/zhangqiang/Desktop/work/unity_jam/AGENTS.md`
- `/Users/zhangqiang/Desktop/work/unity_jam/.mcp.json`
- `/Users/zhangqiang/Desktop/work/unity_jam/.codex/config.toml`
- `/Users/zhangqiang/Desktop/work/unity_jam/UserSettings/AI-Game-Developer-Config.json`
- `/Users/zhangqiang/Desktop/work/unity_jam/Packages/manifest.json`
- `/Users/zhangqiang/Desktop/work/unity_jam/ProjectSettings/ProjectVersion.txt`
