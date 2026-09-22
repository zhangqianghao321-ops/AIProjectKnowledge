# Recipe: Onboard Unity Project

## When To Use

用户给一个新的 Unity 项目,需要让 AI 自动识别、改造、瘦身、接基础包或商业化。

仅在首次接管或用户明确要求完整改造时执行本流程。日常局部需求按 [统一流程](../../shared/workflow.md) 选择必要步骤，不自动重复基线、瘦身或基础包接入。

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
10. 若本次范围包含瘦身，读取 `recipes/project-onboarding/slim-unity-project.md`,制定瘦身方案。
11. 在已授权瘦身范围内按瘦身 recipe 分批执行并验证。
12. 更新 project profile 和知识库。

## 必要信息缺口

按 [授权与信息缺口](../../shared/workflow.md#授权与信息缺口) 判断。商业规则、设计链接、SDK 信息先复用有效授权和项目事实；只有影响结果且无法自行确定的缺口才询问，不因主题重复确认。高风险删除缺乏证据时暂停该删除并继续独立工作。
