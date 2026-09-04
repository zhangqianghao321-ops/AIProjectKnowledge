# Issue: Cocos Popup Conflict

## Scope

来自 `chips` 奖励流程。

## Symptoms

- 两个奖励弹窗同时触发。
- 后触发的奖励丢失。
- 弹窗关闭后 pending 奖励不再出现。
- 用延迟后偶发顺序错乱。

## Known Pattern

在 `chips` 中,宝箱奖励优先于目标进度奖励。

处理方式:

- 触发前做前瞻判断。
- 冲突时将目标进度奖励设为 pending。
- 宝箱奖励关闭后释放 pending。
- 如果前瞻判断不准,在 merge 末尾兜底释放。

## Fix Rule

弹窗冲突必须有明确优先级和释放路径,不要用固定延迟代替。

