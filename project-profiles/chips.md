---
status: active
engine: cocos
project_path: /Users/zhangqiang/Desktop/work/chips
last_updated: 2026-07-09
confidence: high
---

# chips

## Purpose

Cocos Creator 3.8.8 移动端休闲益智游戏《筹码游戏》。玩法围绕槽位、筹码收集、筹码合成、道具、关卡和新手引导。

## Important Paths

- Project: `/Users/zhangqiang/Desktop/work/chips`
- Main docs: `CLAUDE.md`
- Reward flow docs: `docs/reward-flow.md`
- Scripts: `assets/Scripts/`
- Framework: `assets/Scripts/Framework/`
- Modules: `assets/Scripts/Module/`
- Views: `assets/Scripts/View/`
- Data generated files: `assets/Scripts/Data/`
- Config: `assets/resources/config/`
- Excel config source: `Tools/config/`
- Excel export script: `Tools/tools/change2json.py`
- Export output: `Tools/jsonOut/`
- Android bridge: `assets/Scripts/Platform/Android/`

## Startup Flow

```text
Launcher
-> LoadingMgr.Start()
-> StepInitRes: load UI framework/resources and ClientConfig.init()
-> StepInitData: SimulationMgr.onGameInitFinished(), GameMgr init
-> StepInitGame: open HomeUI, GuideMgr init
```

## Core Modules

- `EventCenter`: event bus。
- `UIManager`: UI open/close/cache。
- `ResourceManager`: async resource loading。
- `StorageManager`: localStorage wrapper。
- `GameMgr`: core game state。
- `MergeBoxMgr` / `MergeRewardMgr`: merge reward and box flow。
- `NativeApi`: Android facade。
- `ReceiveEventManager`: native callback receiver。

## Special Rules

- `assets/Scripts/Data/` 是自动生成文件,不要手动编辑。
- `Tools/tools/change2json.py` 可将 `Tools/config/*.xlsx` 导出到 `Tools/jsonOut/` 并复制到 `assets/resources/config/`。
- 奖励弹窗逻辑以 `docs/reward-flow.md` 为准。
- 目标进度奖励和宝箱奖励同时触发时,宝箱奖励优先。
- BWM 分支必须继续调用 `MergeRewardMgr.onMerge`。
- `coinlock.json` 已弃用。
- 进度语义: `mCurProgress` 是当前最大进度,`mCurTargetProgress` 是目标进度。

## Do Not

- 不要手动改生成的 `PrefabDefine.ts`、`BlockDefine.ts`。
- 不要绕过 `UIManager` 打开运行时 UI。
- 不要把 reward 弹窗冲突改成简单延迟。
- 不要在广告失败时发奖励。

## Validation

- 合成后槽位、进度、宝箱进度刷新。
- 满 N 合成只触发一次宝箱弹窗。
- 广告失败路径不发奖励。
- 弹窗关闭后 pending 奖励能继续释放。

## Knowledge Sources

- `/Users/zhangqiang/Desktop/work/chips/CLAUDE.md`
- `/Users/zhangqiang/Desktop/work/chips/docs/reward-flow.md`
- `/Users/zhangqiang/Desktop/work/chips/package.json`
- `/Users/zhangqiang/Desktop/work/chips/Tools/tools/change2json.py`
