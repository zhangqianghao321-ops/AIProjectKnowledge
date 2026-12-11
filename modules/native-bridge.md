# Native Bridge

## Responsibility

负责游戏与 Android/iOS 原生层交互。

## Default Rules

- Native -> Game 回调必须进入统一入口。
- 统一入口只做解析、校验、分发,不要写复杂业务。
- 非真机环境必须有 mock 或 fallback。
- Native 入口和方法名必须写入 project profile。

## Unity Rules

- 新通用基础包默认 Native 回调入口为 `ReceiveEventManager`。
- Unity -> Native 通过 facade,不要在业务 UI 散落平台调用。

## Specialized Contracts

- Native Bridge 负责平台传输、统一 receiver 和回调分发；业务字段含义由专项模块负责。
- 关卡资格型提现的 `canReceive`、`showWithdraw`、`showWithdrawCallBack` 和 `ackWithdrawCallBack` 合同以 `modules/level-gated-cashout.md` 为唯一真相源，本模块不复制该状态机。

## Cocos Rules

- `chips` 的 Android facade 是 `NativeApi`。
- 原生类名记录在 project profile。
- Cocos 编辑器预览使用 `SimulationMgr` 或等价模拟。

## Related Issues

- Unity IL2CPP Release 中 Native 已打印 callback、Game 未扣款或未 ACK：见 [Release 提现回调解析失败复盘](../issues/unity/il2cpp-release-withdraw-callback-deserialization.md)，先核对实际接收、日志可见性及反射类型保留；业务协议仍由专项模块定义。

## Verification

- 编辑器环境不会因为 Native 缺失报错阻断。
- 真机回调能被统一入口记录和分发。
