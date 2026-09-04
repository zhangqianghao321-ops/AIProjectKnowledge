# Consistency Check

稳定文档更新前必须执行本检查。

## 范围检查

- Shared: 跨 Unity 和 Cocos 都成立。
- Engine: 只对 Unity 或 Cocos 成立。
- Module: 框架模块真相源。
- Recipe: 某类需求的操作步骤。
- Issue: 问题诊断和修复手册。
- Project Profile: 某个项目的差异和特殊规则。

如果不能明确范围,不要更新稳定文档,写入 `inbox/proposals/`。

## 冲突检查

检查新内容是否与这些文档冲突:

- `modules/*.md`
- `engines/*/*.md`
- `recipes/**/*.md`
- `project-profiles/*.md`

冲突类型:

- 同一动作有两个入口。
- 同一模块有两个负责人。
- 通用规则覆盖了项目特殊规则。
- recipe 绕过了模块真相源。
- issue 的修复方式改变了稳定架构。

## 歧义检查

稳定规则必须回答:

- 谁负责?
- 入口在哪里?
- 何时调用?
- 何时禁止?
- 失败怎么处理?
- 验收怎么看?

无法回答时,补充前置条件或降级为 proposal。

