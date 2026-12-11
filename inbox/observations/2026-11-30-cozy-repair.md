# Cozy Repair 还原流程复盘

本单的验收范围是做成一笔可独立游玩的维修单，从接单到交付。范围很早就已确认。实际返工发生在四次交接：解析到建工程、取证到开发文档、母版到业务页面、功能自测到还原验收。主 Agent 对开工判断与最终交付负责。

| 交接点 | 本单实际偏差与影响 | 最早可发现的位置和负责动作 |
| --- | --- | --- |
| 竞品链接 → 开工 | 首次解析停在商店资料，选定一单后就创建工程。后续取包才从 LevelPlan 第一条确认是佐伊的双铃闹钟，早期收音机示例因此返工。 | 主 Agent 收到商店搜索链接时先核应用与包名，执行专项解析；在建工程前从原包找出本次要玩的那一单，把关卡、设备和选择依据放进需求。 |
| 拆包 → 可交接资料 | 有提取物和分析过程，首轮交付仍漏了三份可独立使用的资料，用户再次索要才补齐。现在三份文件都存在，拆包结论对应 1.0.99（116）。 | B 阶段交接时，主 Agent 从准备交付的入口打开资源清单、逆向逻辑和需求，把同一个实例从资源、程序、玩家动作一直追到验收例子。 |
| 母版 → 首个业务页面 | 母版 Main 实际只有 UI、Pop 两个容器；公共模块推荐十层。CozyRepair 又将 WorkshopBackdrop 与 ClockWorkshop 直接挂到 Canvas。截图能看到页面，但开发和 QA 都漏查挂载路径。 | 复制前核对模块、母版和项目实际约定；首个页面运行时检查实例的父节点。十层属于推荐项，是否迁移母版及已有工程须作为工程事项单独处理。 |
| 可玩 → 还原验收 | 初期跑通的是复建版，缺少原作同场运行证据。后续双方实录才确认拖工具、选择清洁对象、可擦的正面区域、装箱和票据有差异。将单侧证据用于双侧判断，导致用户追问参考从哪里来、Editor 是否真正运行。 | B 阶段先采最能改变实现的操作。本单只要观察“玩家怎样卸下第一颗螺丝”，就能区分点击删除和拖工具拧出。C 阶段由独立 QA 从正式入口复现命中、未命中和完成，分别记录动作、反馈与结论。 |

## 原作实录纠正了什么

- 商店版 1.0.105（121）中，短点螺丝或原地按住未取下；拖动工具并保持后，螺丝随声音移入碟中，计数增加。复建版按住约 0.93 秒没有声画变化，松手后零件直接消失。
- 原作拆完六件后出现两个刷子入口。本次先清钟身、再清后盖；刷过钟面数字附近，局部露出浅色底，进度由 50% 增到 64%。复建采用后盖优先，中央区域有刷声却无清洁变化。旧包排除一个污渍节点不能推出新版整个表盘都不可擦。
- 原作完成后自动装箱、封箱、回柜台，发票逐项出现并盖章。这一局为拆洗 6、细心 1、归还旧照片小费 5，共 12；复建这一局为 8。两个版本和操作条件不同，旧照片小费的完整触发条件仍待验证。
- 原包、商店图、同源网页版分别解决不同问题。网页版首单是遥控器，不能作为 Android 闹钟首单的逐帧基准。初次模拟器出现洋红材质，切换图形后端才得到可用画面。后续在柜台测得软件渲染下 720×1280 约 11.8 FPS、432×768 约 27 FPS；这约束对节奏与跟手感的判断，真机表现仍待验。

[原包与首单定位](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/取证记录.md) · [APK 资源清单](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/竞品拆包资源清单.xlsx) · [逆向实现逻辑](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/首单逆向实现逻辑.docx) · [首单需求](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/首单玩法需求.docx) · [商店版实录与九组画面对照](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261130-visual-recheck/android-store-1.0.105/原作首单复验.md)

## 改进及验证状态

首单复盘时，返修已补齐自动触发、三份交付物与视觉验证规则。本次沿用同一入口，补充了晚到或跨版本证据回到需求的处理方式，以及母版、正式场景和运行实例的核对。当时原单已有可玩的交付闭环与分项差异记录；还原偏差、母版迁移及真机体验均有待后续工作。下一张独立竞品单将检验这些动作能否在用户提醒前发生，原单返修不计入该效果。[竞品流程](../../shared/competitor-analysis.md) · [下一单效果跟踪](retrospective-followups.md)


## 同项目扩至 449 单后的发布复验

最初约定的一单与后续扩展分别验收。前表记录首单首次交付时的偏差。随后母版的常驻页、弹窗已在 Play Mode 验证分别挂到 UILayer、PopupLayer；业务场景中也实际采到 GameLayer/WorkshopBackdrop 和 UILayer/ClockWorkshop。后续又以原包网格、角色立绘及运行相机核对二维、三维构成。原单的工程返修已有实例级证据。[母版运行记录](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261130-rework/framework/play-mode.txt) · [业务实例层级](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261130-rework/qa/hierarchy.tsv) · [二维三维验收](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261130-dimensions/qa/二维三维验收.md)

| 发布时要回答的问题 | 本次可复查的结果 |
| --- | --- |
| 一共有多少可玩的订单 | 1.0.105（121）的安装包覆盖前 100 单，客户端取得的清单覆盖 101–449，349 份下载包逐一核过大小和 SHA-256。450、451 只有计划记录。最早在清点内容时对照关号、可用模型与配方，就能定下 449 单的发布范围。[资源来源与取舍](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/campaign-notes.md) |
| 这些数据是否能走完业务 | 复核 Play Mode 矩阵，关号 1–449 连续且唯一，449 个中途恢复检查均为 OK，故障栏全空；合计完成 10,250 次拆卸、4,246 个表面或装饰任务、983 个棋盘任务。拆装和笔画通过业务接口驱动，第一行走通用数据。实际玩家首单的专用钟表入口另有记录。[逐关运行结果](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/qa/unity-playmode-449.tsv) |
| 玩家从哪里进入，能否续玩和收尾 | 带临时输入探针的桌面 Player 点击首单发票进入第二单；第二单在取下一颗螺丝后退出并冷启动续玩，逐项修理、复装、上色并完成交付。另外抽验九类棋盘的屏幕输入；末单从有效完成存档启动，核对末单发票和重玩。正式包移除探针后构建成功并取得启动画面。[独立 QA 与操作记录](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/qa/独立验收.md) · [发布构建结果](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/qa/release/build-result.txt) · [正式包首屏](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/qa/release/01-counter.png) |
| 与原作的行为对得上吗 | 商店版第二单实测电池盖擦完一面停在 50%，翻面仍有污渍；前壳喷紫色约 96% 时可点击完成，发票 $11。复建第二单已测翻面、上色及手动确认，发票同为 $11。原作对照集中在前两单；其余关卡的逐关声画、11 个未显式指定题号任务的原作抽题顺序及 Android 复建版本机表现仍缺对应证据。[第二单原作带声节选](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/qa/android/android-order2-scenes.mp4) · [业务回归边界](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/business-replay/README.md) |

本次最容易误判的是涂装。早期 Player 探针已走到交付，实际画面里的前壳却仍是黄色。主 Agent 和 UI 回看画面才发现，整机复装后后壳遮住了配置中的涂装面，交付断言只检查了阶段变化。后续遇到同类外观任务，UI 在首次提测时给出起始、局部变化及完成后的成品，独立 QA 从玩家入口确认目标表面变色、屏框和按键保留原色，再核对交付后的外观。第二单已用这组证据复验。[涂装与发票画面](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/second-order-visual.jpg)

这次证明，同一项目内可以用逐关数据守住发布范围，再用真实玩家入口找回业务回放看不到的断点。它没有重新经历“只给一个新竞品链接”的开工条件。下一张独立工单仍需检查首次派工与交付是否主动完成，以及用户是否还需提醒。[同一条效果跟踪](retrospective-followups.md)

## 后续关卡扩展的时间与 token

统计范围从用户提出“将后续的关卡也完成”到首次交付 449 关版本。首单、此前返修和交付后的复盘另属其他任务。以下为 2026-11-30 上海时间，取到秒。

| 指标 | 起止事件 | 实测 |
| --- | --- | --- |
| 总历时 | 19:49:06 需求进入 → 20:48:38 首次交付 | 59 分 31 秒（按原始毫秒计算） |
| 开发至出包跨度 | 19:49:17 开始执行 → 20:46:55 正式构建成功 | 57 分 38 秒，包含等待验证、返修及构建 |
| 验证跨度 | 19:50:40 原作首次实际录制 → 20:47:52 正式包启动首屏留证 | 约 57 分 12 秒，终点取截图文件修改时间 |

两段工作并行。449 关最后一次 Unity Play Mode 回归单次运行 40.02 秒；验证跨度还涵盖原作取证、独立 Player 操作和修复后复验。[原作操作时间表](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/qa/android/actions.tsv) · [逐关运行计时](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/qa/unity-playmode-result.txt) · [正式构建记录](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/qa/release/build-result.txt)

用量以本机同日会话日志中根任务 `01a22c49-8a41-7ed1-b1c8-3a87ace601b1` 的 `token_usage_record` 为准，按 `response_id` 去重后共 1,336 条。输入 **182,099,201**（含缓存输入 **179,928,576**），输出 **300,970**，合计 **182,400,171 token**。其中主 Agent、玩法、UI 和独立 QA 共 166,321,929，系统辅助调用共 16,078,242。按根任务归属纳入子 Agent 收尾响应，后续复盘回合单独核算。[主会话日志](/Users/zhangqiang/.codex/sessions/2026/11/30/rollout-2026-11-30T15-50-19-01a22b6e-eada-7d32-8721-9bd7470b3626.jsonl.zst)

## 发布后的正式 Editor 返修

用户在原工程完成首单时感觉操作磕绊，第二单点击主板后看到空绿板。QA 用原存档、原 Main 场景、1080×2160 Game 视图和 0.29 倍显示缩放复现。界面已显示标题、重置键和 2% 进度，但 4×4 格子及三对端点不可见，Console 没有对应报错。[用户现场截图](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/campaign/editor-retest/reported-board.png)

前次 449 关矩阵从业务层驱动操作，证明合法输入可以解题。桌面 Player 的抽验通过 UGUI 射线命中和事件派发完成，正式发布包则留下了柜台首屏。三者都没有检验用户在正式 Editor 恢复该存档时，能否看到端点并用系统鼠标完成配对。最早可在原有的第二单棋盘抽验中直接取当前入口的画面，确认格子与端点可见，再用鼠标从可见端点拖到同色端点，核实画面上的线路和任务状态一起更新。下次遇到同类交互改动，在已有代表用例补这一步，无需全关增加鼠标回放。

首单的隔离 Editor 将同一轨迹拆成 12 段，经 UGUI Raycast 操作并比较刷洗手势的同步主线程耗时。钟身 18 笔的 P95 从 6.59 ms 降到 3.77 ms，后盖 22 笔从 4.44 ms 降到 1.42 ms。该数据覆盖射线检测与事件分发，桌面输入到显示的延迟、持续帧率和玩家主观手感仍需分别取证。[首单耗时对照](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261130-first-order-input/刷洗耗时.tsv)

正式 Editor 的 QA 用 macOS 鼠标完成首单拆卸、刷洗、复装、交付，收到 $12 后进入第二单。第二单分别验证了恢复用户 2% 原存档和在工作台实际点选主板。修后可见 16 个格、三对端点；三笔依次连蓝、红、黄，第三笔松开返回工作台。之后继续清洁、翻面、复装、喷漆、收取 $11；从这笔发票的存档无输入进入第三单。后壳接近 96% 时，余灰仍需转面寻找。最终还原用户原来的 1,374 字节存档，前后 SHA-256 一致。[正式鼠标验收](</Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261130-editor-mouse-qa/实际鼠标验收.md>) · [三笔连线截图](</Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261130-editor-mouse-qa/主板修复与三笔鼠标.png>) · [存档还原核对](</Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261130-editor-mouse-qa/存档还原核对.txt>)

本次时间统一为上海时间。20:58:52 用户报告问题，20:59:01 开始执行，21:25:30 最后一项产品资源 WorkshopChinese.otf 写入，开发至该改动约 **26 分 29 秒**。21:00:14 正式 Editor 开始复现，21:28:34 完成还原并截取退出 Play 后的画面，验证跨度约 **28 分 21 秒**。从反馈到该取证终点约 **29 分 42 秒**。开发、验证、返修和等待重叠，源文件修改时间仅用作开发终点的近似依据。

从本次返修根回合 `01a22c89-6a07-7ef0-b0d0-d5e5fcd675c2` 起，到 21:28:34.876 最后取证为止，按本机已落盘的 `response_id` 去重共 547 条用量记录。输入 **76,043,687**，其中缓存输入 **75,302,144**；输出 **85,010**，合计 **76,128,697 token**。包括主 Agent、子员工及系统辅助；截止后的报告整理及回复未计入。正式 Editor 两条反馈已有复验，新工单能否在发布前主动发现同类问题继续保留待观察。[用量与请求起点所在主会话](/Users/zhangqiang/.codex/sessions/2026/11/30/rollout-2026-11-30T15-50-19-01a22b6e-eada-7d32-8721-9bd7470b3626.jsonl.zst)

## 12 月 1 日，第 3 至 10 单正式 Editor 鼠标验收

用户要求从第三单玩到第十单。10:11:26，第三单已盖章，等待超过 30 秒仍只有重开第一单的入口。此前验证过首两次续单和第 449 单终点，漏掉了普通订单从发票进入后继订单的正例。发票按钮及自动续单改为使用与订单加载相同的登记查询。复用这张真实发票，10:14:07 已进入第四单。以后验普通订单，取盖章后的发票和后继工单编号两项证据；终单另验结束行为。[各单验收记录](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261201-orders-03-10/独立验收.md)

QA 在正式 Game View 用 macOS 鼠标取得第 3 至 10 单全部八张发票，11:01:07 到达第 11 单入口。修后第五单的“数字校准”题名与升序点按吻合，第九单从框架名称发起拖动，拖到空处仍余 21 件，拖到目标后余 20 件；第十单七对端点可区分并逐条连通。期间有编译并从已取得的真实存档续测。第十一单仅验证入口；其余关卡和这些订单的安卓原作对照不在本次验证范围内。恢复用户原始 1,374 字节存档和 37,960 字节布局，两个文件分别核对哈希一致。本次在交付前主动发现了第三单阻断；新竞品是否自动走完整分析流程仍待独立工单检验。[第九单拖动核对](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261201-orders-03-10/复验/fix9-result.txt) · [存档和布局核对](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261201-orders-03-10/存档和布局还原.txt)

上海时间 10:01:43 接单，10:01:51 开始执行，10:53:32 最后一处产品源码写入，开发跨度约 51 分 40 秒。正式 QA 从 10:03:44 首次取证到 11:06:40 恢复后的 Editor 截图，跨度约 1 小时 2 分 56 秒。接单到该截图约 1 小时 4 分 57 秒，11:07 完成归档。时间窗口有重叠。按本轮根回合及关联子员工、系统辅助已落盘的 response_id 去重，截到 11:06:40.189 共 727 条。输入 122,294,424（含缓存 121,042,304），输出 96,639，合计 122,391,063 token。归档和回复在统计截止之后。[本轮请求及用量所在主会话](/Users/zhangqiang/.codex/sessions/2026/11/30/rollout-2026-11-30T15-50-19-01a22b6e-eada-7d32-8721-9bd7470b3626.jsonl.zst)

用户反馈本次验证太慢，期间无法控制电脑。八单操作共用用户桌面，交付后复查还发现三个输入驱动进程，已关闭并核对退出。下次同类工单按[独立 QA 派工](../../shared/workflow.md#unity-独立-qa-派工)用隔离窗口输入验证关卡与实际画面，记录后台回归耗时及是否动用用户桌面，作为改进效果的证据。

## 12 月 1 日，第 11 至 20 单隔离后台验收

针对上一轮占用用户鼠标的反馈，QA 在工程副本中启动 Unity 批处理 Play Mode，使用独立存档域。输入由该进程的 EventSystem 对当前界面做射线检测并分发按下、拖动、松开事件，截图来自场景相机和 UGUI。整个验收没有向 macOS 桌面发送键鼠事件。第 11 至 20 单分别取得十张结算发票并从发票续单，第 21 单柜台留有实际渲染画面。系统鼠标手感、原作画面一致性及第 21 单玩法未在本轮核验。[逐单验收和输入记录](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261201-orders-11-20/后台场景验收.md) · [第 21 单入口](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261201-orders-11-20/evidence/21-entry.png)

七次启动中，前六次中断。第 11 单须选客户指定颜色并从壳面起笔；第 12 单细部件可从名称拖回安装位；第 17 单滑架余灰须翻到相应表面短刷；第 19 单除小部件命中和前置部件可达之外，另证实了产品问题：持续按住静止指针时，螺丝会自转并失去接合。改变输入策略后十单可以完成，常规长按已单独修复和复验。调整隔离驱动后的重试使用正常游戏存档。下次复用同一入口时保留工单要求、界面命中与正常状态变化，便于判断失败来自输入策略还是产品行为。实际运行包含中断和重试，一次连续跑完十单的用时仍未测。[每单盖章与续单时间](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261201-orders-11-20/coverage.tsv)

截至第 21 单入口 11:37:15.205，从请求起经过 21 分 12.6 秒，从首次 Unity 启动起经过 19 分 18.20 秒，七次累计实际操作 8 分 34.49 秒。主 Agent 统一计量该截止点的输入 30,930,780（含缓存 30,697,728），输出 32,156，合计 30,962,936 token。第 19 单产品返修和后续复验另计。

第 19 单返修后，指针在螺丝上保持静止即可完成拆卸；邻近壳体和空处无法误触，移开或提前松手可取消。归档截止 11:40:50.324，自请求起共 24 分 47.7 秒，含返修共 36,414,943 token，其中输入 36,370,518（含缓存 36,005,248），输出 44,425。该总数已包含前述第 21 单入口的阶段用量。[第 19 单五种输入复验](/Users/zhangqiang/Desktop/work/CozyRepairRecovery/verification/20261201-orders-11-20/19-screw-engagement/复验说明.md)
