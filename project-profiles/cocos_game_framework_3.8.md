---
status: active
engine: cocos
project_path: /Users/zhangqiang/Desktop/work/cocos_game_framework_3.8
last_updated: 2026-07-09
confidence: high
---

# cocos_game_framework_3.8

## Purpose

Cocos Creator 3.8.8 通用游戏框架模板。用于快速创建休闲游戏项目,内置 UI、配置、存档、Native、广告、奖励、任务、提现、转盘、多语言和货币等通用能力。

## Important Paths

- Project: `/Users/zhangqiang/Desktop/work/cocos_game_framework_3.8`
- Main docs: `CLAUDE.md`
- Scripts: `assets/script/`
- Framework: `assets/script/FrameWork/`
- Modules: `assets/script/Module/`
- Config runtime JSON: `assets/resources/config/`
- Excel config source: `tools/config/`
- Excel export script: `tools/tools/change2json.py`
- Level converter: `tools/tools/level_converter.py`
- Export output: `tools/jsonOut/`
- Build config: `build_config/`

## Startup Flow

```text
Launcher
-> StepInitRes: UIManager and ClientConfig JSON config
-> StepInitData: managers and native-side data
-> StepInitGame: HomeUI and GuideMgr
```

## Core Modules

- `UIManager`: UI layers, HUD, popup stack and popup sequence.
- `EventCenter`: event bus.
- `ResourceManager`: async resources.
- `ClientConfig`: runtime JSON config.
- `StorageManager`: localStorage wrapper with optional encryption and user scope.
- `NativeApi`: Android/iOS facade.
- `RewardMgr` / `WheelMgr` / `TaskMgr` / `WithdrawMgr` / `AdMgr`: reusable monetization modules.
- `Language` / `CurrencyManager`: localization and currency display.

## Special Rules

- Excel config source is `tools/config/`.
- Run `python3 tools/tools/change2json.py` to export Excel to JSON.
- Export writes `tools/jsonOut/*.json` and copies JSON into `assets/resources/config/`.
- `Level.xlsx` and `Level_*.xlsx` use `tools/tools/level_converter.py` for array-format level JSON.
- Runtime config must be loaded through `ClientConfig`.

## Do Not

- Do not bypass `UIManager` for runtime UI.
- Do not bypass `ClientConfig` for runtime config.
- Do not hand-edit runtime JSON when an Excel source exists.
- Do not overwrite framework `change2json.py` with older project copies.

## Validation

- `python3 tools/tools/change2json.py` completes without conversion errors.
- Updated JSON appears in `tools/jsonOut/` and `assets/resources/config/`.
- Cocos startup logs show `ClientConfig` loads config.
- New config is readable through `ClientConfig.getConfig`.

## Knowledge Sources

- `/Users/zhangqiang/Desktop/work/cocos_game_framework_3.8/CLAUDE.md`
- `/Users/zhangqiang/Desktop/work/cocos_game_framework_3.8/tools/tools/change2json.py`
- `/Users/zhangqiang/Desktop/work/cocos_game_framework_3.8/tools/tools/level_converter.py`
