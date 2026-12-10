# BlockEase 三次居中返工

表中五张图片取自 11 月 25 日原会话 `01a20b4c-4f77-7223-a99b-789233d76b43` 对相应文件的读图回包。同名图有多版时，取对应修复提交前最后一次查看的版本。像素表恢复自会话 `01a212b9-8a1d-71a3-be1b-429bb14fd3e1` 中 `cat pixel-bounds.csv` 的表头及全部 12 行数据。

| 实例 | 最早可检查的位置与当时的证据 | 修复与证据边界 |
| --- | --- | --- |
| Combo 3 展开后的数字 | `e4ed0df` 的[首帧与展开帧](evidence/blockpuzzle/combo-three-review.jpg)用于检查图集闪现、次数重叠。已有目标帧，交付记录缺少数字对 Combo 字样的垂直中心差。 | `f3fe2b6` 把数字节点 pivot.y 从 0.5 调到 0.34；当次展开帧对照报告的偏差由约 24 px 降到 1 px 内。用户看过对比又指出数字偏高，`c0d3799` 随后下调约 12 px，按底缘观感复核；未找到用户对最终位置的确认。[再次下调](evidence/blockpuzzle/combo-number-lowered.png) · [局部修前修后](evidence/blockpuzzle/combo-number-alignment.png) |
| 失败弹窗金币标签里的 1000 | `2961bb4` 已对照整窗并把图标和金额左右排开。[整窗对比](evidence/blockpuzzle/failure-fixed-comparison.png)覆盖了组合位置，交付时缺少金额字面与标签主面上下留白的核对。 | `31bfdc5` 将金额上移 6.5 个设计单位，同步 Prefab 和生成器；排除粉色标签尖角后，金额与主面中心同为 y=1306.5。[金额局部对照](evidence/blockpuzzle/failure-coin-alignment.png) |
| 最高分进度 10010/20000 | 修前 Prefab 的文字对齐已是 MiddleCenter。`f72e49c` 用 2001 分状态对稿并验领奖和返回，未覆盖目标字串。`5d3383b` 的领奖验证覆盖业务逻辑，不能证明进度文字的可见位置；现有资料不足以确定首次引入偏移的版本。 | `6694516` 启用 Legacy Text 的 alignByGeometry。修复时报告的字形几何中心差为零；后续实拍在阈值 12 下，白色字面相对整条可见底槽水平差 0、垂直低 2.5 px（含描边低 1.5 px）。[像素边界](evidence/blockpuzzle/pixel-bounds.csv) |
