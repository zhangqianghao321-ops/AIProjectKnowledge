# Changelog

## 2026-12-10

- 根据下方 HappyBlock 两题同题复测及用户确认，将能从当前源码直接核实的单一事实查询设为[默认由主 Agent 只读办理](../shared/workflow.md#默认执行流程)。需要运行验证、跨端排查或独立判断时按岗位派工。玩法和 UGUI 派工前先通过同一入口判断。高风险改动沿用独立审查和 QA 的触发条件。

- 将[共享工作流入口](../shared/workflow.md)缩为四个判断和专项导航，原章节链接保留入口锚点。[独立审查](../shared/workflow-details.md#code-review)和[独立 QA](../shared/workflow-details.md#unity-独立-qa-派工)沿用原触发条件。按用户授权在当前 HappyBlock 工作树试跑两张只读事实查询，由主 Agent 直接核对调用点和自动隐藏条件。

  | 试单与首轮结果 | 从宣布查询到报告结果 | 查询阶段模型响应 | 未缓存输入 token |
  | --- | ---: | ---: | ---: |
  | Toast 展示至自动隐藏为 5 秒，含淡出（`UIManagerToast.ShowToast` → `ToastView.Update`） | 10.7 秒 | 3 | 1,700 |
  | 满行消除的底层发光显示 0.65 秒（`ClearComboPresentation.Line` → `FullLineClearGlow.Update`） | 5.8 秒 | 1 | 264 |

  两项均按当前源码回答，交接 0 次。时间按本地会话相邻进度消息计；响应用量按该区间内的唯一响应 ID 计，未缓存输入为输入减缓存输入。首轮直办共用聊天 `01a25fd4-51ed-77f2-a1b9-b6d0e206d65a`，两项均有调用点和时长依据。

  随后在同一 HappyBlock 工作树中，每题另起独立聊天，使用改版前的 270 行工作流快照，由主 Agent 派给 `unity_ui`。题面未提供首轮答案。下表的查询区间从协调者首次宣布查询至报告结果，用量合计主会话和执行会话，按响应 ID 去重；另列完整回合，方便复核计量边界。

  | 旧流程独立聊天 | 查询区间耗时 / 响应 / 未缓存输入 | 完整回合耗时 / 响应 / 未缓存输入 | 与直办答案对照 |
  | --- | --- | --- | --- |
  | Toast `01a25fd8-9168-7153-bde2-628218736d35` | 45.4 秒 / 11 / 92,038 | 49.9 秒 / 12 / 93,166 | 一致，补充末段淡出为 0.3 秒。 |
  | 满行发光 `01a25fd8-9496-7ae3-813a-9256f407e561` | 46.9 秒 / 12 / 83,327 | 51.4 秒 / 13 / 84,915 | 一致，补充取消时可提前隐藏。 |

  两题均为源码设定查询。直办沿用已有上下文，旧流程各自新开主、子会话，两组的启动与缓存条件不同。这次结果支持对同类单一事实查询默认直办的建议，无法单独估算派工开销或一般节省比例。本次复测仅记录判断，入口仍按已授权的试行范围执行。

## 2026-12-04

- [复盘岗位](../templates/retrospective-agent-template.md)补充返工归因依据，[共享工作流](../shared/workflow.md)明确由主 Agent 同步被替代的业务口径。[BlockPuzzle 案例](../inbox/observations/2026-12-03-blockpuzzle-examples.md)补入飞行图标落点、长账号字号，并标明连续升档示例的版本变化。

## 2026-12-03

- 收录 [BlockPuzzle 两个验收示例与两个故障案例](../inbox/observations/2026-12-03-blockpuzzle-examples.md)，将[改版埋点与旧测试](../inbox/proposals/2026-12-03-gameplay-analytics-regression.md)登记为待评估提案。

## 2026-09-22

- 按用户授权补充 MarbleSortBalls 实战工作方案并梳理知识库：统一流程增加同一任务接续、分支边界、测试备份可恢复门禁和提交后收尾；新增跨项目接入 recipe、接续模板与存档备份失败案例。属于已授权的流程规则扩展，不改业务合同。
- 修正 Unity onboarding/slimming 中主题式重复确认与平行进度记录，限定完整接入适用范围；Save 明确授权清理范围，Marble profile 标注历史快照并移除过时绝对构建禁令。导航改为可点击引用，登记历史提案状态。
- 来源、审计结论、验证与提交状态见 `inbox/proposals/2026-09-22-workflow-reuse/tasks.md`。仅整理知识库，未部署其他项目；原有 Native 修复资料保留并与本轮提交分离。


## 2026-09-15

- 按用户对 AGENTS/Skill 审计的修改授权实施 Level 3 指令治理调整：`shared/workflow.md` 成为授权延续、局部阻塞、验证范围与结束条件的唯一来源；缩减根入口和模板重复阅读,调整知识提案授权/去重与按影响范围的一致性检查。
- 合并提现验收到 Skill acceptance checklist,Skill 和 module/recipe 引用该清单；保留业务合同、显式调用策略、交易幂等及 Android Deferred 边界。明确 MCP 本地连接配置授权范围与单次重连后的独立工作。
- UI 验收和阻塞条件集中到 `modules/ui-system.md`,同步蓝湖 recipe、快速参考和 UI 模板；允许项目组件例外、等价设计资料与不适用字段,时间/修正次数改为观测指标。事实证据与行为授权分离,允许有证据范围的不确定陈述。
- 迁移范围为本知识库文档及本地 Skill；未同步其他游戏仓库已复制的模板,未改变游戏运行代码或业务协议。审计提案记录在 `inbox/proposals/2026-09-15-agent-skill-rule-audit.md`。

## 2026-09-04

- Level 2 扩展：重写 `issues/unity/unity-mcp-usage.md`，固定 HTTP 单端点一致、Node 版本与显式稳定运行时、直接工具结果权威性、短 preflight、单次重连停止条件、域重载恢复与进程/沙箱误报边界；`recipes/project-onboarding/onboard-unity-project.md` 只引用 canonical issue 并加入 preflight，新增可复用 `skills/unity-mcp-setup/SKILL.md`。
- Level 1 事实：新增 `project-profiles/unity_jam.md`，记录 Unity `2022.3.62f3`、MCP package `0.82.4`、HTTP `21886`、三层配置入口及 Node 22 直连探测；同步去重补齐 MarbleSortBalls 的三层 endpoint/Node 22/直连权威事实，并在 `index.md` 登记新 profile 与 Skill。

## 2026-09-02

- 将 MarbleSortBalls 已验证的“蓝湖 → Unity Prefab”流程同步为通用两阶段工作流：新增 `recipes/ui/prepare-lanhu-design-assets.md`，重写 `recipes/ui/build-unity-ui-from-lanhu.md`，并补充 45 分钟快速制作参考、UGUI 模板合约及两份可复制模板源码。同步更新 UI/Resource 稳定规则，固定设计证据优先级、@2x 重采样、精确坐标映射、单次量化视觉修正和功能门禁；项目 recipe 只做执行编排，不建立第二套 UI/资源真相源。
- 新增 `modules/level-progression.md`：沉淀配置化大关/关内关机制，固定 `Level + 1-based SubLevel` 的推进、失败、重进、UI 和 adapter 语义，将普通/复合范围、关内关数量、循环及显隐全部交给配置；同时明确早期分关变化会引起后续内容序号与资源状态迁移。更新 `AGENTS.md`、`index.md`、`shared/module-map.md` 和关卡提现 Skill 路由；暂不创建独立 Level Progression Skill 或 recipe。
- 新增 `modules/level-gated-cashout.md`：基于 MarbleSortBalls 已验证实现和用户逐项确认，沉淀“USD 现金余额 + 大关资格 + 可配置降档 + 固定间隔复提 + Native transactionId 幂等结算”的跨引擎业务真相；明确 `canReceive`、四参数 `showWithdraw`、唯一成功回调和保存后 ACK 边界。该模块不包含奖励算法、广告倍率或标准埋点。
- 新增 Unity recipe `recipes/monetization/integrate-level-gated-cashout.md`，要求先映射目标项目既有 Config、Session、Save、UI、Currency、Native 和玩法 adapter，再补最小缺口；禁止复制 MarbleSortBalls 整套基础框架。
- 新增显式调用 Skill `skills/level-gated-cashout/SKILL.md`、配置示例、来源证据、验收清单和 MarbleSortBalls 临时提现 PNG。Skill 未安装到全局目录；蓝湖稿优先，临时资源只在设计未交付时使用。
- 更新 `AGENTS.md`、`README.md`、`index.md`、`shared/module-map.md` 和 `modules/native-bridge.md`，登记 Skill、模块、recipe 及专项协议所有权；同步修正 `project-profiles/MarbleSortBalls.md` 中已经过时的 CashOut 暂缓描述。范围为 Level 2 扩展模式和已验证项目事实，未改变现有 UI、Save、Reward、Ads 或 Native 基础模块责任。

## 2026-08-26

- 新增 `issues/cocos/mraid-physics-black-screen.md`：沉淀 Cocos web-mobile 试玩在 Unity Ads Tester/MRAID `blob:` URL 环境下因默认 `physics-ammo` 的 Bullet WASM 初始化失败而在首场景前黑屏的根因、诊断顺序和修复分支。明确区分无需物理项目关闭 Ammo 与必须物理项目切换 `physics-cannon`，并记录诊断脚本必须放在最终 HTML `<head>` 且验证后移除。来源为 `jam_playable` 和 `MarbleSortBalls_playable` 的已验证项目事实；未修改 Cocos 全局架构规则。
- 补充该 Issue 的试玩工程默认基线：无物理则不打包物理模块；有物理则按玩法选择后端；MRAID/Unity Ads Tester 默认避开 `physics-ammo`，只有在目标容器完成 Ammo WASM 验证且确有 Bullet 特有需求时才允许例外。

## 2026-08-20

- 更新 `project-profiles/MarbleSortBalls.md` 和 `issues/build/android-build.md`：记录 Pixel 2 XL（Android 11 / Adreno）在 Unity `2022.3.62f3` + URP Vulkan 路径内容不显示、强制 OpenGLES3 后真机恢复的项目事实及 A/B 诊断方法。范围为已验证项目事实和 Android 构建问题诊断参考，未建立跨项目强制禁用 Vulkan 的通用规则。

## 2026-08-18

- 新增 `issues/unity/unscaled-tween-resume-runaway.md`：沉淀 Unity 非缩放时间自循环 Tween 在后台恢复首帧发生同帧失控续链的症状、根因、诊断、局部修复模式和验证方法；同步更新 `index.md`。范围为已验证的跨项目 Unity issue，没有修改 UI、奖励模块或 recipe 的稳定规则。

- 更新 `project-profiles/AntsRebuild.md`：记录复活/速度升级弹窗最终量化误差、正式截图哈希、视觉收敛后的 EditMode 20/20、Editor 范围 PlayMode 22/22 和五关独立实玩结果；同步明确安全区、实体震动、后台恢复及平台侧验证不再执行。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：记录随机排可见位移确定性修复、最终 60fps 轨迹哈希、三张道具截图重拍，以及安全区/实体震动/后台恢复不属于当前 Editor 验收门禁。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：按用户最新决定将完成条件统一收敛为 Unity Editor 内的表现、功能、交互、动画、关卡、道具和音效；移除平台构建、安装包、静态包信息与设备侧验证任务。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：按目标第 5/10 关重复证据补齐第 3–12 关白兔主题三段式背景，并通过布局/主题专项验证第 13 关不外推。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：按目标第 5/10 关直接证据接入提取的 `ShadowBG.png` 关卡号底板和标题描边，并重新拍摄五个指定关卡。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：记录五个指定关卡截图在 HUD 清理后全部重新拍摄并目视复核，旧截图不再作为当前证据。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：记录设置弹窗修正后的完整 Editor 回归，EditMode 20/20、PlayMode 当前范围 22/22，并同步本轮重新生成的两份 60fps 轨迹哈希。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：记录主 HUD 删除无目标证据的独立“重开”和速度等级调试文字、重新开始迁入目标资源设置弹窗，以及三项 Editor 专项和设置截图证据。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：当前验收范围进一步明确为 Unity Editor 内的表现、功能、交互、动画、关卡、道具和音效；APK、ADB、Android 真机性能、安全区、实体震动和后台恢复不作为门禁。同步 PlayMode Editor 范围 22/22、14 个目标音频注册及实际触发链。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：按用户决定将当前验收范围收紧为 Unity Editor 内的表现、功能、交互、动画、关卡和道具，平台构建与设备侧证据不再作为门禁；同步最终动画轨迹哈希及随机排最大位移 290 anchored pixels。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：修正棋盘 View 必须保持关卡宽高比的项目事实，并记录项目侧射手入槽/队列前移与随机排 60fps 轨迹基线。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：目标端已合法完整通关第 11 关并进入第 12 关，确认第 3–12 关使用同一白兔框、第 12 关图案为汉堡；禁止外推边界移动到第 13 关，并记录包含该映射的最新 APK。范围为项目事实，未修改通用稳定规则。

## 2026-08-14

- 更新 `project-profiles/AntsRebuild.md`：目标端已合法进入并操作第 11 关，确认第 3–11 关继续使用同一白兔框，第 11 关图案为带光环和翅膀的女孩；第 12 关以后禁止外推。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：同步目标端已合法完整通关第 1–10 关、第 3–10 关同一白兔主题、禁止外推第 11 关以后，并记录包含最终层级修复的 APK（2026-08-14 08:02:05，59,679,751 bytes，SHA-256=`af650c5441467d4636737a361649fbbb9f18f3e367498101b7b8e0d7f3e18340`）。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：目标第 6 关已真实完整通关，记录成功证据 SHA-256=`104d456c263a58b996ac5cc2c7f1635e2da5b5e53630c5fe61d60c204ea33da8`。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：目标第 5 关已在合法进度下完整成功并进入第 6 关；记录第 6 关新的白色尖耳动物框证据及禁止未匹配资源前猜测接入。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：记录目标第 5 关失败/复活与四道具真实证据，将项目复活规则校正为保留等待盒并新增 1 槽、速度×2 校正为 2.0 倍，并更新 PlayMode 23 项回归和 APK SHA-256=`968d5075141f47f988bda53e6e0ba38ca663ea552f2137b662b34a3c2530589d`。范围为项目事实，未修改通用稳定规则。
- 更新 `project-profiles/AntsRebuild.md`：记录目标默认首关皮肤实测、首关两行/高关四行队列、安全区层级、离线倒计时、震动门控、最终 APK 哈希和无 Android 设备证据缺口。范围为项目事实，没有修改通用稳定规则。
- AntsRebuild 项目 profile 补充目标第 1/2 关默认皮肤、第 3/4 关白兔主题的合法浏览器证据，并明确禁止外推第 5 关以后。
- 更新当前 Android 验证 APK SHA-256 为 `d5f42a829d627f04ce68336e46231f0840aed9ae611c5dcf5ffbc05b65c4a709`。

## 2026-07-22

- 更新 MarbleSortBalls profile:记录 Foundation C 的 fail-fast Bootstrap、Native/Editor/fallback Session provider、`getCommonParm`、安全 default 用户迁移、数字 ID Language、CountryContext、Excel 配置源和验证结果。
- 新增 proposal `2026-07-22-unity-bootstrap-session-config.md`,提议明确 Unity ConfigKeys/ConfigLoader/ClientConfig、NativeBridge/Session、Language/CountryContext 和 enterGame 时序边界;稳定 modules 暂未直接修改。

## 2026-07-20

- 新增 MarbleSortBalls 项目硬规则:所有 Unity 状态操作、验证、平台切换和导出入口必须通过 Unity MCP,禁止直接调用 Unity batchmode 或手工操作 Editor。
- 新增 `project-profiles/MarbleSortBalls.md`,记录项目路径、Unity/MCP 版本、核心玩法入口、保护资源、当前 scaffold 缺口、Android 阶段边界和验证结果。
- 更新 `index.md`,将 MarbleSortBalls 加入项目 Profiles 导航。
- 同步 MarbleSortBalls Foundation A/B 进度:ProjectGameAdapter、Bootstrap、Session、真实最小 ConfigLoader 和 ResourceRegistry 已实现并通过 Unity 烟测;CashOut、UI、真实 Native 和真机验证仍暂缓或阻塞。
- 同步 MarbleSortBalls Android 19B:可复现 Unity 导出、MCP Player 过滤、共享壳同步和 Debug APK 构建已通过;记录 APK 哈希、通用壳与 Unity 包名差异以及无设备阻塞边界。

## 2026-07-17

- 更新 `AGENTS.md`,明确所有 Excel 读取、写入、批量修改、公式或格式调整和结果校验必须直接使用 Python,并优先复用项目现有 Python 脚本。
- 更新 `modules/config-system.md` 和 `recipes/config/export-excel-to-json.md`,让 Excel 配置源表操作引用全局 Python 规则,同时保留项目统一导出工具作为 JSON 导出入口。

## 2026-07-09

- 新增 workspace 级入口模板 `templates/workspace-agents-entry.md` 和 `templates/workspace-claude-entry.md`。
- 更新 `templates/project-agents-template.md`,明确项目内文档和代码优先描述项目事实。
- 更新 `README.md` 和 `index.md`,记录 `/Users/zhangqiang/Desktop/work/AGENTS.md` 作为 workspace 入口。
- 新增 `modules/session-system.md`,将轻量用户上下文启动流程沉淀为通用模块规则;明确不包含账号态、token、过期、重登、游客转正、账号切换和服务端校验。
- 补充 `modules/session-system.md` 的内容清单、模块作用、边界、兼容规则和冲突检查结果。
- 新增 `recipes/config/export-excel-to-json.md`,沉淀 Cocos Excel 配置导出 JSON 流程。
- 更新 `modules/config-system.md` 和 `engines/cocos/project-structure.md`,记录 `tools/config`、`tools/jsonOut`、`tools/tools/change2json.py`、`assets/resources/config` 的配置工具链边界。
- 新增 `project-profiles/cocos_game_framework_3.8.md`,记录 Cocos 通用框架模板和 Excel 导出工具。
- 更新 `project-profiles/chips.md`,记录示例项目中的 Excel 导出工具路径。
- 重构 `index.md`,从文件清单升级为按任务导航的功能索引,并保留完整文件地图。
- 新增 `recipes/project-onboarding/slim-unity-project.md`,将 Unity 项目瘦身方案沉淀为可复用流程;更新 Unity onboarding recipe 和功能索引。
- 新增 `recipes/ui/build-unity-ui-from-lanhu.md` 和 `templates/unity-ui-agent-template.md`,将 `unity_jam` 中蓝湖拼 UI 的经验沉淀为 Unity UI 生成流程和 agent 模板;更新 UI recipe 和功能索引。

## 2026-07-06

- 创建第一版 AIProjectKnowledge。
- 以 `/Users/zhangqiang/Desktop/work/chips` 作为 Cocos Creator 模板项目。
- 以 `/Users/zhangqiang/Desktop/work/Funny-Jam-master` 作为 Unity 模板项目。
- 建立受控进化机制: update levels, consistency check, conflict resolution, single source of truth。
# 2026-08-13

- 新增 `project-profiles/AntsRebuild.md`：记录 1367 关、Connected/Hidden、四道具、五关 UI 通关、Android 构建和长 PlayMode MCP 回传限制。范围为项目特有事实，没有修改稳定模块规则。
# 2026-08-14 AntsRebuild 目标端第 4 关成功与第 5 关主题

- 目标 H5 在未修改 Cookie、localStorage 或私有状态的合法进度下完整通关第 4 关并进入第 5 关。
- 新增项目事实：第 5 关继续使用浅蓝背景和白兔棋盘框；彩色几何矩形属于像素图案，不是 UI 相框。
- 更新 `project-profiles/AntsRebuild.md`；未修改通用稳定规则。
- 第 5 关主题修正后重新构建 Android 验证 APK，SHA-256=`ee6b265a17b218144d0e5009489d769f6ebfb6fd45da1aa685daff85669280a5`。
