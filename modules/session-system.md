# Session System

## Responsibility

负责启动时获取用户上下文,建立本地数据命名空间,并为语言、国家、渠道、包体状态和用户态模块提供只读上下文。

本模块不是账号登录系统。

## Contents

| Content | Purpose | Owner |
| --- | --- | --- |
| `SessionContext` | 保存 `userId`、语言、国家、渠道、包名、包体状态和来源 | Session System |
| `SessionProvider` | 从 Native、Editor、Web 或 Mock 获取原始上下文 | Session System |
| Context validation | 校验字段、补默认值、归一化语言和国家 | Session System |
| User namespace | 在读取用户数据前设置本地存档命名空间 | Session System + Save System |
| Language context | 在 UI 打开前初始化语言 | Session System |
| Currency context | 在 UI 打开前初始化国家和货币展示 | Session System |
| Package context | 保存渠道、appName、白包等只读包体信息 | Session System |
| Fallback context | Native 缺失或返回异常时提供稳定上下文 | Session System |

## Purpose

- 让所有用户态模块在同一个上下文下启动。
- 让本地存档按用户命名空间读写,避免串档。
- 让语言、国家、货币在首页 UI 打开前可用。
- 让 Native、Editor、Web 和 Mock 的启动差异收敛到同一个入口。
- 让业务模块依赖 `SessionContext`,不依赖 Native 参数格式。

## Default

- 启动流程使用轻量用户上下文,不引入账号态、token、过期、重登、游客转正、账号切换和服务端校验。
- 用户上下文必须在用户数据、玩法数据和首页 UI 初始化前完成。
- 业务模块只能读取统一上下文入口,不能直接调用 Native 或平台 SDK 获取用户信息。
- 本地存档必须在用户上下文确定后设置命名空间。
- 非真机环境必须提供稳定 mock context。

## Required Flow

```text
Launcher
-> StepInitRes
-> StepInitSession
   -> SessionProvider.getContext()
   -> validate and normalize
   -> Save System set user namespace
   -> Language init
   -> Currency init
-> StepInitUserData
   -> restore money, coin, guide, counters
-> StepInitGameData
   -> restore gameplay state
-> StepInitHome
   -> open HomeUI
   -> guide init
```

## Context Shape

```ts
interface SessionContext {
  userId: string;
  deviceId?: string;
  language: string;
  country: string;
  channel?: string;
  appName?: string;
  isWhiteBao?: boolean;
  source: "native" | "editor" | "web" | "mock";
}
```

## Validation

- `userId` 为空时,必须使用 `deviceId` 或固定 editor mock id。
- `language` 不在支持列表时,必须回退到默认语言。
- `country` 为空时,必须回退到默认国家。
- Native 返回 JSON 解析失败时,必须进入 mock/fallback context,不能留下半初始化的用户数据。

## Boundaries

- Native Bridge 只负责提供原始平台上下文和平台状态。
- Session System 负责校验、归一化、建立上下文。
- Save System 负责按 Session user namespace 读写本地数据。
- User Data 负责读取和保存货币、引导、计数器等用户数据。
- Config System 负责加载配置;Session System 只读取语言、国家、货币需要的配置结果。
- Event System 负责分发初始化完成事件;Session System 不直接管理业务事件生命周期。
- UI、奖励、广告、玩法模块不能直接解析登录参数。

## Cocos Rules

- 默认入口位于 Loading Step 管线中,在配置加载完成后、用户数据初始化前执行。
- `chips` 当前由 `UserDataMgr.init()` 直接调用 `NativeApi.getCommonParm()`;通用化时应拆出 `StepInitSession` 或等价 `SessionMgr.init()`。
- `StorageManager.setUser()` 必须在读取 `moneyNumber`、`coinNumber`、`guideStep`、`game_data` 等本地 key 前调用。
- 已有项目可以在 `StepInitData` 内组合执行 Session、UserData、GameData;新通用基础包默认拆成独立步骤。

## Unity Rules

- 默认入口位于首场景 bootstrap 中,在配置加载完成后、存档读取和主 UI 打开前执行。
- Unity 平台上下文由 Native facade 或 editor mock provider 提供。
- `ProjectPrefs` 或等价存档封装必须在读取用户数据前设置 user namespace。
- 如果 project profile 记录项目使用 ES3 或其他存档底层,Session System 只要求设置等价 user namespace,不强制改为 `ProjectPrefs`。

## Conflict Check

| Existing Truth Source | Relationship | Result |
| --- | --- | --- |
| `modules/native-bridge.md` | Native Bridge 提供原始平台调用和回调入口;Session System 消费平台上下文并做校验归一化 | No conflict |
| `modules/save-system.md` | Save System 负责本地读写;Session System 只要求在读取用户数据前设置 namespace | No conflict |
| `modules/config-system.md` | Config System 负责配置加载;Session System 在配置 ready 后读取语言、国家、货币所需配置 | No conflict |
| `modules/event-system.md` | Event System 负责事件生命周期;Session System 不替代事件总线 | No conflict |
| `project-profiles/chips.md` | Profile 记录 `chips` 当前现状;Session System 记录通用目标流程 | Compatible |
| `project-profiles/Funny-Jam-master.md` | Profile 记录该 Unity 项目使用 ES3;Session System 接受等价 namespace 机制 | Compatible |

## Conflict Resolution

- 如果项目 profile 和本模块不一致,先按项目 profile 处理现有项目事实。
- 如果要把现有项目迁移到通用流程,先拆分或等价实现 Session step,再调整 UserData 和 GameData 初始化顺序。
- 如果 Native、Save、Config 文档已经定义某个底层入口,Session System 只能调用该入口,不能另建第二套底层入口。

## Do Not

- 不要在通用流程中加入账号态、token、过期、重登、游客转正、账号切换和服务端校验。
- 不要让业务 UI、奖励、广告或玩法模块直接调用 Native 获取用户身份。
- 不要把项目特有的 native 类名、渠道名、白包规则写入本模块;这些内容写入 project profile。
- 不要在 user namespace 设置前读取或写入用户相关本地数据。

## Verification

- 编辑器启动时能使用 mock context 进入首页。
- 真机启动时能从 Native 获取并记录 `userId`、`language`、`country`。
- 清本地数据后,默认货币、引导和玩法进度按配置恢复。
- 切换 mock `userId` 后,本地用户数据不串档。
- Native 返回异常数据时,启动流程进入 fallback context 并继续到首页。
