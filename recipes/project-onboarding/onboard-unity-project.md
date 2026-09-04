# Recipe: Onboard Unity Project

## When To Use

用户给一个新的 Unity 项目,需要让 AI 自动识别、改造、瘦身、接基础包或商业化。

## Required Reading

读取 `issues/unity/unity-mcp-usage.md`，并从当前项目 profile/配置获取 MCP endpoint。本 recipe 不维护另一套端口或排障规则。

## Steps

1. 读取 `engines/unity/new-project-loop.md`。
2. 确认项目路径。
3. 按 `issues/unity/unity-mcp-usage.md` 完成 MCP preflight：`status` → `editor-application-get-state` → Console `Error`/`Exception`；记录项目 endpoint 与稳定 Node 路径。
4. 读取或生成项目 `AGENTS.md`。
5. 冻结基线。
6. 识别 Unity 版本、场景、核心脚本、Resources、Packages。
7. 梳理核心玩法闭环。
8. 建立 `docs/gameplay-architecture.md`。
9. 分析 UI、存档、配置、广告、Native、奖励能力。
10. 读取 `recipes/project-onboarding/slim-unity-project.md`,制定瘦身方案。
11. 按瘦身 recipe 分批执行并验证。
12. 更新 project profile 和知识库。

## Must Ask User

- 商业奖励规则。
- 蓝湖链接。
- SDK 账号、证书、包名。
- 无法验证的高风险删除。
