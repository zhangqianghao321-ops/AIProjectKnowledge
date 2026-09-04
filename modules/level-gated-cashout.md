# Level-Gated CashOut

## Responsibility

负责“现金余额 + 大关资格 + 可降档首次目标 + 固定间隔复提 + Native 交易回执”的跨引擎业务状态机。

本模块不负责奖励金额算法、激励广告、胜利流程、平台 SDK 传输细节或项目视觉。相关基础边界继续由 `reward-flow.md`、`native-bridge.md`、`save-system.md`、`config-system.md` 和 `ui-system.md` 负责。

## Owner / Entry

- `WithdrawalFlow` 或项目等价服务是资格、降档、交易去重和目标推进的唯一业务负责人。
- 玩法 adapter 按 `modules/level-progression.md` 提供当前大关和大关变化事件；提现模块不得直接侵入关卡管理器。
- `UserCash` 或项目等价服务持有 USD 余额。
- Native facade 是 Game -> Native 唯一出口；统一 Native receiver 只解析和分发 `showWithdrawCallBack`。
- HUD、弹窗和奖励提示只展示状态并调用服务，不自行推进资格或结算交易。

## Default Configuration

所有商业参数必须走项目配置管线。默认配置为：

```json
{
  "configId": "default",
  "firstTargetLevel": 12,
  "reductions": [
    { "id": "lower-1", "triggerLevel": 3, "targetLevel": 8 },
    { "id": "lower-2", "triggerLevel": 4, "targetLevel": 6 }
  ],
  "repeatInterval": 10
}
```

Required validation:

- `firstTargetLevel` 和 `repeatInterval` 必须大于 0。
- `reductions` 可以为空；存在时 `triggerLevel` 严格递增，`targetLevel` 严格递减且小于 `firstTargetLevel`。
- 每个降档 `id` 必须非空且唯一，所有关卡值必须大于 0。
- 配置缺失或非法时初始化失败并指出字段；不得悄悄使用代码硬编码值。

## State Model

定义：

```text
actualFirstTarget = 已应用的最深降档目标；未降档时为 firstTargetLevel
target(index) = actualFirstTarget + index * repeatInterval
unlockedCount = 已解锁的资格数量
transactionCount = 已保存的唯一成功 transactionId 数量
currentTarget = target(unlockedCount)
currentUnpaidTarget = target(transactionCount)
hasAvailableWithdrawal = transactionCount < unlockedCount
```

Required invariants:

- 资格按“到达目标大关”解锁，不要求完成该大关；小关进度不能替代大关语义。
- 初始化、登录和大关变化时必须追赶所有已达到目标，而不是每次只推进一个目标。
- 跳关或旧存档首次接入时，先应用所有已到达且仍允许的降档，再一次性补齐资格；只保存一次最终状态。
- Native 必须只在有业务资格时返回成功交易；客户端收到有效新交易仍以 Native 结果为权威并保持 `unlockedCount >= transactionCount`，避免跨层状态失配。
- 每个唯一交易只消费最早的一次资格。资格可以积压，所有入口始终发送 `currentUnpaidTarget` 及其下一目标。
- 资格推进与成功提现分别存储；首页展示下一资格不能跳过尚未提现的旧资格。

## Reduction Rules

- 降档只在首次成功提现前有效。
- 玩家到达配置的 `triggerLevel` 后，降档弹窗成功实例化时立即写入对应降档并保存；关闭弹窗不撤销。
- 每个降档节点最多展示一次。连续跳过多个降档节点时，直接应用最深的已到达节点，并只展示一次从当前目标到最终目标的降档结果。
- UI 打不开时不得把“已展示”伪装成成功；记录错误并在下一安全入口重试。
- 首次成功提现后冻结 `actualFirstTarget`，后续目标只增加 `repeatInterval`。

## Qualification Catch-Up And Popup Throttling

资格追赶必须使用等价循环：

```text
while currentMainLevel >= target(unlockedCount):
    unlockedCount += 1
```

- 追赶结果一次性持久化，再发布状态变化。
- 资格达成弹窗每个 App 会话最多自动展示一次；限流不得阻止资格写入。
- 一次追赶产生多个资格时，弹窗展示最早新解锁资格；`View` 始终打开 `currentUnpaidTarget`。
- 顶部提现按钮始终可点；红点条件为当前大关已到达 `currentUnpaidTarget`。

## Money And Currency

- 用户余额的 canonical unit 为 USD；使用 decimal 或项目可证明等价的定点表示，禁止用本地化字符串参与计算。
- UI 根据 Session 国家、汇率、货币符号、精度和分隔符配置显示本地货币。
- `showWithdraw.money` 传当前余额换算后的本地货币数值。
- `showWithdrawCallBack.amount` 可缺省且不参与 Unity/Cocos 余额扣减。
- 新成功交易清空全部 canonical USD 余额，不按 Native 金额做浮点扣减。

## Native Contract

首个可交互主界面初始化完成，且 Config、Session、用户存档和统一 Native receiver 均已就绪后，每个 App 进程最多发送一次：

```json
{ "m": "canReceive" }
```

提现逻辑协议固定为：

```text
Game -> Native:
showWithdraw(money, currentLevel, targetLevel, nextTargetLevel)

Native -> Game:
showWithdrawCallBack({ transactionId, amount? })

Game -> Native:
ackWithdrawCallBack(transactionId)
```

- `money` 是本地货币余额；`currentLevel` 是当前大关；`targetLevel` 是最早未提现目标；`nextTargetLevel = targetLevel + repeatInterval`。
- Android 壳只有 `showWithdrawCallBack`；通用模式不定义 `withdrawFail`、`withdrawCancel` 或页面关闭回调。
- 平台适配层可以改变 JNI、桥接对象或 JSON 打包方式，但不得改变业务字段含义。
- 非真机环境提供可观察 mock；mock 不得伪造真实支付成功。

## Transaction Commit

有效新交易的顺序必须为：

```text
validate transactionId
-> stage cash balance = 0
-> append unique transactionId and update compatibility count
-> persist balance + transaction state in one save boundary
-> publish balance/withdrawal state changes
-> ackWithdrawCallBack(transactionId)
```

- 新 ID：按上述顺序结算并 ACK。
- 重复 ID：不清余额、不增加次数、不推进目标，但再次 ACK。
- 空或非法 ID：不改变状态，不 ACK。
- 用户余额或存档尚未初始化：不改变状态，不 ACK，记录错误并允许 Native 重发。
- 保存失败：不发布状态，不 ACK。
- Native 未回调表示未成功；资格与余额保持不变。
- Unity 只做短时点击防抖和弹窗一次性提交，不维护等待 Native 结果的长期锁；Android 壳负责防止原生页面重复打开。

## Storage

所有键必须按 Session 用户命名空间隔离，并在项目存档文档或统一 key 定义中登记。至少需要：

```text
user_cash_balance_usd
withdrawal_applied_reduction_id
withdrawal_unlocked_condition_count
withdrawal_completed_transaction_ids
withdrawal_completed_count        # 仅兼容镜像，可选
withdrawal_completed_main_levels  # 仅当玩法 adapter 没有可靠到达进度时需要
```

迁移旧整数成功次数时生成不会与真实交易冲突的保留占位 ID；归一化交易 ID 时 trim、去空、按 ordinal 去重。

## UI Contract

Required UI:

- HUD：余额、货币图标、提现按钮、当前资格目标和可提现红点。
- Lower popup：旧目标、新目标、当前大关、进度、`View`、`Close`。
- Available popup：达成目标、当前大关、进度、`View`、`Close`。

Optional UI:

- 奖励弹窗中的剩余关卡提示卡和国家渠道图标。
- 余额增长提示与飞钱效果；这些属于奖励呈现，不属于提现状态机。

设计优先级：用户本次提供的蓝湖/设计稿 > 当前项目正式设计资产 > Skill 自带临时资源。蓝湖到位后允许重建视觉层级、尺寸、字号、间距和动效，但必须保留业务字段、按钮语义、状态机和 Native 合同。

## Exceptions

- 旧项目已有可靠的存档、配置、UI 或 Native 基础层时，建立等价映射，不得复制第二套基础框架。
- 本模块业务规则跨引擎；当前稳定实施 recipe 只覆盖 Unity。Cocos 或其他引擎必须复用本状态机并按目标项目基础层另建实施映射。
- 服务端权威余额、部分金额提现或不同回调协议属于另一种产品模式，必须由用户重新确认，不能静默套用本模板。

## Forbidden

- 在 UI 脚本中计算资格、推进计数或解析 Native JSON。
- 用 Native `amount` 与 USD 存档做浮点比较后扣款。
- 把奖励曲线、广告倍率或埋点事件作为本模式必需依赖。
- 因弹窗限流而延迟或丢失资格持久化。
- 一笔交易消费多个资格。
- 在没有页面关闭回调时建立等待结果的永久交互锁。
- 蓝湖未提供时自行发明正式视觉；只能使用明确标记的临时资源。

## Related Recipes

- `recipes/monetization/integrate-level-gated-cashout.md`
- `recipes/ui/build-unity-ui-from-lanhu.md`
- `recipes/config/add-config-driven-feature.md`

## Related Modules

- `modules/level-progression.md`：拥有大关/关内关语义、推进和进度 adapter 合同；本模块只消费 `CurrentLevel`。
- `modules/native-bridge.md`
- `modules/save-system.md`
- `modules/config-system.md`
- `modules/ui-system.md`

## Verification

- 默认、一次降档、最深降档分别产生正确的首次目标和后续序列。
- 正常逐关、跨多关和旧存档都能补齐资格，且每次会话最多自动展示一次 Available popup。
- 资格数与交易数独立；积压资格按最早目标逐笔消费。
- 新、重复、空、未初始化和保存失败回调符合 ACK 规则。
- 新交易在一个保存边界内同时清零余额并保存交易 ID；发布事件发生在保存之后。
- `canReceive` 在依赖就绪后发送，同一 App 进程只发送一次。
- HUD 按用户国家显示货币，`showWithdraw` 四个参数含义正确。
- Native 无回调时余额、资格和入口都保持可恢复。
- UI 通过项目统一入口打开，无重复 Canvas/生命周期系统，临时资源可被蓝湖资产完整替换。
