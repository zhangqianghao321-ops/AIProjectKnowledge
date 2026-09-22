# Recipe: Slim Unity Project

## When To Use

用户给一个已有 Unity 项目,需要在接通用基础包、CashOut、多语言、多国家、新 UI、Native 或 Android 交付前,先删除旧壳、样例、demo、无用 SDK 和非核心资源。

本流程只负责瘦身,不负责决定商业规则。

## Inputs Needed

- 项目路径。
- 项目内 `AGENTS.md` 或 `CLAUDE.md`。
- Unity 版本和主场景。
- 原工程基线记录。
- 核心玩法闭环文档。
- 当前能力地图:场景、UI、存档、配置、广告、Native、奖励、Packages、Resources。
- Unity MCP 或等价 Unity Editor 验证方式。

## Related Modules

- `engines/unity/overview.md`
- `engines/unity/project-structure.md`
- `engines/unity/new-project-loop.md`
- `modules/resource-system.md`
- `modules/ui-system.md`
- `modules/save-system.md`
- `modules/ads-system.md`
- `modules/native-bridge.md`

## Principles

- 先识别核心玩法闭环,再瘦身。
- 瘦身目标是保留核心玩法,删除旧商业化、旧 UI、旧广告壳、旧活动、旧 SDK、样例、demo、debug 和无用资源。
- 每次只处理一个 coherent scope,不要把多个风险来源混在同一批。
- 删除前必须证明候选不在核心闭环中,删除后必须做 Unity 可观察验证。
- 旧项目已有核心状态机、玩法脚本或资源组织时,先加薄适配层,不要为了统一而重写玩法。

## Risk Classes

```text
A: 明确删除。非核心 demo/sample/integration,无 GUID、场景、脚本或运行引用。
B: 同步清理。旧业务壳或 SDK 可以删,但必须同时清 BuildSettings、Packages、场景按钮、脚本引用或 Gradle 依赖。
C: 高风险候选。当前证据不足以直接删除,且候选仍贴着核心玩法、UI、奖励、资源或第三方运行依赖;必须小批量迁移/替换后验证。
D: 暂留。无法证明安全,或仍被核心玩法、关卡、资源、构建链路使用。
```

## Steps

1. 读取项目内 `AGENTS.md` / `CLAUDE.md` 和知识库 Unity 规则。
2. 冻结原工程基线,记录 Unity 版本、BuildSettings、主场景、Packages、核心目录和当前 Console 状态。
3. 梳理核心玩法闭环,写入项目 `docs/gameplay-architecture.md` 或等价文档。
4. 建立 keep whitelist,至少包含主场景、核心脚本、核心 prefab、运行时关卡、核心材质/模型/音频、仍被玩法依赖的第三方 runtime。
5. 建立删除候选池,覆盖 demo/sample、旧商店/IAP、旧广告 SDK、旧奖励 UI、旧活动、第三方 integration、debug 工具、未使用场景和未使用资源。
6. 对每个候选做引用扫描:
   - `.meta` GUID 在 `Assets/`、`Packages/`、`ProjectSettings/` 中是否被引用。
   - 类名、命名空间、资源路径、场景名、Resources 路径是否被文本引用。
   - BuildSettings、Addressables、Resources、Gradle、manifest、prefab、scene 是否有入口引用。
   - Unity MCP 可用时,用 AssetDatabase 获取主场景、核心 prefab 和首关资源依赖。
7. 按 A/B/C/D 分级,并在项目 `docs/slimming-plan.md` 中写明证据。
8. 按 batch 执行:
   - A 类可先删 demo/sample/integration。
   - B 类必须在同一批清理引用方,例如 BuildSettings、Packages、场景按钮、脚本 facade、平台依赖。
   - C 类先迁移、保留 GUID、加 facade 或 adapter,验证通过后再删旧壳。
   - D 类只记录原因,不删除。
9. 每个 batch 删除后执行 Unity refresh 或等价重新导入。
10. 检查 Console Error/Exception。
11. 进入主场景 Play Mode,验证核心闭环对象、缺失脚本、核心交互、胜利/失败/下一关或项目等价流程。
12. 在项目既有唯一任务记录中维护进度、验证、风险和下一批；`docs/slimming-plan.md` / 历史日志只保存证据并引用该记录，不维护第二份待办。
13. 如果项目 `AGENTS.md` 要求 commit,验证通过后创建阶段化 commit;否则只记录可提交范围。
14. 继续下一批,直到剩余候选都进入已删除、已替换或 D 类暂留状态。

## Batch Log Template

```text
Batch:
Goal:
Before:
Candidates:
Preserved:
RiskClass:
ReferenceScan:
Deleted:
Moved:
CodeEdits:
UnityRefresh:
ConsoleErrors:
ConsoleExceptions:
PlayMode:
Decision:
Risks:
NextBatch:
Need User:
```

## 阻塞处理

遵循 [授权与局部阻塞](../../shared/workflow.md)。缺乏安全证据的 C/D 类删除、超出授权的影响或冲突用户改动，暂停对应动作并明确缺口；商业主题本身不触发重新确认。工具或设备缺失只阻塞依赖它的验证，继续独立工作。验证失败先定位和修复，无法解决时如实记录，不宣称该批完成。

## Forbidden

- 不要在没有核心玩法闭环文档时先删资源。
- 不要只凭文件夹名删除第三方资源;必须扫描核心 prefab、场景和关卡引用。
- 不要把运行依赖放在 demo/sample 文件夹就直接删除;先迁移到项目目录并保留 GUID。
- 不要为了瘦身同时接 CashOut、新 UI、真实广告或 Native SDK。
- 不要把 `PlayerPrefs.DeleteAll()` 当成瘦身验证手段。
- 不要宣称 Android 验证完成,除非已经完成导出、安装、启动和 logcat 检查。

## Verification

- Unity refresh 成功。
- Console 无新增 Error/Exception。
- 主场景能进入 Play Mode。
- 核心玩法对象存在。
- 缺失脚本数量为 0。
- 核心交互、胜利、失败/重试、下一关或项目等价流程可观察。
- 删除候选的 GUID、类名、路径和 package 引用不再出现在核心运行范围。
