# Module Map

## 通用模块

| Module | Truth Source | Responsibility |
| --- | --- | --- |
| UI System | `modules/ui-system.md` | HUD、Popup、Layer、UI 生命周期 |
| Resource System | `modules/resource-system.md` | 资源注册、加载、缓存、释放 |
| Config System | `modules/config-system.md` | 配置表加载和只读访问 |
| Session System | `modules/session-system.md` | 启动用户上下文、存档命名空间、语言和国家上下文 |
| Event System | `modules/event-system.md` | 模块间通信和事件生命周期 |
| Save System | `modules/save-system.md` | 本地存档封装、默认值、迁移 |
| Reward Flow | `modules/reward-flow.md` | 奖励计算、领取、弹窗冲突 |
| Level Progression | `modules/level-progression.md` | 配置化大关/关内关、推进、存档恢复和进度 adapter |
| Level-Gated CashOut | `modules/level-gated-cashout.md` | USD 余额、大关资格、降档、复提目标和 Native 提现事务 |
| Ads System | `modules/ads-system.md` | 激励视频、插屏、失败处理 |
| Native Bridge | `modules/native-bridge.md` | Native 调用和回调入口 |

## 引擎落地

Unity:

- 单主场景。
- 统一主 Canvas。
- UGUI UIManager 分层。
- 新通用基础包默认使用 `PlayerPrefs` 封装为 `ProjectPrefs`。
- Native 回调入口为 `ReceiveEventManager`。

Cocos:

- 启动入口为 `Launcher`。
- 初始化通过 Loading Step 管线。
- 用户上下文必须在用户数据和玩法数据读取前完成。
- UI 通过 `UIManager` 打开、关闭、缓存。
- 配置通过 `ClientConfig` 加载。
- 本地数据通过 `StorageManager`。
