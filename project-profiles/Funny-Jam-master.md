---
status: active
engine: unity
project_path: /Users/zhangqiang/Desktop/work/Funny-Jam-master
last_updated: 2026-07-06
confidence: high
---

# Funny-Jam-master

## Purpose

Unity 2022.3.62f3 休闲消除手游 Animal Jam。玩法:点击动物,动物沿头朝向移动,到出口后进入底部 Tiler 槽位,同类相邻合并,动物清零判赢,Tiler 槽满判输。

## Important Paths

- Project: `/Users/zhangqiang/Desktop/work/Funny-Jam-master`
- Main agent instructions: `AGENTS.md`
- Gameplay architecture: `docs/gameplay-architecture.md`
- Unity MCP usage: `docs/unity-mcp-usage.md`
- New project loop: `docs/unity-new-project-loop-engineering.md`
- Structure baseline: `docs/new-project-structure-baseline.md`
- Common foundation: `docs/unity-common-foundation.md`
- Core gameplay: `Assets/Scripts/AnimalJam/`
- Main scene: `Assets/Scenes/Game.unity`
- Level prefabs: `Assets/Resources/AnimalJam/Levels/`

## Startup And Level Flow

- 项目只有一个主场景 `Assets/Scenes/Game.unity`。
- 下一关不是加载新场景,而是重载当前场景。
- `LevelsSwitcher` 执行序为 -99,根据存档 `PassedLevels` 加载当前关卡 prefab。
- 编辑器里打开场景看不到动物,动物运行时实例化。

## Core Rules

- 全局状态机 `GameStateMachine` 不是 enum,不是 static 单例。
- 业务脚本通过 `GameStateMachineUser` 钩子接入。
- 赢的唯一来源: `AnimalCounter` 动物清零后 `Push(WinState)`。
- 输的唯一来源: `Tiler.AddTile` 槽位将满后 `Push(LoseState)`。
- `Tiler`、`SoundManager`、`ParticleManager`、`LevelTargetGroup` 保持朴素 static `_instance` 单例,不要重构成 DI/facade。
- `AnimalType` 枚举整型值直接作为 Tiler sprite 数组下标,不能乱插。

## Save Rules

- 当前项目存档底层是 Easy Save 3,不是 PlayerPrefs。
- 只有 `Money` 是例外。
- 清进度必须 `ES3.DeleteFile()`。
- 只清 `GameProgressionDatabase` 会残留 `LevelsSwitcher` 的 `LastShuffledIndex` / `IsLastLevelWin`。

## Unity MCP

- `.mcp.json` 使用 `ai-game-developer`,HTTP 端口 28080。
- 不要假设原生 MCP 工具已注册。
- 稳定方式是 `npx -y unity-mcp-cli@latest status` 和 `run-tool`。
- Unity Editor 必须打开且 28080 可用。

## Do Not

- 不要手动编辑 `.csproj` / `.sln`。
- 不要随手升级已改过的第三方资源。
- 不要把 GameStateMachine 改成 enum 或 static 单例。
- 不要用 `FindObjectOfType` 绕过现有模式。
- 不要顺手删除 gameplay-architecture 中列出的死代码,除非用户明确要求。

## Validation

- Unity Console 无 Error/Exception。
- 进入 `Assets/Scenes/Game.unity` Play。
- 点动物后能移动到出口并进入底部 Tiler。
- 动物清零触发胜利。
- Tiler 槽满触发失败。

## Knowledge Sources

- `/Users/zhangqiang/Desktop/work/Funny-Jam-master/AGENTS.md`
- `/Users/zhangqiang/Desktop/work/Funny-Jam-master/CLAUDE.md`
- `/Users/zhangqiang/Desktop/work/Funny-Jam-master/docs/new-project-structure-baseline.md`
- `/Users/zhangqiang/Desktop/work/Funny-Jam-master/docs/unity-common-foundation.md`
- `/Users/zhangqiang/Desktop/work/Funny-Jam-master/docs/unity-new-project-loop-engineering.md`

