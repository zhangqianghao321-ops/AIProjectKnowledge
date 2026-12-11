# Changelog

## 2026-12-11

- 根据工作流评阅，将历史漏验项的检索放回[开工条件](../shared/workflow-details.md#需求边界与开工条件)，用发光时长示例区分源码查询、运行观察和实施。按实际触发场景整理[返修与取证](../shared/workflow-details.md#减少重复工作)，分列[复盘统计口径](../shared/workflow-details.md#自动复盘与效果验证)。效果待后续匹配工单观察。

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

- 优化[局部改动的派工与验证](../shared/workflow.md#默认执行流程)。由对应实施者从玩家入口验到约定终点，交接集中传递差异和已有证据；共用动效与跨环境验收按各入口和环境的实际差异补测。依据为当日 Toast、开场横幅及提现流程的执行记录，耗时和用量改善待同类工单实测。

- 在[任务接续与分支边界](../shared/workflow.md#任务接续与分支边界)明确同一项目、同一需求跨聊天时先核对原工单，沿用原负责人或接手剩余工作。

- 在[验证范围](../shared/workflow.md#验证范围)明确局部改动的首轮操作与观察终点，在[验证结束条件](../shared/workflow.md#验证结束条件)明确何时交付、何时按关联证据补验其他流程。

- 把同工单的员工接续、派工超时后的实例核对和局部动效首轮实拍写入[共享工作流](../shared/workflow.md#减少重复工作)，并在[效果跟踪](../inbox/observations/retrospective-followups.md)登记提现气泡基线。

## 2026-12-09

- 根据 HappyBlock 用量复盘，把[减少重复工作](../shared/workflow.md#减少重复工作)接入同类项目的首次派工，保留独立 QA 和必要真机验证。[效果跟踪](../inbox/observations/retrospective-followups.md)已登记基线，下单收尾比较响应次数、未缓存输入与首轮漏验。

- 将 HappyBlock 首版画板漏对与两页 Skip 的返修证据补入[原 UI 观察](../inbox/observations/2026-11-27-blockease-ui-alignment.md#happyblock-同项目后续样本2026-12-08-至-12-09)，并在[原效果跟踪](../inbox/observations/retrospective-followups.md)区分原单返修、同项目后续工单与待验的跨项目效果。

- 新增[中文首页](../中文首页.md)，提供 Obsidian 查阅入口，并在知识索引中使用中文分类标题。

## 2026-12-08

- 在[复盘效果跟踪](../inbox/observations/retrospective-followups.md)登记 HappyBlock 隔离 Play 启动干扰、回执与旧存档跨模块恢复的原单证据和下一单复验条件。

## 2026-12-07

- 在共享工作流中加入 [Code Review](../shared/workflow.md#code-review)，明确局部自查与独立审查的触发条件，以及缺陷返修和复验方式。按用户后续确认，独立审查统一派给专职只读 [code_reviewer](../templates/code_reviewer.toml)。

- 记录用户对[主动引入新技能](../shared/workflow.md#主动引入新技能)的长期授权，涵盖隔离试用、以现有流程为基线的真实工单对照，以及验证后的安装和定向启用。

- 在[共享工作流](../shared/workflow.md#用-darwin-验证技能效果)接入 Darwin。QA 或复盘发现可复现的技能缺口时，主 Agent 主动准备候选版并用真实工单对照。[复盘岗位](../templates/retrospective-agent-template.md)交接证据，[跟踪表](../inbox/observations/retrospective-followups.md)保留下次验证入口。

## 2026-12-04

- [复盘岗位](../templates/retrospective-agent-template.md)补充返工归因依据，[共享工作流](../shared/workflow.md)明确由主 Agent 同步被替代的业务口径。[BlockPuzzle 案例](../inbox/observations/2026-12-03-blockpuzzle-examples.md)补入飞行图标落点、长账号字号，并标明连续升档示例的版本变化。

## 2026-12-03

- 收录 [BlockPuzzle 两个验收示例与两个故障案例](../inbox/observations/2026-12-03-blockpuzzle-examples.md)，将[改版埋点与旧测试](../inbox/proposals/2026-12-03-gameplay-analytics-regression.md)登记为待评估提案。

- 在[竞品任务入口](../shared/competitor-analysis.md#竞品任务入口)明确“还原这个游戏”的默认交付范围，以及用代表关调校后继续覆盖全部可恢复关卡的要求。

## 2026-12-02

- 在[收尾与提交](../shared/workflow.md#收尾与提交)明确 Agent 验证和用户体验验收的状态、任务中间产物的清理，以及竞品资源和逻辑证据的留存边界。

## 2026-12-01

- 在[需求澄清流程](../shared/workflow.md#需求边界与开工条件)补充体验问题转验证的时机和业务术语记录方式，在[现有设计记录](../shared/workflow.md#变更文档职责)明确哪些架构选择值得保留理由。

- 依据 Cozy Repair 八关实玩耗时与桌面被占用的反馈，在[独立 QA 派工](../shared/workflow.md#unity-独立-qa-派工)明确后台分层验证、前台输入授权与驱动清理。

## 2026-11-30

- 在[收尾复盘](../shared/workflow.md#自动复盘与效果验证)加入开发、验证时间与工单级 token 统计口径，并补录 Cozy Repair 后续关卡扩展的实测值。

- 将项目或阶段验收完成接入[自动收尾复盘](../shared/workflow.md#自动复盘与效果验证)，沿用既有复盘员工与效果跟踪，同步竞品还原入口和两份泳道图。

- [Cozy Repair 首单复盘](../inbox/observations/2026-11-30-cozy-repair.md)补充了晚到的跨版本运行证据如何交回需求，以及母版与首个运行页面的层级核查。[竞品交接入口](../shared/competitor-analysis.md)

- 将已有视听对照验收扩成[竞品视觉验证规则](../shared/competitor-analysis.md#竞品视觉验证规则)，补齐同状态画面、屏幕适配、目标机证据、分项结论和记录格式，更新索引与泳道图入口。

- 明确[竞品动画、动效、音效与操作反馈验收](../shared/competitor-analysis.md#动画动效音效与操作反馈验收)的场景、证据与待验边界。

- 补齐[APK 取证到工程的交付物](../shared/competitor-analysis.md#apk-取证到工程的交付物)，要求分阶段保存资源清单、逆向实现逻辑与开发需求，并从最终交付入口核对三份资料。

- 根据 Cozy Repair 跳过原包取证便创建工程的实例，将[竞品任务入口](../shared/competitor-analysis.md#竞品任务入口)接入默认工作流，明确 Android 解析及后续建工程的触发顺序，同步竞品泳道图。

## 2026-11-27

- 将 Unity 性能判断接入派工与独立 QA 入口，登记高低风险两类后续工单的效果验证。

- 确认 [Unity 性能通过标准](../shared/workflow.md#unity-性能通过标准) 的移动休闲试用线和[问题闭环分工](../shared/workflow.md#unity-性能问题闭环)，同步开发交付泳道图。

- 增加 [Unity 性能测量指标](../shared/workflow.md#unity-性能测量指标)，按四类玩家场景选测。

- 登记 [Unity 性能基线](../shared/workflow.md#unity-性能基线) 的建档、复用及补采规则。

- 确认 [Unity 性能验证的触发时机](../shared/workflow.md#unity-性能验证的触发时机)，同步开发交付泳道图。

- 明确 [Unity 图集规则](../modules/resource-system.md#unity-rules)：大图独立，每页最大 1024×1024，小图可分多页打包。

- 拆分 [Unity 开发交付](../outputs/shared-workflow.html) 与 [竞品玩法还原](../outputs/competitor-workflow.html) 泳道图，首页分别导航。

- 登记[竞品 Unity 原型母版](../shared/competitor-analysis.md#c--unity-原型工程)，关联项目接入说明和 Addressables 默认资源路径。

- 记录[竞品解析的阶段与交付](../shared/competitor-analysis.md)，明确 A → B → C 的顺序，以及用户选定方向后 A 向 B 交接的内容与启动条件。

- 明确[多系统 QA 分工](../shared/workflow.md#unity-独立-qa-派工)：各系统独立验收，共享余额、道具或存档由其中一名 QA 牵头集成验收，主 Agent 最终交付；同步[三系统泳道示例](../outputs/shared-workflow.html#parallel)。

- 明确[多系统并行派工](../shared/workflow.md#unity-多系统并行派工)，增加[每日任务、签到、抽奖的席位接力示例](../outputs/shared-workflow.html#parallel)。

- 接入 [Unity 玩法与业务员工](../templates/unity-gameplay-agent-template.md)及[自动派工](../shared/workflow.md#unity-玩法与业务派工)，同步[七泳道图与每日任务示例](../outputs/shared-workflow.html#daily)。

- 根据 [BlockEase 三次居中返工](../inbox/observations/2026-11-27-blockease-ui-alignment.md)，将间接影响对齐的改动纳入 UI 员工首例检查，并登记下次同类工单的效果验证。

- 接入[跨项目自动复盘](../shared/workflow.md#自动复盘与效果验证)，按返工和漏验信号派工，在后续匹配任务中验证已实施改进。

## 2026-11-26

- 将日常需求的轻量对齐方式写入[共享工作流](../shared/workflow.md#需求边界与开工条件)，明确单次提问范围和深度访谈的启用条件。

- 在[共享工作流](../shared/workflow.md#需求边界与开工条件)明确产品逻辑与流程的场景对齐、实施交接及 QA 对原始产品依据的独立反查。

- 明确 [Unity UI 员工](../templates/unity-ui-agent-template.md)在制作时按玩家操作主动覆盖受影响的状态，交付前检查状态切换后的布局与点击。

- 新增 [Unity Android 联调岗位](../templates/unity-android-agent-template.md)及[自动派工规则](../shared/workflow.md#unity-android-联调派工)，接入界面修复及独立 QA 交接。

- [Unity QA 岗位](../templates/unity-qa-agent-template.md)加入验收前用例设计、按风险留存和逐项核对自测证据的职责。

- 新增 [Unity QA 岗位](../templates/unity-qa-agent-template.md)，接入[按风险独立复验](../shared/workflow.md#unity-独立-qa-派工)，由主 Agent 协调实现、返修与 Editor 交接。

## 2026-11-25

- 更新 [Unity UI 实现岗位](../templates/unity-ui-agent-template.md)，纳入 Draw Call 与 Overdraw 的分项检查、动态状态与适配、交互生命周期及重新生成或刷新后的验证。

- 在[共享工作流](../shared/workflow.md#unity-ui-制作与验收)接入 Unity UI 员工自动派工，明确混合需求的分工、返修接续和员工不可用时的处理。此机 Codex 实测加载个人 Agent 配置时拒绝符号链接，安装使用普通 TOML 文件，岗位正文仍引用知识库。

- 将 [Unity UI 实现岗位](../templates/unity-ui-agent-template.md)接入 [Codex 个人 Agent 配置](../templates/unity_ui.toml)，明确需求、层级、资源、性能及验证的交付责任，制作方法沿用 ui-build。

- 根据 BlockEase 的 Combo 数字、失败奖励金额、最高分进度文字返修（对应提交 `f3fe2b6`、`31bfdc5`、`6694516`），补充[动态内容居中验证](../modules/ui-system.md#design-verification)，并将[同类返工的知识更新判断](evolution-rules.md#用户指出同类问题再次出现时)接入 UI 岗位交付。

## 2026-11-20

- 记录 [Unity UI 制作与验收的默认技能](../shared/workflow.md#unity-ui-制作与验收)及其与设计评审的分界。

- 将 CodeGraph 接入[共享工作流的调用关系检查](../shared/workflow.md#使用-codegraph-核对调用关系)，加入工作树核对、增量同步和源码回查。

- 按用户要求，将 Ponytail 接入[共享工作流的编码和代码审查环节](../shared/workflow.md#默认执行流程)。

## 2026-11-19

- 按用户确认，将跨项目需求理解、分歧确认和决定复用合并到[共享工作流](../shared/workflow.md#需求边界与开工条件)，明确记录位置，清理已由该段覆盖的重复条款。

- 按用户要求将 Unity UGUI 新建和重制文本统一为 TextMeshProUGUI，同步模板生成与校验。组件和字体规则见 [UI 模块](../modules/ui-system.md)。

- 收录 Block Hex 的 [UGUI 描边文字淡出滞留案例](../issues/unity/ugui-outline-fade.md)，记录半透明帧的定位方法、整段文字合成修复及编辑器验证范围。

## 2026-11-18

- 按用户明确授权，将具体需求对齐的开工判断、确认覆盖范围、新分歧处理及同场景验收合并到共享 workflow；外部 requirements-clarification 技能合并为还原要求、查找分歧、对齐结果、固定验收，按分歧选择表达材料。既有授权、局部阻塞与验证规则继续复用，不增加审批、重复清单或新产品全量需求流程。保留原有未提交修改；现有索引入口继续适用。

## 2026-11-13

- 结合大小需求演练和用户对逐步催办的纠正，补充 workflow 的行为覆盖、实际执行证据与授权内持续推进要求；外部 requirements-clarification 技能补充正反向覆盖检查和受影响跨端边界核对。沿用原授权、轻量任务与唯一记录规则，不扩大只读请求的权限；既有未提交内容保留，不写入产品业务规则。

- 按用户补充要求，合并细化 workflow 的验证范围与结束条件：按 UI、数据、配置、流程、接口和代码的实际影响选择最小充分验证，定向验证不默认扩大为完整过关或全业务回归；保留必需静态检查，明确扩大范围的证据与停止条件。
- 按用户明确授权，将“不得自行增加业务需求、需求不明确先确认再实施”及业务/技术决策边界统一至 `shared/workflow.md`；验证要求并入既有验证章节，保留已有授权与局部阻塞规则。
- Codex 全局 `/Users/zhangqiang/.codex/AGENTS.md` 改为核心摘要及入口，BlockEase `AGENTS.md` 删除重复正文、保留入口与项目术语边界；知识库 AGENTS 同步职责导航。完整规则仅在 workflow 维护，既有未提交内容保留；其他项目文件未批量改写。

## 2026-11-12

- 按用户要求同步 [BlockEase 各国提现平台](../project-profiles/BlockEase-withdrawal-platforms.md)。此项目参考来自 `BloclEase/4b2463d` 的提现格式配置，覆盖 18 国 32 个国家与渠道组合。已登记知识库索引。
- 补齐 BlockEase 提现平台配套资源。按 18 国配置同步 17 张实际引用的透明 PNG，在各国提现平台表添加图片链接，并登记文件校验及 13 个文字渠道。
- 按用户确认补充提现数据来源。线上国家对应的渠道和注册表单内容均以 Android 回包为准，渠道表及图标为 BlockEase 的本地适配快照。记录当前 Unity 表单仍读取本地格式及文案的接入状态。

## 2026-10-16

- 按用户明确授权补强 `shared/workflow.md` 三处责任：追踪需求的关联影响并同步必要改动；收到纠正后在原授权内定位原因、检查同因影响、修复和回归；明确成本或风险变化的升级条件及实施改动的恢复要求。
- 本次为 Level 3 稳定流程规则补充,沿用现有授权延续、局部阻塞、按风险验证、唯一任务记录和现场保护规则；不新增规则体系或重复验收清单。新增条款纳入既有章节,入口与引用保持不变,不需新增索引或修改项目业务规则。原有未提交修改保留；本次仅更新知识库,未部署到其他项目。

## 2026-10-12

- 按用户确认登记外部 docs-governance 与 unity-apk-core-rebuild 能力：新增 `shared/external-skills.md`，更新 index 任务路由和 README 技能维护范围。技能正文和脚本由独立 codex-skills 仓库维护，项目证据仍留项目。
- 本次为 Level 2 能力导航扩展；未复制技能、安装工具、改变模块合同或游戏代码。已核对独立源及本机链接；原有未提交修改保留。

## 2026-10-08

- 按用户授权，从 MarbleSortBalls 已发布共享工作流 v2 与 OpenSpec 配置提炼三项通用规则，补入 `shared/workflow.md`：变更文档职责、轻量任务升级时机、逐步更新状态与验证证据。此前已有唯一任务记录与分层验证要求，本次补齐触发条件和执行时机。
- 范围为已授权的稳定流程规则扩展；知识库继续使用 `inbox/proposals/`，现有接续模板与接入 recipe 引用统一流程，无需新增入口或复制规则。未迁移 Marble 业务、Unity 约束、专用脚本或历史任务，未部署其他项目。

## 2026-09-22

- 按用户授权补充 MarbleSortBalls 实战工作方案并梳理知识库：统一流程增加同一任务接续、分支边界、测试备份可恢复门禁和提交后收尾；新增跨项目接入 recipe、接续模板与存档备份失败案例。属于已授权的流程规则扩展，不改业务合同。
- 修正 Unity onboarding/slimming 中主题式重复确认与平行进度记录，限定完整接入适用范围；Save 明确授权清理范围，Marble profile 标注历史快照并移除过时绝对构建禁令。导航改为可点击引用，登记历史提案状态。
- 来源、审计结论、验证与提交状态见 `inbox/proposals/2026-09-22-workflow-reuse/tasks.md`。仅整理知识库，未部署其他项目；原有 Native 修复资料保留并与本轮提交分离。

## 2026-09-17

- 按用户要求同步 unity_jam 2026-09-16 提现事故：新增 `issues/unity/il2cpp-release-withdraw-callback-deserialization.md` 与脱敏设备日志摘录，记录原始现象、跨安装包时间线、Release 反射 DTO 构造函数裁剪根因、运行时日志被关闭的排查障碍、Unity 局部修复和 `24ebcce` / `6d6f6fb` 提交。明确最终恢复来自用户真机反馈，修复前成功样本不作为修复后回归，独立保存隐患未修复。
- Level 1/2 事实与模式补充：更新 `unity_jam` profile 的实际 Native 入口、索引和 Native 模块问题导航；在唯一提现验收清单增加目标 Release 裁剪/反射验证与日志可观测性检查。未改变业务合同、Native 接口、存档规则或其他项目实现。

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

## 2026-10-28 APK 专项分析技能入口

- 按用户参考 REA 优化拆包技能的要求，登记 codex-skills 的 apk-analysis 入口，并与 Unity 完整复建区分。
- 技能正文与引用仅维护在独立技能源；知识库只更新 external-skills/index 导航，不改产品模块规则或项目 profile。
- 已检查 shared/workflow 与技能路由一致性；具体工具与运行可用性仍以任务现场验证为准。
