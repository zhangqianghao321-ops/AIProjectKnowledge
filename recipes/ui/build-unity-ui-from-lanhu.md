# Recipe: Build Unity UI From Lanhu

## When To Use

蓝湖设计证据和资源已经通过 `recipes/ui/prepare-lanhu-design-assets.md` 准备完毕,需要生成 Unity UGUI 页面、HUD 或弹窗 Prefab,并接入目标项目现有 UI 生命周期和业务 adapter。

本流程负责 Prefab、UI 控制器、资源注册、真实按钮接线和可观察验收；奖励计算、广告 SDK、Native JSON、关卡规则等由各自 module/facade 持有。

## Required Truth Sources

- `modules/ui-system.md`
- `modules/resource-system.md`
- `modules/config-system.md`
- `modules/event-system.md`
- 涉及奖励时读取 `modules/reward-flow.md`
- `engines/unity/project-structure.md`
- 目标项目的 `AGENTS.md`、UI/资源/业务文档和 project profile
- `recipes/ui/references/rapid-lanhu-prefab.md`
- 使用模板时读取 `recipes/ui/references/ugui-template-contracts.md`

## Entry Gate

由 Agent 从现有设计证据整理上一流程的 handoff,接受等价资料；不要求用户重新填写。`ReadyForPrefabBuild=true` 表示相关制作条件就绪,缺口按 `modules/ui-system.md` 仅阻塞依赖部分。无动画等字段可标为不适用。记录:

```text
TargetUI:
DesignResolution:
RawScreenshot:
ExcludedElements:
StaticSlices:
DynamicTexts:
DynamicValues:
ButtonActions:
CloseBehavior:
AnimationType:
AnimationPivot:
GameplayContentSource:
```

## Project Mapping

先映射目标项目的真实能力,不要复制来源项目整套框架:

```text
PopupLayer:
OpenAndCloseFlow:
UIRegistryOrEquivalent:
ResourceLoaderOrEquivalent:
AdapterActions:
LocalizationIDs:
RewardOrBalanceSource:
AdProvider:
CollectEffect:
NextOrRetryAction:
RuntimePrefabRoot:
ScriptRoot:
```

- `UIManager / UIRegistry / BasePopup` 可直接映射到本知识库默认职责。
- `UIController / UIPage / UIPopup` 等视为等价入口,按目标项目事实接入。
- 若项目仍由场景直连 Canvas,先核实等价入口；授权范围内补最小入口和挂点。缺少必要授权时按 UI module 的局部阻塞规则处理。
- 用户已经优化过现有 Prefab 时,先检查工作树差异并保留其布局和视觉修改。

## Template-First Option

常见设置、轻量奖励、大奖励、顶部余额和广告调试 UI 可复用知识库模板:

```text
templates/unity-ui/UGUITemplateGenerator.cs
  -> Assets/Editor/UIAgent/UGUITemplateGenerator.cs

templates/unity-ui/AdDebugPopupTemplate.cs
  -> Assets/Project Files/Game/Scripts/UI/Templates/AdDebugPopupTemplate.cs
```

通过 Unity MCP 刷新后调用 `UGUITemplateGenerator.GenerateAll()`,再运行 `ValidateAll()`。要求:5 个 Prefab、Canvas=0、Missing Script=0、badFonts=0。复制所需模板到运行时目录并按项目命名；不得运行时加载 `Assets/Editor` 中的模板。

模板只提供结构和业务锚点。当前蓝湖效果图、标注和切图拥有视觉决定权。

## 时间估计（非验收门禁）

| 阶段 | 累计时间 | 必须产出 |
| --- | ---: | --- |
| 冻结合约 | 0–5 分钟 | 完整设计合约 |
| 设计证据与项目映射 | 5–12 分钟 | 原图、切图、尺寸、1x/@2x、业务映射 |
| 导入与制作 | 12–30 分钟 | 正确资源、层级、几何、引用、英文默认文案和真实动作 |
| 视觉验收 | 30–38 分钟 | 精确分辨率截图和必要的量化修正 |
| 功能门禁 | 38–43 分钟 | 交互、本地化、Canvas/Missing/Console 检查 |
| 收尾 | 43–45 分钟 | 场景干净、文档和 diff 边界确认 |

时间预算仅用于估计和进度沟通,超时不构成失败或停工条件；质量与验证结束条件遵循 `shared/workflow.md`。

## Build Steps

### Pass A: 结构、几何和业务锚点

1. 通过目标项目规定的 Unity/MCP 流程导入资源,配置 `Sprite (2D and UI)` 和现有 atlas/资源注册。
2. 从设计标注或原图测量主要节点。对居中 `1080×2160` Canvas:

   ```text
   unityX = designCenterX - 540
   unityY = 1080 - designCenterY
   sizeDelta = designBoundsWidth × designBoundsHeight
   ```

   其他分辨率使用相同的“设计中心坐标转 Unity 中心原点”规则。嵌套节点先换算绝对坐标,再减父节点 anchored position。
3. 创建最终层级和精确 RectTransform。全屏遮罩使用 stretch；顶部、底部、居中元素使用语义正确的 anchor。
4. 按 `modules/ui-system.md` 的默认根组件规范及目标项目已记录例外设置组件。
5. 设置设计切图、字体、颜色、描边、按钮、默认显隐和序列化引用。装饰 Image 关闭 `Raycast Target`。
6. Prefab 内写入可读英文默认文案；运行时本地化覆盖。保留完整翻译,通过文本框、换行、padding、对齐和 Best Fit 适配。
7. UI 控制器只负责数据刷新、按钮/关闭事件和 adapter/facade 调用；不内嵌奖励算法、广告 SDK 或 Native 解析。
8. 接通真实按钮动作。互斥按钮首次点击后统一禁用,避免重复发奖或重复跳转。
9. 按 handoff 中确认的动画类型、方向和 pivot 实现。遮罩透明度放在 `Image.color.a`,淡入 `CanvasGroup.alpha` 终态为 `1`。
10. 注册到项目统一 UI 和资源入口,保存 Prefab；进入 Play Mode 前完成 Unity 刷新和编译检查。

### Pass B: 量化视觉修正

1. 在准确设计分辨率下通过确定性预览入口打开 UI。优先在 UI 初始化完成后直接打开/实例化,不要过早强制触发玩法失败。
2. 截取 Game View,对比面板边界、标题中心/基线、主插画或奖励、说明文案块、按钮边界/文字中心、关闭图标和遮罩明暗。
3. 只修正测得的差值,不新增没有设计证据的装饰节点。
4. 依据 UI module 的 Design Verification 决定继续有依据的修正或回查缺失证据。

## Verification

使用 [UI module 的唯一验收基线](../../modules/ui-system.md#verification),按 [执行规则](../../shared/workflow.md) 选择相关项,不另运行重复清单。模板生成器的 `ValidateAll()` 只验证模板产物,不能替代运行时行为验收；其有效静态证据可以复用。

## Closeout

1. 删除临时调试脚本、节点和资源；保留正式的可复用调试能力。
2. 更新目标项目 `docs/lanhu-assets.md` 和 UI 实现文档或等价真相源。
3. 检查工作树边界,只包含本 UI 及必要注册/文档改动。
4. 是否提交 Git 由目标项目规则或用户要求决定。

## 交付与局部阻塞

记录已完成产物、相关验证证据与未验证原因。耗时和修正次数仅作观测指标。

阻塞条件统一见 [UI module](../../modules/ui-system.md#信息缺口与局部阻塞)。无需为已授权的真实 adapter 方法再次请求确认。

## Forbidden

- 绕过 UIManager 或项目等价入口实例化 runtime UI。
- 把模板视觉当作目标视觉,或运行时加载 Editor 模板。
- 猜测面板、光效、装饰、实时玩法画面或动画行为。
- 用 Transform 缩放代替 @2x 位图重采样。
- 用固定延迟硬凑弹窗顺序。
- 覆盖用户已有 Prefab 优化或把凭据、私有下载地址写入仓库。
