# UI System

## Responsibility

负责 HUD、Popup、Top、Guide、Effect、Loading、Tip 等 UI 层级和生命周期。

## Default Rules

- Runtime UI 必须通过统一 UIManager 打开。
- 弹窗必须挂到统一 PopupLayer。
- HUD、弹窗、提示、引导、UI 特效不能各自创建独立生命周期系统。
- UI 脚本处理数据刷新、按钮事件、动态金额、icon、多语言参数。
- 字体、颜色、描边、布局、显隐层级优先配置在 prefab 上。
- 弹窗关闭必须触发可监听的关闭事件,用于弹窗队列和奖励流程衔接。
- 设计还原的证据优先级固定为:用户明确修正和排除项 > 当前设计稿截图、标注与切图 > 当前项目功能与 adapter > 通用模板默认值。
- 模板只复用层级、组件类别、节点职责和业务绑定锚点；模板中的尺寸、位置、颜色、图片、装饰、动画、方向和 pivot 都可被当前设计推翻。
- 不得凭审美补造设计稿里不存在的面板、光芒、发光、装饰、玩法截图或动画行为。
- 修改用户已经优化过的 prefab 前必须先检查工作树差异并保留用户改动。

## Unity Rules

- 使用 UGUI。
- 默认单主 Canvas。
- 主 Canvas 设计分辨率默认 `1080x2160`,竖屏按宽适配。
- 弹窗 prefab 根节点不要带 `Canvas`、`CanvasScaler`、`GraphicRaycaster`。
- 推荐层级: `GameLayer`, `UILayer`, `EffectUILayer`, `PopupLayer`, `TopLayer`, `GuideLayer`, `EffectLayer`, `LoadingLayer`, `TipLayer`, `TouchBlockLayer`。
- 文本默认使用项目既有 UGUI `Text`;只有目标项目已统一使用 TMP 时才沿用 TMP。
- UGUI `Text` 默认使用 Unity 内置 `LegacyRuntime.ttf`,不得为设计还原复制字体文件。
- Prefab 中保留可读的英文默认文案,运行时再由本地化覆盖；不得通过删减翻译规避排版,应调整 RectTransform、换行、padding、对齐和 Best Fit。
- 半透明黑色遮罩的视觉透明度放在 `Image.color.a`;淡入动画的 `CanvasGroup.alpha` 最终值为 `1`,避免透明度相乘导致遮罩过浅。
- 设计中的平移、旋转、缩放动画必须先确认运动类型、方向和 pivot,再实现。

## Design Verification

- 开始制作前冻结 UI 合约:目标 UI、设计分辨率、原始截图、排除项、静态切图、动态文本/值、按钮动作、关闭行为、动画类型/pivot、玩法内容来源。
- 主要节点必须依据设计标注或原图测量定位,不能靠目测反复微调。
- 必须在设计分辨率下获取 Game View 截图,至少比较面板边界、标题中心/基线、主内容、说明文案、按钮边界/文字中心、关闭图标和遮罩明暗。
- 默认只允许一次基于量化差值的视觉修正；若仍存在结构性差异,返回设计证据阶段,不要继续凭感觉打磨。
- 运行验证必须确认真实按钮动作、互斥按钮防重复点击、本地化覆盖、动画终态、Prefab Canvas 数为 0、Missing Script 为 0、运行时主 Canvas 数为 1、Console 无新增 Error/Exception、退出 Play Mode 后场景不脏。

## Cocos Rules

- 参考 `chips` 的 `UIManager` 和 `BasePop`。
- UI 生命周期由 UIManager 统一管理打开、关闭和缓存。
- 弹窗冲突需要通过 popup sequence 或明确队列处理。

## Forbidden

- 业务代码直接到处实例化 UI prefab。
- 一个弹窗自己创建独立 Canvas 并绕过主 Canvas。
- 弹窗之间靠时间延迟硬凑顺序。
- Recipe 中重新定义一套 UI 规则。
- 用截图临摹版覆盖已经存在的真实设计数据版本。
- 为快速预览把模板 prefab 直接放入运行时加载路径。

## Verification

- 新 UI 能通过统一入口打开和关闭。
- 关闭后事件监听解绑。
- 弹窗层级正确。
- 关闭事件能被奖励、引导、队列系统监听。
- 视觉结果来自可追溯设计证据,不存在臆造资源或节点。
- 精确分辨率截图和功能验证结果已记录。
