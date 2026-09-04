# Issue: Unity Progress Reset And ES3

## Scope

当前明确适用于 `Funny-Jam-master`。

## Symptoms

- 清进度后第 1 关显示别的关。
- 关卡索引和存档不一致。
- `PassedLevels` 清了但关卡仍像旧进度。

## Cause

`Funny-Jam-master` 使用 Easy Save 3。只清 `GameProgressionDatabase` 会残留 `LevelsSwitcher` 的 `LastShuffledIndex` 和 `IsLastLevelWin` 等 key。

## Fix

清进度必须使用:

```csharp
ES3.DeleteFile();
```

## Do Not Generalize

这不是 Unity 新项目通用规则。Unity 新通用基础包默认使用 `ProjectPrefs` 封装 `PlayerPrefs`。

