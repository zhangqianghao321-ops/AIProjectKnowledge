# Recipe: Integrate Level-Gated CashOut In Unity

## When To Use

用户要求“使用这种提现模式”“接入关卡资格型提现”，或显式指定 `skills/level-gated-cashout/SKILL.md`，并希望在 Unity 项目中接入现金余额、关卡资格、提现 UI 和 Android Native 交易闭环时使用。

本 recipe 不复制 MarbleSortBalls 的奖励曲线、激励广告或项目耦合代码。

## Inputs Needed

- 目标项目根规则、project profile 和 Unity 版本。
- 当前大关读数与大关变化/进入事件。
- 配置源、导表工具和运行时配置入口。
- 用户命名空间、存档 facade、现金余额和国家货币入口。
- UIManager、HUD/Popup 层、资源注册和多语言入口。
- Native facade、统一 receiver、Android 实际桥接类与打包方式。
- 本次设计师蓝湖效果图或等价正式设计资产；未提供时使用 Skill 临时资源。

不要向用户询问能从项目文件、代码或工具中确认的事实。只有平台协议与本模块不一致、项目没有可映射的用户存档/Native 基础层，或蓝湖与业务节点存在实质冲突时暂停确认。

## Related Modules

- `modules/level-gated-cashout.md`
- `modules/level-progression.md`
- `modules/config-system.md`
- `modules/session-system.md`
- `modules/save-system.md`
- `modules/native-bridge.md`
- `modules/ui-system.md`
- `modules/resource-system.md`
- `modules/event-system.md`
- `modules/reward-flow.md`
- `engines/unity/overview.md`
- `engines/unity/project-structure.md`

## Default Deliverable

```text
ProjectMapping:
Configuration:
StorageKeys:
ProgressionAdapter:
CashAndCurrency:
WithdrawalStateMachine:
NativeContract:
UIAndAssets:
Migration:
Validation:
DeferredExternalChecks:
```

## Steps

1. **检查项目事实**
   - 读取目标项目 `AGENTS.md`/`CLAUDE.md`、项目 UI/配置/存档/Native 文档及工作树。
   - 识别已有模块和用户修改；禁止创建与现有基础层平行的第二套实现。
   - 涉及 Unity AssetDatabase、场景、Prefab、组件、Play Mode、PlayerSettings 或构建时，使用目标项目规定的 Unity 工具链。

2. **建立映射表**
   - 将本模式的 `WithdrawalFlow`、`UserCash`、progression adapter、Config、Save、UIManager、Native facade、receiver 映射到项目现有类型。
   - 已有等价类型继续使用；缺失模块只补最小实现。
   - 记录当前大关的准确语义。小关索引、显示关卡或资源关卡都不能冒充大关。

3. **接入配置**
   - 按项目真相源新增提现配置，默认值来自 `level-gated-cashout.md`。
   - `reductions` 使用可变长度数组；执行正数、唯一 ID、触发升序、目标降序校验。
   - 配置必须在 Session、用户数据和 UI 初始化前可读。
   - 如果项目以 Excel 为真相源，使用项目既有导表工具生成运行时数据并执行一致性检查。

4. **接入用户现金与货币**
   - canonical 余额保存为 USD，按用户命名空间隔离。
   - 将国家、汇率、符号、精度、分隔符收敛到项目货币服务。
   - UI 和 `showWithdraw.money` 使用同一换算结果，避免展示与 Native 参数不一致。
   - 奖励模块只通过 `UserCash.Add` 或等价单入口增加余额；本 recipe 不修改奖励数值算法。

5. **定义存档和迁移**
   - 集中登记余额、应用降档、资格数和唯一交易 ID 键。
   - 旧成功次数迁移为保留占位交易 ID；交易 ID 归一化、去空、去重。
   - 迁移完成后验证 `unlockedCount >= transactionCount`。
   - 清进度入口必须覆盖本模式全部键。

6. **建立玩法 adapter**
   - 按 `modules/level-progression.md` 暴露 `CurrentMainLevel`、初始化时当前大关和大关进入/变化事件。
   - 提现模块订阅 adapter，不直接扫描场景或修改玩法状态机。
   - 正常逐关、跳关和存档恢复都必须触发同一资格评估入口。

7. **实现 WithdrawalFlow**
   - 初始化时先恢复状态和应用已到达降档，再循环补齐资格。
   - 大关变化时重复同一评估，不写第二套推进逻辑。
   - 降档弹窗成功打开后立即持久化降档；首次成功提现后冻结首次目标。
   - 资格推进先保存再发布事件；Popup 每会话限流不能阻止推进。
   - 所有提现入口都使用最早未提现目标和 `target + repeatInterval`。

8. **接入 Native 合同**
   - Game -> Native facade 提供 `canReceive`、`showWithdraw`、`ackWithdrawCallBack`。
   - Native -> Game 固定通过项目统一 receiver 解析 `showWithdrawCallBack`，再把规范化 `transactionId` 交给 `WithdrawalFlow`。
   - 不增加 `withdrawFail`、`withdrawCancel` 或页面关闭回调假设。
   - 首个主界面初始化完成且所有依赖就绪后发送 `canReceive`；使用进程内 guard 保证只发一次。

9. **实现事务提交**
   - 新交易按“暂存余额清零 -> 交易 ID/计数 -> 单次保存 -> 发布状态 -> ACK”执行。
   - 重复 ID 只 ACK；空 ID、未初始化和保存失败不 ACK。
   - Native 未回调时不改变余额或资格。
   - UI 只短时防抖；不能等待一个不存在的取消回调来解锁。

10. **制作 UI**
    - 如果用户提供本次蓝湖稿，读取并按 `build-unity-ui-from-lanhu.md` 重建正式 UI。
    - 蓝湖未提供时，从 `skills/level-gated-cashout/assets/temporary-ui/` 复制所需 PNG 到目标项目资源规范路径，并标记为临时资源。
    - 必需范围：HUD 提现区、Lower popup、Available popup。奖励页提现提示和货币图标为可选组。
    - UI 脚本只绑定字段、刷新状态、做点击防抖并调用 facade；不得解析 Native 或推进资格。
    - 普通 Popup 沿用项目主 Canvas 和 PopupLayer，不新增独立 Canvas。

11. **注册和初始化**
    - 将配置、Session、货币、用户现金、WithdrawalFlow、UI 和 Native readiness 排入项目启动流程。
    - Required order：Config/Native receiver -> Session namespace/currency -> UserCash/WithdrawalFlow -> Home UI -> `canReceive`。
    - 所有事件监听必须成对解绑；应用会话重新开始时只重置 Popup 限流，不重置持久状态。

12. **验证并记录**
    - 执行下方 Checklist 和 Skill 的 `references/acceptance-checklist.md`。
    - 正式蓝湖未提供时，在交付记录中列出临时资产和替换入口。
    - Android 壳真实提现页、回调与 ACK 未跑真机时必须标为外部验证缺口，不能用 Editor mock 宣称完成。

## Checklist

- 默认配置产生 `12`；到达 3/4 后分别产生 `8/6`，最深降档后序列为 `6/16/26/36`。
- 首次成功提现后降档不再变化。
- 当前大关跨越多个目标时一次补齐全部资格，只自动展示一次 Available popup。
- 资格积压时 HUD、红点、Popup View 和 Native 参数都指向最早未提现目标。
- `canReceive` 依赖就绪后发送，单进程只发送一次。
- `showWithdraw` 的 `money/currentLevel/targetLevel/nextTargetLevel` 类型和含义正确。
- 新、重复、非法、未初始化、保存失败交易符合 ACK 规则。
- 新交易余额清零和交易记录处于同一保存边界。
- Native 无回调后可以再次打开提现页，不存在永久交互锁。
- UI 通过统一入口打开，序列化引用完整，无 Missing Script 或重复 Canvas。
- 蓝湖稿优先；临时资源没有被误标为正式设计。
- Console 无新增 Error/Exception，Play Mode 退出后场景没有意外 dirty。

## Forbidden

- 不复制 MarbleSortBalls 命名空间、Prefab 或整套 CommonFoundation 覆盖目标项目。
- 不在 UI、关卡管理器或 Native receiver 中复制资格算法。
- 不修改项目奖励曲线、广告倍率或胜利流程，除非用户另行要求。
- 不为本模式强制新增埋点。
- 不根据 `showWithdrawCallBack.amount` 扣减 USD。
- 不把 Editor mock 当成 Android 真实支付验证。
- 不在缺少蓝湖时自行创作新的正式视觉。

## Verification

至少提供：

- 纯逻辑测试：配置、降档、追赶、积压、事务幂等和迁移。
- Unity 静态检查：UI 注册、Prefab 根组件、引用和资源路径。
- Play Mode：初始化顺序、HUD、两个 Popup、单次 `canReceive`、四参数调用、回调结算与重新进入。
- 存档恢复：重启、切换 mock 用户和旧成功次数迁移。
- 视觉：目标分辨率截图，与本次蓝湖或临时参考逐项对比。
- Android：条件允许时验证真实页面、成功回调、重复回调和 ACK；未执行则明确 Deferred。
