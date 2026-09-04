# Source Evidence

## Purpose

本文件只记录该模式从哪里得到验证，用于追溯和行为对比，不是第二份业务真相。实施时以 `AIProjectKnowledge/modules/level-gated-cashout.md` 为准，目标项目事实优先于本参考。

## Reference Project

```text
Project: MarbleSortBalls
Published name: Marble Reward Sort
Path: /Users/zhangqiang/Desktop/work/MarbleSortBalls
Engine: Unity 2022.3.62f3
Evidence reviewed: 2026-09-02
```

## Canonical Project Documents

- `AGENTS.md`
- `docs/withdrawal-level-requirements-2026-08-26.md`
- `docs/withdrawal-popup-lanhu-2026-08-28.md`
- `docs/top-bar-cashout.md`
- `docs/native-bridge.md`
- `docs/finish-ui-reward-flow.md`
- `docs/config-pipeline.md`
- `docs/save-keys.md`

## Runtime Evidence

- `Assets/Project Files/CommonFoundation/Runtime/CashOut/WithdrawalFlow.cs`
- `Assets/Project Files/CommonFoundation/Runtime/CashOut/UserCash.cs`
- `Assets/Project Files/CommonFoundation/Runtime/CashOut/CashOutService.cs`
- `Assets/Project Files/CommonFoundation/Runtime/Native/NativeApi.cs`
- `Assets/Project Files/CommonFoundation/Runtime/Native/ReceiveEventManager.cs`
- `Assets/Project Files/Game/Scripts/UI/UIHome.cs`
- `Assets/Project Files/Game/Scripts/UI/Pop/PopWithdrawalLower.cs`
- `Assets/Project Files/Game/Scripts/UI/Pop/PopWithdrawalAvailable.cs`
- `Assets/Resources/Config/withdrawal_config.json`
- `Tools/config/WithdrawalConfig.xlsx`

## Verified Project Behavior Used By The Template

- 当前项目默认首次目标 `12`，在大关 `3/4` 降为 `8/6`，后续间隔 `10`。
- 到达目标大关时资格推进；资格推进与成功交易数量分离。
- Native 四参数使用本地货币、当前大关、最早未提现目标和下一目标。
- `showWithdrawCallBack` 以非空唯一 `transactionId` 结算；`amount` 被忽略。
- 新交易将 USD 余额、交易列表和兼容计数同批保存，之后发布状态并 ACK；重复 ID 仍 ACK。
- `canReceive` 在首个 `UIHome` 初始化后触发，并由进程内 guard 限制为每次 App 启动一次。
- 两个提现 Popup 已按 `1080x2160` 蓝湖稿实现，顶部目标、提现按钮和红点已有运行态证据。

## Intentional Generalizations

下列内容是用户在模板设计访谈中确认的通用化规则，不等同于当前项目原代码逐字复制：

- 降档由固定两个字段推广为可配置数组。
- 跳关或旧存档初始化时补齐全部已达到资格。
- 连续跨过多个降档节点时只展示一次最终降档结果。
- Skill 不携带 MarbleSortBalls C#、Prefab 或 `.meta`，只携带 PNG 临时视觉和接口规则。
- 通用模板不包含旧兼容的 `withdrawFail`、`withdrawCancel`，也不定义标准埋点。

## Known External Boundary

截至证据日期，MarbleSortBalls 的 Android 提现页、真实成功回调、ACK 和整包真机闭环仍需新包验证。Editor/Play Mode 证据不能替代该外部验证。
