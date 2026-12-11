# UGUI Template Contracts

这些模板用于 Unity UGUI 的第一遍结构制作。它们是中性骨架,不是最终美术或可直接复用的视觉风格。

## 权威顺序与丢弃规则

1. 用户明确修正与排除项。
2. 当前蓝湖效果图、标注和切图。
3. 当前项目功能要求与 adapter。
4. 通用模板默认值。

模板中的 sprite、颜色、alpha、遮罩、尺寸、anchor、位置、文本排版、按钮形状、装饰、显隐和动画全部可丢弃。若模板层级妨碍高保真,应按设计重构对应部分。

## 安装与生成

从知识库复制:

```text
templates/unity-ui/UGUITemplateGenerator.cs
  -> Assets/Editor/UIAgent/UGUITemplateGenerator.cs

templates/unity-ui/AdDebugPopupTemplate.cs
  -> Assets/Project Files/Game/Scripts/UI/Templates/AdDebugPopupTemplate.cs
```

通过 Unity MCP 刷新,调用 `UGUITemplateGenerator.GenerateAll()` 或菜单 `Tools/UI Agent/Generate All UGUI Templates`。生成:

```text
Assets/Editor/UIAgent/Templates/
├── TemplateSetting.prefab
├── TemplateRewardSmall.prefab
├── TemplateRewardBig.prefab
├── TemplateTopBalance.prefab
└── TemplateAdDebug.prefab
```

复制需要的 Prefab 到项目运行时目录,按项目规范改名,再用当前设计重做视觉并连接真实控制器。不得运行时加载 `Assets/Editor` 下的模板。

运行 `UGUITemplateGenerator.ValidateAll()`,要求:5 个 Prefab、Canvas=0、Missing Script=0、badFonts=0。

## 共享保证

- 模板不包含 `Canvas`、`CanvasScaler` 或 `GraphicRaycaster`。
- 按 [UI 模块](../../../modules/ui-system.md) 核对模板文本组件与字体引用。生成前应配置 TMP Settings 的默认字体资产。
- Prefab 中有可读英文默认文案。
- 装饰 Image 关闭 `Raycast Target`。
- 模板不包含奖励数值、配置读取、玩法规则、正式广告或本地化 ID。

## TemplateSetting

```text
TemplateSetting
├── Mask
└── Panel
    ├── Title
    ├── CloseButton
    ├── SoundLabel
    ├── SoundToggle
    ├── MusicLabel
    ├── MusicToggle
    ├── PrivacyButton
    └── TermsButton
```

将关闭/遮罩、声音、音乐、隐私和条款连接到项目既有服务。模板不会自行暂停游戏。

## TemplateRewardSmall

```text
TemplateRewardSmall
├── InputBlocker
└── ContentRoot
    ├── EffectAnchor
    ├── Title
    ├── RewardIcon
    ├── RewardAmount
    └── CollectSource
```

`InputBlocker` 只阻断输入,不作为黑色遮罩。默认职责为打开、等待配置延迟、隐藏内容、从 `CollectSource` 播放收集效果,再由项目奖励流完成发放。设计没有按钮时不得新增按钮。

## TemplateRewardBig

```text
TemplateRewardBig
├── Mask
└── Panel
    ├── Title
    ├── RewardIcon
    ├── RewardAmount
    ├── MultiplierArea
    │   ├── Slot1..Slot5
    │   └── PointerPivot
    │       ├── CenterStar
    │       └── Pointer
    ├── AdClaimButton
    ├── DirectClaimButton
    └── CollectSource
```

设计要求围绕星星扫动时,旋转 `PointerPivot`,不得用水平平移动画代替。奖励和倍率来自项目奖励流；两个领取按钮共享防重复点击门禁,只有激励视频成功回调才发放倍率奖励。

## TemplateTopBalance

```text
TemplateTopBalance
├── CurrencyBar
│   ├── CurrencyIcon
│   ├── BalanceText
│   └── CashOutButton
├── DiffBubble
│   └── DiffBubbleText
└── AddMoneyAnchor
```

余额显示监听项目余额事件,`AddMoneyAnchor` 注册为收集目标。差额气泡默认隐藏,只按项目规则显示；货币图标和格式化使用项目现有服务。

## TemplateAdDebug

```text
TemplateAdDebug
├── Background
└── Panel
    ├── Label
    ├── InfoText
    ├── ButtonSuccess
    └── ButtonFail
```

`AdDebugPopupTemplate.Show(...)` 接收成功/失败回调和广告上下文,使用非缩放时间播放缩放入场,只触发一次回调后关闭。项目广告 facade 决定 Editor/debug-build 订阅与正式包排除；通用模板不自动订阅任何项目 Native 事件。

## 首遍目标

以上五类模块应在 10 分钟内完成完整层级和逻辑锚点。剩余时间用于权威资源、量化布局、项目接线、一次截图修正和功能验收。
