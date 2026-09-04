# Shared Overview

本知识库服务于长期维护多个 Cocos Creator 和 Unity 休闲游戏项目。

核心架构思想:

- 真实项目保留在 `/Users/zhangqiang/Desktop/work/`。
- 全局知识库只保存通用规则、模板、问题手册和项目差异。
- 每个项目的特殊事实只写入 project profile 或项目内文档。
- AI 工作时先读知识库和项目文档,再查代码。

## 分层

```text
User Request
-> Project Profile
-> Engine Rules
-> Module Rules
-> Recipe
-> Project Code
-> Verification
-> Knowledge Update Check
```

## 抽象边界

- `modules/`: 统一框架模块职责。
- `engines/`: Unity/Cocos 的引擎落地规则。
- `recipes/`: 高相似需求的实现流程。
- `issues/`: 重复问题的诊断和修复。
- `project-profiles/`: 单个项目的真实差异。

不要让 recipe 变成第二份模块文档。Recipe 只描述“怎么做”,模块文档描述“规则是什么”。

