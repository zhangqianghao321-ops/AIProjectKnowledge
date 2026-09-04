# Issue: Ads Callback And Reward

## Symptoms

- 看一次广告发两次奖励。
- 页面关闭后仍发奖励。
- 广告失败仍然发奖励。
- 回调触发多次。

## Common Causes

- UI 层直接注册 SDK 回调,没有解绑。
- 页面重复打开导致监听重复。
- 奖励发放没有 guard flag。
- 成功、失败、取消路径没有分清。
- Native 回调入口分散。

## Diagnosis

1. 搜索广告回调注册点。
2. 搜索奖励发放入口。
3. 检查 UI 生命周期解绑。
4. 检查是否有 request id、isClaiming、isRewardGranted。
5. 检查 Native 回调是否统一进入 facade。

## Fix Pattern

- SDK 回调集中到广告 facade。
- UI 只发起一次请求并等待结果。
- 成功回调后通过奖励入口发奖。
- 失败和取消不发奖。
- 发奖后立即标记已处理。

