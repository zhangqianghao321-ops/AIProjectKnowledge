# Conflict Resolution

规则修改的准入遵循 [evolution-rules.md](evolution-rules.md)。区分行为授权与事实证据,不能以现存代码自动覆盖规范。

## 行为依据

首先遵守运行环境中更高优先级的系统和开发者指令。在此边界内,使用当前会话仍有效的用户指令与授权,再按当前项目 AGENTS/CLAUDE、项目 docs、知识库 project profile、module/engine、recipe/issue 的顺序处理项目规则。Skill 与模板引用真相源,不另设优先级。

用户既有决定仍适用时无需重新确认；授权与局部阻塞执行 [shared/workflow.md](../shared/workflow.md)。

## 事实依据

项目当前行为以适用的代码、资产配置和运行证据核实,文档可能描述目标行为或旧状态。发现实现与规范不符时记录差异,判断是待修复问题还是已有授权的项目例外；不能把违规实现视为新规范。

仅适用于某个项目的已验证差异记录在对应 profile,不推广为 shared 规则。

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
