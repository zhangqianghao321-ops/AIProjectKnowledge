# Cocos Overview

## Template

当前 Cocos 模板项目是:

`/Users/zhangqiang/Desktop/work/chips`

引擎版本:

`Cocos Creator 3.8.8`

## Default Architecture From chips

- `Launcher` 启动。
- `LoadingMgr` 执行初始化步骤。
- `Framework/` 提供事件、UI、资源、存档、日志。
- `Module/` 提供玩法、引导、用户、货币、语言、音频、奖励。
- `View/` 提供 UI 渲染组件。
- `Data/` 为自动生成配置和定义。
- `Platform/Android/` 提供 Native 桥接。
- `Common/` 提供枚举、事件名、数据管理、对象池、工具函数。

## Startup Flow

```text
Launcher
-> LoadingMgr.Start()
-> StepInitRes
-> StepInitData
-> StepInitGame
-> HomeUI
-> GuideMgr
```

