# Update Policy

知识库更新必须谨慎、可追踪、无歧义。

## 更新前检查

更新任何稳定文档前,先回答:

1. 是否已有 canonical document?
2. 这是 shared、engine、module、recipe、issue 还是 project-profile?
3. 新内容是否和已有规则冲突?
4. 证据来自哪里: 用户说明、项目文档、代码、运行结果?
5. 是否会误导其他项目?
6. 是否存在尚未被有效授权覆盖的必要用户决定? 按 `shared/workflow.md` 判断。

## 写法要求

稳定知识必须写成可执行指导。

禁止缺少条件和动作的模糊指令,例如只写“看情况处理”。规则应说明适用条件、责任、动作和失败处理。

诊断和事实记录允许“可能”“通常”等不确定表述,但应说明证据范围、未知部分和核实办法；不得为了消除这些词而把假设写成事实。

如果存在例外,必须写清:

- Default
- Exception
- Required Action
- Example

示例:

```text
Default:
Runtime UI must be opened through UIManager.

Exception:
Editor-only debug windows may instantiate UI directly inside editor code.

Required Action:
If a runtime feature needs a new UI, register it before opening.
```

## 更新后检查

完成更新后必须:

- 更新 `_system/changelog.md`。
- 检查 `index.md` 是否需要新增入口。
- 检查是否和 project profile 冲突。
- 在最终回复中说明稳定文档是否被修改。
