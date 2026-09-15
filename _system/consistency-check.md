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

先检查受影响真相源、直接引用它的 Skill/模板/recipe 和适用 profile。以下目录是候选范围,不是每次全量必读清单；发现跨模块或跨引擎影响时再扩展:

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

按文档类型回答适用项；路径事实等没有调用时序的内容可标为不适用。关键含义仍不明确时补充证据或更新已有 proposal。检查时也确认授权条件、局部阻塞范围和验证结束条件是否与 `shared/workflow.md` 一致。
