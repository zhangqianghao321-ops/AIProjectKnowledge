# BlockPuzzle 复盘：两个验收示例与两个故障案例

以下材料来自 2026 年 12 月 3 日的[项目全周期复盘](/Users/zhangqiang/Desktop/work/BlockEase/docs/project-retrospective-2026-12-03.md)。使用示例时，预期行为和数值以目标项目的合同为准。

## 强制操作引导

玩法开发在引导选目标和显示预览时，复用正式玩法对当前操作的合法性判定，执行时按当前状态再次判断。预览保持无副作用。BlockPuzzle 的旋转教学曾选中 3×3 对称方块，玩法拒绝旋转，遮罩又挡住其他手牌。选目标时需要同时检查形状能否改变、改变后能否落下。

首次交付前从实际输入入口走三种状态：有合法目标、所有目标均无效、旧档恢复后原目标失效。观察玩家能否继续、引导是否完成、道具实际扣除几次。无合法目标时的产品行为若未约定，交主负责人确认。

## 连续两次升档

QA 验证累计量、阶段增量和局末总量时，选择能让几种含义产生不同结果的样本。先按合同算出预期，再用同一存档连续跨两次门槛并结算。BlockPuzzle 同局 2000 分首次升档传 2000，8000 分再次升档传 6000，9500 分结算传 9500。逐次核对游戏状态和实际报文，第二次升档就能发现误传本局总分的问题。[样例所属项目合同](/Users/zhangqiang/Desktop/work/BlockEase/docs/android-api.md)

## 领奖中间帧

首页静止时样式正确，领奖时临时模板却把两枚 Withdraw 的字缩小并切换为黑色描边，金币底板也出现重边。返修时固定巴西币种和最终余额 `R$231.60 / 420`，分别截取静止、收集中、归位首帧和稳定帧的同一顶部区域。[改前同场对照](/Users/zhangqiang/Desktop/work/BlockEase/artifacts/blockpuzzle/20261203-hud-font-return/baseline/top-before-during-after.png)

修复后静止、归位首帧和稳定帧的同值裁片哈希一致，收集中另有截图和连续录屏。独立 QA 还发现并复验了取消后节点残留。证据来自隔离 Editor。该次返修验证了中间帧对照的诊断作用；首次交付前能否主动发现，留待下一张同类工单观察。[修后报告](/Users/zhangqiang/Desktop/work/BlockEase/artifacts/blockpuzzle/20261203-hud-font-return/fixed/hud-fixed.txt) · [连续录屏](/Users/zhangqiang/Desktop/work/BlockEase/artifacts/blockpuzzle/20261203-hud-font-return/fixed/hud-collection.mp4)

## 转盘广告回调

| 玩家操作 | 最后一个成功步骤 | 第一个偏差及验证边界 |
| --- | --- | --- |
| 10 月 27 日看完广告，转盘没有启动 | 真机在请求发出 43.403 秒后返回广告成功 | Unity 已在 30 秒时结束等待。修复通过 Unity 侧专项回归，当轮缺修复包真机复验。[设备记录](/Users/zhangqiang/Desktop/work/BlockEase/docs/tasks.md#广告成功回调超时导致转盘不旋转2026-10-27) |
| 11 月 5 日看完广告，重开转盘又重播抽奖 | 广告成功后，余额从 211 更新至 242 | 后续领奖请求约 9 毫秒即返回失败。安装包和原解析器复现显示，宿主把场景 `4` 读成 `"4.0"`，解析回退为 `0`，漏存领奖请求 ID。当轮完成根因定位，缺修复包真机复验。[设备记录](/Users/zhangqiang/Desktop/work/BlockEase/docs/tasks.md#转盘视频金币循环真机通信排查2026-11-05) |

联调人员沿同一次操作关联请求、回调、余额和领奖结果。广告是否已回调、余额是否已更新，可以把这两个表面相似的故障定位到不同环节。
