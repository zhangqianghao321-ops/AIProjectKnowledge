# Fallback UI Assets

## Use Condition

只有当前任务尚未提供设计师蓝湖效果图、导出切图或目标项目已批准的正式视觉时，才使用 `assets/temporary-ui/`。

这些 PNG 来自 MarbleSortBalls 当前提现视觉，作用是让业务和交互先完整跑通。它们不是其他项目的最终品牌设计，不得覆盖后来提供的蓝湖稿。

## Asset Groups

### Required: Withdrawal Popups

Path: `assets/temporary-ui/required/withdrawal/`

```text
WithdrawalCardFrame.png
WithdrawalCloseButton.png
WithdrawalLevelCardNew.png
WithdrawalLevelCardOld.png
WithdrawalProgressFill.png
WithdrawalProgressTrack.png
WithdrawalRedeemPlateNew.png
WithdrawalRedeemPlateOld.png
WithdrawalReductionCross.png
WithdrawalViewButton.png
```

用于 Lower/Available Popup 的主框、关闭、View、进度和降档对比。Popup 文本必须由目标项目多语言系统提供，不能烘焙进图片。

### Required: HUD CashOut Area

Path: `assets/temporary-ui/required/hud/`

```text
HomeCashBackground.png
HomeLevelArrow.png
HomeRedeemBackground.png
HomeTargetLevelBackground.png
HomeWithdrawButton.png
HomeWithdrawHintBubble.png
HomeWithdrawRedDot.png
```

用于余额、提现按钮、目标卡、提示和红点。目标项目可以只复制实际使用的文件。

### Optional: Reward Hint

Path: `assets/temporary-ui/optional/reward-hint/`

```text
LevelBigWinWithdrawalPanel.png
```

仅用于奖励 Popup 底部“距离提现还剩多少关”的提示卡，不属于 WithdrawalFlow 必需 UI。

### Optional: Currency Icons

Path: `assets/temporary-ui/optional/currency-icons/{small,large}/`

包含 MarbleSortBalls 当前 9 组小/大货币图片。只复制目标国家配置实际引用的图标；找不到映射时按目标项目规则使用 USD fallback。

### Reference Renders

Path: `assets/temporary-ui/reference/`

```text
PopWithdrawalLower-lanhu-1080x2160.png
PopWithdrawalAvailable-lanhu-1080x2160.png
```

只用于临时布局和视觉对比，不作为整屏运行时图片。

## Import Rules

- 复制 PNG，不复制源项目 `.meta`；由目标 Unity 项目生成自己的 GUID。
- 路径、SpriteAtlas 和加载逻辑必须符合目标项目资源系统。
- 大框是否作为独立大图、其余小图是否进图集，由目标项目资源规则决定。
- 保持原图像素，不二次有损压缩；目标平台压缩由 Unity importer 或项目构建规则处理。
- 所有纯装饰 Image 关闭 `RaycastTarget`，按钮保留可点击区域。
- 临时资源进入项目后建立替换清单，记录目标蓝湖页面、对应节点和待替换文件。

## Lanhu Replacement

设计师蓝湖到位后：

1. 读取当前蓝湖效果图、标注、图层和切图。
2. 建立“临时文件 -> 蓝湖正式文件/节点”映射。
3. 按蓝湖重新制作布局、字号、颜色、间距和动效，不要求保留临时层级。
4. 保留 Lower/Available/HUD 的动态字段、按钮语义、状态机和 Native 调用。
5. 完成引用扫描后删除目标项目中已无引用的临时资源。
6. 使用目标分辨率截图对比并记录仍未还原的状态。

## Do Not

- 不把参考整屏 PNG 直接当作可交互 UI。
- 不因临时图片尺寸反向改变业务状态或 Prefab 合同。
- 不在没有蓝湖时自行生成另一套“正式”品牌视觉。
- 不保留临时和正式两套同时进入运行时资源而无人引用清理。
