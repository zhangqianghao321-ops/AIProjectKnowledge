# BlockEase 三次居中返工

复盘对象是 11 月 25 日 BlockPuzzle 分支的三次返工。三个修复提交的父版本都已有项目对稿规则：获准视觉检查时要从真实 UI 或隔离预览取 Game View，并按可见参照测量；未要求视觉检查时，最终观感留待用户验收。可用 `git show 31bfdc5^:docs/ui-build-workflow.md` 核对当时版本。当时通用技能版本 `codex-skills@f08058f` 已有可见主面、基线和动画稳定态的对稿方法。后续补充的岗位和动态内容规则属于改进，不能追溯为原工单已经执行的检查。

表中五张图片取自 11 月 25 日原会话 `01a20b4c-4f77-7223-a99b-789233d76b43` 对相应文件的读图回包。同名图有多版时，取对应修复提交前最后一次查看的版本。像素表恢复自会话 `01a212b9-8a1d-71a3-be1b-429bb14fd3e1` 中 `cat pixel-bounds.csv` 的表头及全部 12 行数据。

| 实例 | 最早可检查的位置与当时的证据 | 修复与证据边界 |
| --- | --- | --- |
| Combo 3 展开后的数字 | `e4ed0df` 的[首帧与展开帧](evidence/blockpuzzle/combo-three-review.jpg)用于检查图集闪现、次数重叠。已有目标帧，交付记录缺少数字对 Combo 字样的垂直中心差。 | `f3fe2b6` 把数字节点 pivot.y 从 0.5 调到 0.34；当次展开帧对照报告的偏差由约 24 px 降到 1 px 内。用户看过对比又指出数字偏高，`c0d3799` 随后下调约 12 px，按底缘观感复核；未找到用户对最终位置的确认。[再次下调](evidence/blockpuzzle/combo-number-lowered.png) · [局部修前修后](evidence/blockpuzzle/combo-number-alignment.png) |
| 失败弹窗金币标签里的 1000 | `2961bb4` 已对照整窗并把图标和金额左右排开。[整窗对比](evidence/blockpuzzle/failure-fixed-comparison.png)覆盖了组合位置，交付时缺少金额字面与标签主面上下留白的核对。 | `31bfdc5` 将金额上移 6.5 个设计单位，同步 Prefab 和生成器；排除粉色标签尖角后，金额与主面中心同为 y=1306.5。[金额局部对照](evidence/blockpuzzle/failure-coin-alignment.png) |
| 最高分进度 10010/20000 | 修前 Prefab 的文字对齐已是 MiddleCenter。`f72e49c` 用 2001 分状态对稿并验领奖和返回，未覆盖目标字串。`5d3383b` 的领奖验证覆盖业务逻辑，不能证明进度文字的可见位置；现有资料不足以确定首次引入偏移的版本。 | `6694516` 启用 Legacy Text 的 alignByGeometry。修复时报告的字形几何中心差为零；后续实拍在阈值 12 下，白色字面相对整条可见底槽水平差 0、垂直低 2.5 px（含描边低 1.5 px）。[像素边界](evidence/blockpuzzle/pixel-bounds.csv) |

可查到的共性是交付证据的范围：整窗构图、动画正常或几何中心均有各自的验证对象，不能自动覆盖其中一对可见元素在指定状态的相对位置。记录能证明缺哪条验收证据，无法证明每次执行者是否读过技能、如何主观判断，或当时全部测试都失败。改进针对已确认的漏验环节，不统一修改 pivot、坐标、字体设置或验收容差。

现行制作入口见[岗位说明](../../templates/unity-ui-agent-template.md)。后续匹配条件和效果状态只维护在[效果跟踪](retrospective-followups.md)。

12 月 3 日的后续证据见[领奖中间帧案例](2026-12-03-blockpuzzle-examples.md#领奖中间帧)。

## HappyBlock 同项目后续样本（2026-12-08 至 12-09）

首版 `4fb0eae` 派工时已有 25 张蓝湖画板，产品已指定飞书定业务、蓝湖定视觉。`16d979a` 的 17 张模块图能说明页面入口，交付时却缺首页等页面与对应画板、状态的对照。用户先指出首页深蓝底、红色提现按钮等差异，又提醒范围包含其他页面。最早能发现遗漏的是 UI 派工时的画板映射，首轮取图时也可从首页发现。`e8c4490`、`5aa13fd` 补上分组对照和稳定帧，任务行实拍可区分 7/7 满绿和 7/10 填充 70%。图标、宿主素材和页面状态分别取证，最终观感待用户验收。[原单时间线](/Users/zhangqiang/Desktop/work/HappyBlock/artifacts/happy-block/retrospective-20261208.md) · [画板映射与修前修后对照](/Users/zhangqiang/Desktop/work/BlockEase/docs/design/happyblock-modules/README.md)

之后 `3028110` 实测了胜利页 Skip 的下划线，Lucky Bonus 的同名按钮仍只有文字。用户再次指出后，`5ac231b` 补齐实际 Prefab，在葡语 Lucky Bonus 实点下划线跳过，并检查已领状态隐藏下划线。首轮点击成功只能证明跳过生效。下张涉及多个页面的同名控件时，主 Agent 将受影响的画板和实际 Prefab 带入原工单，UI 员工逐一定位，QA 在获准范围核对各自的状态和可见参照。复盘核对首次交付前有证据的入口数、仍需用户指出的遗漏数，以及有无额外无关检查。本例可定位到验收对象漏选；现有证据不足以将其归因于特定版本的技能指引。[项目记录](/Users/zhangqiang/Desktop/work/BlockEase/docs/tasks.md#首次目标胜利按钮与金币引导返修2026-12-08) · [Lucky Bonus 隔离 Play](/Users/zhangqiang/Desktop/work/BlockEase/artifacts/happy-block/bonus-play-qa/run.KpVRWNce/play-validation.txt)
