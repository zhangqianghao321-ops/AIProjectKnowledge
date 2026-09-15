# Rapid Lanhu Prefab Reference

本参考用于估计 Lanhu 弹窗或 HUD 的制作时间,45 分钟不是验收或停工门禁。稳定规则仍以 `modules/ui-system.md` 和 `modules/resource-system.md` 为准。

## 时间预算

| 阶段 | 预算 | 必须产出 |
| --- | ---: | --- |
| 冻结合约 | 0–5 分钟 | 分辨率、类型、排除项、动态字段、按钮/关闭、动画轴与 pivot |
| 收集证据 | 5–12 分钟 | 原始效果图、切图清单、像素尺寸、1x/@2x 决策、资源映射 |
| 映射项目逻辑 | 5–12 分钟,可并行 | 现有 Prefab/脚本、adapter、本地化 ID、目标层、复用 sprite |
| 导入和制作 | 12–30 分钟 | 1x 资源、atlas、层级、引用、英文默认文案、真实动作 |
| 视觉修正 | 30–38 分钟 | 精确分辨率截图和必要量化修正 |
| 功能门禁 | 38–43 分钟 | 交互、防重复、本地化、Canvas/Missing/Console |
| 收尾 | 43–45 分钟 | Console/场景干净、文档、diff 边界 |

证据不足时返回资源准备流程,不要把时间花在重做臆造元素上。

## 设计合约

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

## 坐标换算

居中 `1080×2160` Canvas:

```text
unityX = designCenterX - 540
unityY = 1080 - designCenterY
sizeDelta = designBoundsWidth × designBoundsHeight
```

嵌套节点先换算绝对设计坐标,再减去父节点 Unity anchored position。主要节点必须测量,不能目测。

## 两遍制作

### Pass A: 完整结构与精确几何

- 导入、重命名和配置全部批准资源与 atlas。
- 建立最终层级、尺寸、位置和 anchor。
- 设置英文默认文案、内置字体、序列化字段、sprite、按钮和真实 adapter 动作。
- 进入 Play Mode 前完成刷新与编译。

### Pass B: 量化修正

- 以准确设计分辨率截图。
- 对比面板、标题基线、主内容、说明、按钮、关闭图标和遮罩。
- 只修正测得的差值,不新增装饰节点。
- 有明确差值和修复依据时继续；缺少依据时回查设计证据。

## 快速故障定位

| 症状 | 常见原因 | 处理 |
| --- | --- | --- |
| UI 整体过大 | @2x 像素按 1x 使用 | 重采样到标注的 1x 尺寸 |
| 看起来合理但不像设计 | 布局或装饰靠猜 | 删除臆造节点并重新测量 |
| 反复视觉修正 | 未冻结设计合约 | 先确认边界、排除项、文案、动作和动画 |
| 动画方向错误 | 运动类型/pivot 未定义 | 先记录平移/旋转和 pivot |
| Prefab 预览文本为空 | 只在运行时赋本地化 | 写入英文默认文案 |
| 遮罩过浅 | Image alpha 与 CanvasGroup 终态相乘 | Image 决定透明度,CanvasGroup 淡入到 1 |
| 运行测试出现假错误 | UI 初始化前打开弹窗 | 使用确定性预览或等待初始化完成 |
| 用户优化被覆盖 | 未检查用户 diff | 先检查并保留用户改动 |

## 验收与观测

验收使用 `modules/ui-system.md` 的唯一基线,按 `shared/workflow.md` 选择适用项。耗时、首次预览时间、修正次数可记录为观测数据,不设固定通过阈值。
