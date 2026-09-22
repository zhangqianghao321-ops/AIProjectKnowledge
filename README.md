# AIProjectKnowledge

这是一个面向 Cocos Creator 和 Unity 项目的 AI 可执行知识库。

目标不是保存普通笔记,而是让 AI 在后续开发中能够:

- 先理解项目和统一框架,再改代码。
- 复用高相似需求的实现 recipe,减少重复描述。
- 记录跨项目反复出现的问题和修复模式。
- 在任务结束后谨慎更新知识库,但不让规则互相冲突。

## 使用原则

1. 项目代码放在 `/Users/zhangqiang/Desktop/work/`。
2. 本知识库放在 `/Users/zhangqiang/Documents/AIProjectKnowledge/`。
3. `/Users/zhangqiang/Desktop/work/AGENTS.md` 只作为 workspace 入口,让该目录下项目发现本知识库。
4. 进入具体项目工作时,先读项目内 `AGENTS.md` / `CLAUDE.md`;再读本知识库 `AGENTS.md` 和对应 project profile。
5. 通用执行规则统一在 [shared/workflow.md](shared/workflow.md)；模块合同在 `modules/`，引擎约束在 `engines/`，操作步骤在 `recipes/`，诊断证据在 `issues/`。
6. 具体项目差异写在 `project-profiles/`。
7. 不确定、存在冲突风险、证据不足的内容先写入 `inbox/proposals/`,不要直接污染稳定文档。
8. 可复用 Skill 放在 `skills/`；它只负责路由和执行约束，业务真相仍在 `modules/`，操作步骤仍在 `recipes/`。未全局安装的 Skill 由用户显式提供 `SKILL.md` 路径后使用。

## 第一版模板项目

- Cocos Creator 模板项目: `/Users/zhangqiang/Desktop/work/chips`
- Unity 模板项目: `/Users/zhangqiang/Desktop/work/Funny-Jam-master`
- Cocos 通用框架模板: `/Users/zhangqiang/Desktop/work/cocos_game_framework_3.8`

## 复用工作方案

新项目按 [共享工作流接入](recipes/project-onboarding/adopt-shared-workflow.md) 完成适配和试点，入口使用 [项目模板](templates/project-agents-template.md)。知识库更新不会自动为所有游戏仓库安装共享发布工具。文档导航与历史提案状态见 [索引](index.md)。
