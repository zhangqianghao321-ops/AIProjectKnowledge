# Issue: Unity MCP Usage

## Scope

Unity 项目使用 `com.ivanmurzak.unity.mcp` 和 `unity-mcp-cli` 时的连接稳定化与误报诊断。具体端口属于 `project-profiles/` 中的项目事实，不得从一个项目复制到另一个项目。

## Canonical Rule

Unity Editor 与所有 AI 客户端必须指向同一个 HTTP host/port。不要假设当前会话已注册 Unity MCP 原生工具；可以用项目配置的 `unity-mcp-cli` 直连验证。服务是否可用以直接 HTTP 工具调用结果为准，`status` 和进程检查只是辅助证据。

## Runtime And Configuration

- `unity-mcp-cli` 需要 Node `^20.19.0 || >=22.12.0`；项目机器上推荐显式选择一个稳定 Node 22，避免 shell PATH 命中旧 Node。
- Unity Editor：`UserSettings/AI-Game-Developer-Config.json` 保存基础 host/port 和 `streamableHttp`。UserSettings 是机器本地配置，不手工复制 token。
- MCP 客户端：项目 `.mcp.json` 使用同一 host/port 的 `.../mcp` URL。
- Codex：项目 `.codex/config.toml` 使用同一 host/port 的 base URL，并显式设置 enabled/startup/tool timeout。

三层的 URL 格式可按客户端要求区分 base URL 与 `/mcp` path，但 host/port 必须一致。

## Fast Preflight

每个轻量探测设置约 15 秒上限：

1. 运行 `status`，确认 CLI 读取的项目与 endpoint。
2. 直接调用 `editor-application-get-state`，确认 Editor 主线程可响应，并读取 Play/编译/刷新状态。
3. 直接调用 `console-get-logs`，分别查询 `Error` 和 `Exception`。

```bash
PATH=/opt/homebrew/bin:/usr/bin:/bin /opt/homebrew/bin/npx -y unity-mcp-cli@latest status --path /path/to/project --timeout 15000
PATH=/opt/homebrew/bin:/usr/bin:/bin /opt/homebrew/bin/npx -y unity-mcp-cli@latest run-tool editor-application-get-state --path /path/to/project --input '{}' --timeout 15000
```

Node 绝对路径是 Homebrew Apple Silicon 的已验证示例；其他机器应在 profile 中记录自身稳定 Node 路径。

## Failure Recovery And Stop Condition

1. 一次 preflight 失败后，检查 profile 中的端口是否监听，并用 `--url` 绕过配置自动发现做一次直连工具调用。
2. 端口与直连仍失败时，在 Unity MCP 面板 Stop → Start 一次，然后重做短 preflight。
3. 仍失败就停止该连接的自动重试，保留已取得的 status、端口、直连和 Console 证据；无法取得的证据标明原因,不为补齐证据继续重试。不连续长等待，不先重启 Unity。按 `shared/workflow.md` 继续不依赖 MCP 的已授权工作。

C# 编译或域重载会暂时中断连接。编译结束后先重做短 preflight；直接工具已恢复就不重启 server 或 Editor。

## Known False Signals

- shell/沙箱报 `fetch failed` 可能是客户网络边界，不等同于 Unity MCP 宕机。
- `status` 可能因 Unity 安装路径的大小写、启动器路径或进程匹配误报 Editor 不存在。
- Unity `ImportWorker` 是资源导入工作进程，不能当作主 Editor 或 MCP 存活证据。
- 进程存在只能证明程序在运行，不能证明 MCP 主线程工具可调用。

## Verification

- 三层配置的 host/port 一致。
- `editor-application-get-state` 返回 structured success。
- Console `Error`/`Exception` 查询本身返回 structured success；日志中的产品/编译错误应另行处理，不得与 MCP 连接失败混为一件事。
- 连接配置变化、域重载或连接失效后执行短 preflight；成功结果可复用,不因普通业务编辑或多份清单重复执行。
