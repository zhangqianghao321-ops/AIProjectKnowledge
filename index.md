# 项目知识索引

[打开中文首页](中文首页.md)

[我要开发一个功能 · Unity 开发交付泳道图](outputs/shared-workflow.html)　｜　[我要还原一款竞品 · 玩法还原泳道图](outputs/competitor-workflow.html)

本文件只做导航,不保存模块规则。稳定规则以 `shared/`、`modules/`、`engines/`、`project-profiles/` 中的真相源为准。

## 使用顺序

工作入口统一见 [AGENTS.md](AGENTS.md),授权、阻塞和验证规则见 [shared/workflow.md](shared/workflow.md)。本索引只负责按任务导航,不额外要求重复读取。

## 功能索引

| 任务 | 必读真相源 | 操作流程 | 相关问题 |
| --- | --- | --- | --- |
| 整理文档、AGENTS 和知识入口 | [shared/workflow.md](shared/workflow.md), [_system/consistency-check.md](_system/consistency-check.md) | [外部文档治理技能](shared/external-skills.md) | - |
| 主动试用和引入新技能、验证技能改版效果 | [主动引入新技能](shared/workflow.md#主动引入新技能) · [技能效果验证](shared/workflow.md#用-darwin-验证技能效果) | [Darwin 技能入口](shared/external-skills.md#darwin-技能入口) | - |
| 竞品解析：价值判断、开发需求与可玩原型 | [阶段与交付](shared/competitor-analysis.md)、[竞品视觉验证规则](shared/competitor-analysis.md#竞品视觉验证规则) | [专项取证工具](shared/external-skills.md) | - |
| APK 启动、功能、缓存与首帧分析 | 目标项目规则与现有证据, [shared/workflow.md](shared/workflow.md) | [外部 APK 分析技能](shared/external-skills.md) | - |
| Unity APK 核心玩法复建 | 目标项目 AGENTS / 当前状态文档, [shared/workflow.md](shared/workflow.md) | [外部 APK 复建技能](shared/external-skills.md) | - |
| 判断项目类型和路径 | `project-profiles/*.md`, [shared/workflow.md](shared/workflow.md) | [recipes/project-onboarding/onboard-unity-project.md](recipes/project-onboarding/onboard-unity-project.md) | - |
| 新建或整理 Unity 项目 | [engines/unity/overview.md](engines/unity/overview.md), [engines/unity/project-structure.md](engines/unity/project-structure.md), [engines/unity/new-project-loop.md](engines/unity/new-project-loop.md) | [recipes/project-onboarding/onboard-unity-project.md](recipes/project-onboarding/onboard-unity-project.md) | [issues/unity/unity-mcp-usage.md](issues/unity/unity-mcp-usage.md) |
| Unity 项目瘦身 | [engines/unity/overview.md](engines/unity/overview.md), [engines/unity/project-structure.md](engines/unity/project-structure.md), [engines/unity/new-project-loop.md](engines/unity/new-project-loop.md), [modules/resource-system.md](modules/resource-system.md) | [recipes/project-onboarding/slim-unity-project.md](recipes/project-onboarding/slim-unity-project.md) | [issues/unity/unity-mcp-usage.md](issues/unity/unity-mcp-usage.md) |
| 理解 Cocos 项目结构 | [engines/cocos/overview.md](engines/cocos/overview.md), [engines/cocos/project-structure.md](engines/cocos/project-structure.md) | - | - |
| 新增 UI 页面 | [modules/ui-system.md](modules/ui-system.md) | [recipes/ui/add-ui-page.md](recipes/ui/add-ui-page.md) | [issues/cocos/popup-conflict.md](issues/cocos/popup-conflict.md) |
| 新增弹窗 | [modules/ui-system.md](modules/ui-system.md) | [recipes/ui/add-popup.md](recipes/ui/add-popup.md) | [issues/cocos/popup-conflict.md](issues/cocos/popup-conflict.md), [issues/unity/unscaled-tween-resume-runaway.md](issues/unity/unscaled-tween-resume-runaway.md) |
| 蓝湖生成 Unity UI | [modules/ui-system.md](modules/ui-system.md), [modules/resource-system.md](modules/resource-system.md), [engines/unity/project-structure.md](engines/unity/project-structure.md) | [recipes/ui/prepare-lanhu-design-assets.md](recipes/ui/prepare-lanhu-design-assets.md) → [recipes/ui/build-unity-ui-from-lanhu.md](recipes/ui/build-unity-ui-from-lanhu.md) | - |
| 新增配置驱动功能 | [modules/config-system.md](modules/config-system.md) | [recipes/config/add-config-driven-feature.md](recipes/config/add-config-driven-feature.md) | - |
| Excel 配置导出 JSON | [modules/config-system.md](modules/config-system.md), [engines/cocos/project-structure.md](engines/cocos/project-structure.md) | [recipes/config/export-excel-to-json.md](recipes/config/export-excel-to-json.md) | - |
| 启动用户上下文 | [modules/session-system.md](modules/session-system.md) | - | - |
| 本地存档和清进度 | [modules/save-system.md](modules/save-system.md) | - | [issues/unity/progress-reset-and-es3.md](issues/unity/progress-reset-and-es3.md) |
| 奖励计算和发放 | [modules/reward-flow.md](modules/reward-flow.md) | [recipes/monetization/add-rewarded-ad.md](recipes/monetization/add-rewarded-ad.md) | [issues/ads/ads-callback-and-reward.md](issues/ads/ads-callback-and-reward.md) |
| 配置大关与关内关进度 | [modules/level-progression.md](modules/level-progression.md), [modules/config-system.md](modules/config-system.md), [modules/save-system.md](modules/save-system.md) | - | - |
| 接入关卡资格型提现 | [modules/level-gated-cashout.md](modules/level-gated-cashout.md), [modules/native-bridge.md](modules/native-bridge.md), [modules/save-system.md](modules/save-system.md) | [recipes/monetization/integrate-level-gated-cashout.md](recipes/monetization/integrate-level-gated-cashout.md) | [Release 回调解析失败](issues/unity/il2cpp-release-withdraw-callback-deserialization.md) |
| 激励视频和插屏 | [modules/ads-system.md](modules/ads-system.md) | [recipes/monetization/add-rewarded-ad.md](recipes/monetization/add-rewarded-ad.md) | [issues/ads/ads-callback-and-reward.md](issues/ads/ads-callback-and-reward.md) |
| Native 调用和回调 | [modules/native-bridge.md](modules/native-bridge.md) | - | [Release 回调解析失败](issues/unity/il2cpp-release-withdraw-callback-deserialization.md) |
| 资源加载和注册 | [modules/resource-system.md](modules/resource-system.md) | - | - |
| 事件通信 | [modules/event-system.md](modules/event-system.md) | - | - |
| Android 构建问题 | [engines/cocos/overview.md](engines/cocos/overview.md), [engines/unity/overview.md](engines/unity/overview.md) | - | [issues/build/android-build.md](issues/build/android-build.md) |

## 项目资料

| Project | Path | Profile |
| --- | --- | --- |
| unity_jam | `/Users/zhangqiang/Desktop/work/unity_jam` | [project-profiles/unity_jam.md](project-profiles/unity_jam.md) |
| MarbleSortBalls | `/Users/zhangqiang/Desktop/work/MarbleSortBalls` | [project-profiles/MarbleSortBalls.md](project-profiles/MarbleSortBalls.md) |
| chips | `/Users/zhangqiang/Desktop/work/chips` | [project-profiles/chips.md](project-profiles/chips.md) |
| Funny-Jam-master | `/Users/zhangqiang/Desktop/work/Funny-Jam-master` | [project-profiles/Funny-Jam-master.md](project-profiles/Funny-Jam-master.md) |
| AntsRebuild | `/Users/zhangqiang/Documents/Codex/2026-08-12/https-h5-cjs001-com-game-ants/work/AntsRebuild` | [project-profiles/AntsRebuild.md](project-profiles/AntsRebuild.md) |
| cocos_game_framework_3.8 | `/Users/zhangqiang/Desktop/work/cocos_game_framework_3.8` | [project-profiles/cocos_game_framework_3.8.md](project-profiles/cocos_game_framework_3.8.md) |
| BlockEase | `/Users/zhangqiang/Desktop/work/BlockEase` | [各国提现平台（配置快照）](project-profiles/BlockEase-withdrawal-platforms.md) |
| Project profile template | - | [project-profiles/_template.md](project-profiles/_template.md) |

## 共享规则

| Purpose | Path |
| --- | --- |
| 全局架构理念 | [shared/overview.md](shared/overview.md) |
| 模块地图 | [shared/module-map.md](shared/module-map.md) |
| 跨项目编码规则 | [shared/coding-rules.md](shared/coding-rules.md) |
| 默认任务流程 | [shared/workflow.md](shared/workflow.md) |
| 术语表 | [shared/terminology.md](shared/terminology.md) |

## 模块真相源

| Module | Truth Source |
| --- | --- |
| UI System | [modules/ui-system.md](modules/ui-system.md) |
| Resource System | [modules/resource-system.md](modules/resource-system.md) |
| Config System | [modules/config-system.md](modules/config-system.md) |
| Session System | [modules/session-system.md](modules/session-system.md) |
| Event System | [modules/event-system.md](modules/event-system.md) |
| Save System | [modules/save-system.md](modules/save-system.md) |
| Reward Flow | [modules/reward-flow.md](modules/reward-flow.md) |
| Level Progression | [modules/level-progression.md](modules/level-progression.md) |
| Level-Gated CashOut | [modules/level-gated-cashout.md](modules/level-gated-cashout.md) |
| Ads System | [modules/ads-system.md](modules/ads-system.md) |
| Native Bridge | [modules/native-bridge.md](modules/native-bridge.md) |

## 引擎规则

| Engine | Docs |
| --- | --- |
| Unity | [engines/unity/overview.md](engines/unity/overview.md), [engines/unity/project-structure.md](engines/unity/project-structure.md), [engines/unity/new-project-loop.md](engines/unity/new-project-loop.md) |
| Cocos | [engines/cocos/overview.md](engines/cocos/overview.md), [engines/cocos/project-structure.md](engines/cocos/project-structure.md) |

## 操作指南

| Recipe | Path |
| --- | --- |
| Add UI Page | [recipes/ui/add-ui-page.md](recipes/ui/add-ui-page.md) |
| Add Popup | [recipes/ui/add-popup.md](recipes/ui/add-popup.md) |
| Prepare Lanhu Design Assets | [recipes/ui/prepare-lanhu-design-assets.md](recipes/ui/prepare-lanhu-design-assets.md) |
| Build Unity UI From Lanhu | [recipes/ui/build-unity-ui-from-lanhu.md](recipes/ui/build-unity-ui-from-lanhu.md) |
| Add Rewarded Ad | [recipes/monetization/add-rewarded-ad.md](recipes/monetization/add-rewarded-ad.md) |
| Integrate Level-Gated CashOut | [recipes/monetization/integrate-level-gated-cashout.md](recipes/monetization/integrate-level-gated-cashout.md) |
| Add Config Driven Feature | [recipes/config/add-config-driven-feature.md](recipes/config/add-config-driven-feature.md) |
| Export Excel Config To JSON | [recipes/config/export-excel-to-json.md](recipes/config/export-excel-to-json.md) |
| Onboard Unity Project | [recipes/project-onboarding/onboard-unity-project.md](recipes/project-onboarding/onboard-unity-project.md) |
| Slim Unity Project | [recipes/project-onboarding/slim-unity-project.md](recipes/project-onboarding/slim-unity-project.md) |

## 问题案例

| Issue | Path |
| --- | --- |
| Ads callback and reward | [issues/ads/ads-callback-and-reward.md](issues/ads/ads-callback-and-reward.md) |
| Unity 弹窗描边文字淡出滞留 | [案例与验证](issues/unity/ugui-outline-fade.md) |
| Unity unscaled Tween resume runaway | [issues/unity/unscaled-tween-resume-runaway.md](issues/unity/unscaled-tween-resume-runaway.md) |
| Unity progress reset and ES3 | [issues/unity/progress-reset-and-es3.md](issues/unity/progress-reset-and-es3.md) |
| Unity MCP usage | [issues/unity/unity-mcp-usage.md](issues/unity/unity-mcp-usage.md) |
| Unity IL2CPP Release 提现回调解析失败 | [事故复盘与诊断](issues/unity/il2cpp-release-withdraw-callback-deserialization.md) |
| Cocos popup conflict | [issues/cocos/popup-conflict.md](issues/cocos/popup-conflict.md) |
| Cocos MRAID physics black screen | [issues/cocos/mraid-physics-black-screen.md](issues/cocos/mraid-physics-black-screen.md) |
| Android build | [issues/build/android-build.md](issues/build/android-build.md) |

## 系统和模板

| Purpose | Path |
| --- | --- |
| AI 工作入口 | [AGENTS.md](AGENTS.md) |
| 知识库目标和使用方式 | [README.md](README.md) |
| 进化规则 | [_system/evolution-rules.md](_system/evolution-rules.md) |
| 更新策略 | [_system/update-policy.md](_system/update-policy.md) |
| 一致性检查 | [_system/consistency-check.md](_system/consistency-check.md) |
| 质量门禁 | [_system/quality-gate.md](_system/quality-gate.md) |
| 冲突处理 | [_system/conflict-resolution.md](_system/conflict-resolution.md) |
| 变更记录 | [_system/changelog.md](_system/changelog.md) |
| Workspace AGENTS 模板 | [templates/workspace-agents-entry.md](templates/workspace-agents-entry.md) |
| Workspace CLAUDE 模板 | [templates/workspace-claude-entry.md](templates/workspace-claude-entry.md) |
| 单项目 AGENTS 模板 | [templates/project-agents-template.md](templates/project-agents-template.md) |
| Unity Android 联调员工 | [岗位说明](templates/unity-android-agent-template.md) · [Agent 配置](templates/unity_android.toml) |
| 跨项目复盘员工 | [岗位说明](templates/retrospective-agent-template.md) · [Agent 配置](templates/retrospective.toml) · [效果跟踪](inbox/observations/retrospective-followups.md) |
| Unity 玩法与业务员工 | [岗位说明](templates/unity-gameplay-agent-template.md) · [Agent 配置](templates/unity_gameplay.toml) |
| Unity QA 员工 | [岗位说明](templates/unity-qa-agent-template.md) · [Agent 配置](templates/unity_qa.toml) |
| 独立代码审查员 | [派工与职责](shared/workflow.md#code-review) · [Agent 配置](templates/code_reviewer.toml) |
| Unity UI Agent 模板 | [templates/unity-ui-agent-template.md](templates/unity-ui-agent-template.md) |
| UGUI 模板生成器 | [templates/unity-ui/UGUITemplateGenerator.cs](templates/unity-ui/UGUITemplateGenerator.cs) |
| 广告调试弹窗模板 | [templates/unity-ui/AdDebugPopupTemplate.cs](templates/unity-ui/AdDebugPopupTemplate.cs) |
| Lanhu 快速制作参考 | [recipes/ui/references/rapid-lanhu-prefab.md](recipes/ui/references/rapid-lanhu-prefab.md) |
| UGUI 模板合约 | [recipes/ui/references/ugui-template-contracts.md](recipes/ui/references/ugui-template-contracts.md) |
| Module 文档模板 | [templates/module-doc-template.md](templates/module-doc-template.md) |
| Recipe 模板 | [templates/recipe-template.md](templates/recipe-template.md) |
| Issue 模板 | [templates/issue-template.md](templates/issue-template.md) |
| Bug note 模板 | [templates/bug-note-template.md](templates/bug-note-template.md) |
| Feature request 模板 | [templates/feature-request-template.md](templates/feature-request-template.md) |
| 关卡资格型提现 Skill | [skills/level-gated-cashout/SKILL.md](skills/level-gated-cashout/SKILL.md) |
| Unity MCP 连接排障 Skill | [skills/unity-mcp-setup/SKILL.md](skills/unity-mcp-setup/SKILL.md) |

## 工作流复用与接续

- [跨项目共享工作流接入](recipes/project-onboarding/adopt-shared-workflow.md)
- [唯一任务记录模板](templates/task-continuation-template.md)
- [测试存档备份失效案例](issues/unity/test-save-backup-restore.md)

## 提案与整理记录

- [BlockPuzzle 复盘示例与案例](inbox/observations/2026-12-03-blockpuzzle-examples.md)：强制引导、连续升档、领奖中间帧、飞行图标落点、长账号字号与广告回调。

- [2026-09-22 工作流复用与知识库梳理](inbox/proposals/2026-09-22-workflow-reuse/tasks.md)：本轮已授权实施，状态见唯一任务记录。
- [2026-12-03 主流程改版时核对埋点和旧测试](inbox/proposals/2026-12-03-gameplay-analytics-regression.md)：待评估，供下一张匹配工单试用。
- [2026-09-15 Agent/Skill 审计](inbox/proposals/2026-09-15-agent-skill-rule-audit.md)：已实施；正文保留修改前历史证据。
- [2026-07-22 启动配置提案](inbox/proposals/2026-07-22-unity-bootstrap-session-config.md)：proposed；采用前与当前模块规则核对，不作为当前未完成任务指令。
