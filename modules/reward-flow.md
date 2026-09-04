# Reward Flow

## Responsibility

负责奖励计算、奖励领取、奖励弹窗、广告奖励回调、弹窗冲突和重复发奖保护。

## Default Rules

- 奖励发放必须有单一入口或可追踪入口。
- 广告失败不发奖励。
- 重复点击要有防抖或状态保护。
- 弹窗冲突必须用队列、优先级或明确释放路径解决。
- 奖励弹窗关闭后触发的后续流程必须有事件衔接。

## Cocos Template: chips

`chips` 的奖励系统有三个重要事实:

- 合成宝箱奖励由 `MergeBoxMgr`、`MergeRewardMgr`、`ItemBox` 和弹窗配合。
- 目标进度奖励转盘由 `TargetProgressHint`、`PopTargetReward`、`PopReward` 处理。
- 宝箱奖励优先于目标进度转盘;如果同时触发,目标进度奖励进入 pending,等待宝箱奖励关闭后释放。

稳定约束:

- 跨边界判定避免宝箱弹窗重复触发。
- spine 播放期间新的合成飞行事件不能启动第二次 spine。
- BWM 分支也必须调用 `MergeRewardMgr.onMerge`,否则和目标进度奖励重合时会漏宝箱进度。

## Unity Template

Unity 新项目奖励流程应通过 `RewardFlow` 或等价模块接入玩法 adapter。奖励、广告、弹窗不得直接侵入核心玩法。

## Verification

- 广告成功只发一次奖励。
- 广告失败不发奖励且按钮可重试。
- 同一事件触发多个弹窗时顺序稳定。
- 关闭前一个弹窗后 pending 弹窗能释放。

