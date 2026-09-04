# Ads System

## Responsibility

负责激励视频、插屏、广告失败、广告回调和奖励发放边界。

## Default Rules

- 激励视频成功回调后才能发奖励。
- 插屏不应直接改变奖励状态,除非业务规则明确要求。
- 广告失败不发奖励。
- UI 层只发起广告请求和刷新状态,不要自己实现 SDK 细节。
- SDK 回调集中到广告 facade 或 Native 回调入口。

## Required Fields For New Ad Entry

- 入口 UI。
- 广告类型。
- 广告位或业务类型。
- 奖励类型。
- 奖励数量。
- 每日限制。
- 失败提示。
- 埋点。

## Verification

- 成功、失败、取消三条路径都可观察。
- 重复点击不会多发奖励。
- 页面关闭后回调不会打到已销毁 UI。

