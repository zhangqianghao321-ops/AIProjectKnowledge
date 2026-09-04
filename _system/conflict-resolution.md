# Conflict Resolution

当新知识与旧知识冲突时,不要直接覆盖。

## 优先级

1. 用户本次明确指令。
2. 当前项目代码和运行事实。
3. 当前项目 `AGENTS.md` / `CLAUDE.md`。
4. 当前项目 `docs/`。
5. 本知识库 `project-profiles/`。
6. 本知识库 `modules/` 和 `engines/`。
7. 本知识库 `recipes/` 和 `issues/`。

如果高优先级内容只适用于当前项目,必须写入 project profile,不要改成 shared 规则。

## 冲突处理格式

创建 proposal 时使用:

```markdown
# Proposal: <title>

## Trigger
为什么发现这个冲突。

## Existing Rule
旧规则是什么,在哪个文件。

## New Evidence
新证据是什么,来自哪里。

## Conflict
冲突点。

## Impact
影响 shared / unity / cocos / project。

## Recommendation
建议如何处理。
```

