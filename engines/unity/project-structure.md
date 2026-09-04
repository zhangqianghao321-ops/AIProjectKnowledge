# Unity Project Structure

## Recommended Scene Structure

```text
Game
├── GameRoot
│   ├── CoreGameplay
│   ├── LevelRoot
│   ├── RuntimeRoot
│   └── Managers
└── Canvas
    ├── GameLayer
    ├── UILayer
    ├── EffectUILayer
    ├── PopupLayer
    ├── TopLayer
    ├── GuideLayer
    ├── EffectLayer
    ├── LoadingLayer
    ├── TipLayer
    └── TouchBlockLayer
```

## Recommended Asset Structure

```text
Assets/Project Files/Game/
├── Art/
├── Audio/
├── Config/
├── Fonts/
├── Materials/
├── Prefabs/
│   ├── UI/
│   ├── Popup/
│   ├── Effect/
│   └── Gameplay/
├── Scenes/
├── Scripts/
└── Localization/
```

如果项目已有等价结构,优先沿用,但必须在项目文档或 project profile 写清映射关系。

## Project Docs Required

新项目开始后建议建立:

- `docs/project-architecture.md`
- `docs/ui-architecture.md`
- `docs/resource-management.md`
- `docs/init-flow.md`

小项目可以合并为一份。

