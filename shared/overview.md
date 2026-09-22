# Shared Overview

本知识库服务于长期维护多个 Cocos Creator 和 Unity 休闲游戏项目。

核心架构思想:

- 真实项目保留在 `/Users/zhangqiang/Desktop/work/`。
- 全局知识库只保存通用规则、模板、问题手册和项目差异。
- 每个项目的特殊事实只写入 project profile 或项目内文档。
- AI 工作时先读知识库和项目文档,再查代码。

## 分层

入口读取项目约束与 [知识库入口](../AGENTS.md)，依据 [冲突规则](../_system/conflict-resolution.md) 处理优先级。执行由 [统一流程](workflow.md) 约束，按任务读取 profile、engine、module，再通过 recipe 实施和验证。此处是阅读路由，不是让 profile 覆盖用户授权。


## 抽象边界

- `shared/`: 跨项目执行与编码规则，工作流只维护一份。
- `modules/`: 统一框架模块职责。
- `engines/`: Unity/Cocos 的引擎落地规则。
- `recipes/`: 高相似需求的实现流程。
- `issues/`: 重复问题的诊断和修复。
- `project-profiles/`: 单个项目的真实差异。

不要让 recipe 变成第二份模块文档。Recipe 只描述“怎么做”,模块文档描述“规则是什么”。

