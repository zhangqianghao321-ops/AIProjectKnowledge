# Recipe: Prepare Lanhu Design Assets

## When To Use

用户提供蓝湖地址,或要求把蓝湖效果图制作成 Unity UI 时,先用本流程收集设计证据、切图和目标项目资源映射。完成后再执行 `recipes/ui/build-unity-ui-from-lanhu.md`。

本流程不创建 Prefab,不实现业务逻辑,不保存蓝湖 Cookie、token 或私有下载链接。

## Required Truth Sources

- `modules/ui-system.md`
- `modules/resource-system.md`
- `engines/unity/project-structure.md`
- 目标项目的 `AGENTS.md`、UI/资源文档和 project profile

## Inputs

```text
目标界面:
蓝湖地址:
目标项目:
分辨率:              # 可从蓝湖或项目推断
用户说明与排除项:
```

## Tool Availability Gate

1. 检查当前会话是否已有可读取蓝湖项目、页面、图层、标注和切图的工具。
2. 若不可用,按当前运行环境安装或配置 Lanhu MCP；凭据只保存在本地安全配置,不得写入项目或知识库。
3. 用一次项目/页面读取和一次切图元数据读取验证链路。
4. 若仍不可用但用户提供了完整截图和导出切图,可按离线证据继续。
5. 只有截图、没有关键切图时可做明确标注的临时版本；像素级最终交付必须等待完整设计证据。

## Steps

1. 将邀请链接解析为可访问的项目或页面地址；含 `docId` 的链接先按 PRD/原型定位目标设计入口。
2. 锁定目标 UI 和设计分辨率,下载原始效果图。
3. 记录用户明确要求排除的元素；效果图中出现但不属于目标 UI 的系统栏、注释、浮层或其他页面元素不得进入 Prefab。
4. 获取图层、标注和切图清单,逐项记录:
   - 设计中的名称和用途。
   - 下载文件与像素尺寸。
   - 标注边界和目标 1x 尺寸。
   - 是否为 @2x。
   - 静态资源、动态文本、动态值或实时玩法内容。
5. 检查目标项目已有 sprite；视觉一致时优先复用并记录来源。
6. 对 @2x 位图执行像素级重采样到 1x；不要仅靠 Unity Transform 缩放。
7. 按目标项目既有规范放置资源。没有既有规范时使用:

   ```text
   Assets/Project Files/Game/Images/UI/<Feature>/
   Assets/Project Files/Game/Images/UI/Common/
   ```

8. 可见元素缺少切图时:
   - 明确为静态设计插画:可从原始效果图裁切并记录。
   - 代表实时玩法:后续必须使用 Unity 实际游戏截图或实时 RenderTexture。
   - 两者都不成立:列为缺失项并暂停最终视觉制作。
9. 创建或更新目标项目 `docs/lanhu-assets.md`；项目已有等价文档时沿用原路径。

## Required Handoff

```text
TargetUI:
LanhuURL:
DesignResolution:
RawScreenshot:
ExcludedElements:
StaticSlices:
AssetInventory:
Intended1xDimensions:
AssetRoot:
AssetMapping:
ReusedAssets:
MissingAssets:
DynamicTexts:
DynamicValues:
ButtonActions:
CloseBehavior:
AnimationType:
AnimationPivot:
GameplayContentSource:
ReadyForPrefabBuild:
```

`ReadyForPrefabBuild` 表示相关制作条件已具备,由 Agent 根据现有资料判断。等价资料可直接整理为 handoff,不适用字段标明原因；部分缺口遵循 UI module 的局部阻塞规则。

## Verification

- 原始效果图存在且可追溯。
- 设计分辨率已记录。
- 所有关键可见元素都有来源和目标 1x 尺寸。
- 资源按功能归档,复用项与缺失项已列明。
- 文档中不存在 Cookie、token 或私有下载链接。

## 局部阻塞

统一遵循 [UI module 的信息缺口与局部阻塞](../../modules/ui-system.md#信息缺口与局部阻塞)。缺少设计证据时先检查已有导出和项目允许的 fallback；像素级最终交付证据不足则保留缺口,继续独立工作。
