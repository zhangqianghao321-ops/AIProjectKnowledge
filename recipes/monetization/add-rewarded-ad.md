# Recipe: Add Rewarded Ad Entry

## When To Use

需要在 UI 中增加激励视频入口,观看成功后发放奖励。

## Inputs Needed

- 入口所在 UI。
- 广告业务类型或广告位。
- 奖励类型。
- 奖励数量。
- 每日限制或冷却。
- 成功、失败、取消表现。
- 埋点要求。

## Steps

1. 读取 `modules/ads-system.md`。
2. 读取 `modules/reward-flow.md`。
3. 找到项目广告 facade。
4. 在 UI 中增加按钮和防抖状态。
5. 点击时调用广告 facade,不要直接调用 SDK。
6. 成功回调中通过奖励入口发奖。
7. 失败或取消不发奖,按钮保留可重试。
8. 页面销毁后回调不得访问已销毁 UI。
9. 记录次数、冷却和埋点。

## Checklist

- 成功只发一次。
- 失败不发奖励。
- 连点不会多发。
- 关闭页面后回调安全。
- 奖励发放后 UI 刷新。

