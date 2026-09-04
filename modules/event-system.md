# Event System

## Responsibility

负责模块间通信,避免 UI、玩法、奖励、Native 之间直接强耦合。

## Default Rules

- 事件名集中定义。
- 事件监听和解绑必须成对出现。
- UI 层可以监听模块事件刷新显示。
- 业务核心状态不要只存在 UI 事件里。
- 事件 payload 要有明确字段。

## Cocos Rules

`chips` 使用 `EventCenter`:

```typescript
EventCenter.dispatchEvent(EventName.CHIP_SLOT_UPDATE, data);
EventCenter.on(EventName.CHIP_SLOT_UPDATE, this.OnSlotUpdate, this);
EventCenter.off(EventName.CHIP_SLOT_UPDATE, this.OnSlotUpdate, this);
```

## Unity Rules

Unity 项目可以使用 C# event、UnityEvent、状态机钩子或项目已有事件系统。不要为了统一而强行重构已有核心玩法。

## Verification

- 打开关闭 UI 后不会重复收到事件。
- 奖励、广告、弹窗关闭等关键事件有日志或可观察结果。

