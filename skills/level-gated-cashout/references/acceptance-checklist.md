# Acceptance Checklist

## Configuration

- [ ] 配置来自目标项目真相源，运行时没有写死 `12/8/6/10`。
- [ ] 缺失、重复 ID、非正数、触发乱序和目标非递减都能明确失败。
- [ ] 配置在 Session、用户数据、WithdrawalFlow 和 UI 前完成加载。

## State And Migration

- [ ] 未降档、一次降档、最深降档的首次目标正确。
- [ ] 首次成功提现后 actual first target 冻结。
- [ ] 正常逐关、跳关和旧存档都补齐全部已到达资格。
- [ ] 资格数与唯一交易数独立，积压资格按最早目标处理。
- [ ] 清进度覆盖所有提现和现金键；切换用户不会串档。
- [ ] 旧整数成功次数迁移后不重复消费资格。

## Money And Currency

- [ ] canonical 余额为 USD decimal/定点值。
- [ ] HUD、Popup 和 Native 参数使用同一国家货币配置。
- [ ] Native `amount` 不参与 Unity 余额扣减。
- [ ] 新成功交易清空全部 USD 余额。

## Native

- [ ] `canReceive` 在 receiver、Config、Session 和用户数据就绪后发送。
- [ ] 同一 App 进程内重建 HUD、换关和重载场景不会重发 `canReceive`。
- [ ] `showWithdraw` 依次传本地余额、当前大关、最早未提现目标、下一目标。
- [ ] 新交易在保存成功后 ACK。
- [ ] 重复 ID 不重复结算但再次 ACK。
- [ ] 空 ID、未初始化和保存失败不 ACK。
- [ ] 没有实现或等待 `withdrawFail`、`withdrawCancel`、页面关闭回调。
- [ ] 关闭 Native 页面后可以再次点击入口，不存在长期锁。

## UI

- [ ] 当前任务有蓝湖时使用蓝湖；没有时才使用 Skill 临时 PNG。
- [ ] Lower popup 打开即应用降档，关闭不撤销。
- [ ] Available popup 每 App 会话最多自动展示一次，但资格仍全部推进。
- [ ] HUD 提现入口始终可点，红点按最早未提现目标判断。
- [ ] Popup View 打开最早未提现目标，而不是首页已经推进后的下一资格。
- [ ] UI 通过统一 manager/layer 打开，没有新增平行 Canvas 或生命周期。
- [ ] 长语言、不同货币格式和目标分辨率下布局可用。
- [ ] 临时资源有替换清单，没有被描述为最终设计。

## Unity Verification

- [ ] 编译完成，Console 无新增 Error/Exception。
- [ ] Prefab 无 Missing Script、丢失引用或不允许的根组件。
- [ ] Play Mode 覆盖初始化、降档、资格达成、积压、提现成功与重复回调。
- [ ] 退出 Play Mode 后场景没有意外 dirty。
- [ ] 目标分辨率截图已与蓝湖或临时参考目视对比。

## Delivery

- [ ] 列出修改的模块、配置、存档键、UI 和临时资源。
- [ ] 明确说明奖励算法、广告倍率和标准埋点未包含。
- [ ] Android 真实提现页、成功回调和 ACK 已验证，或明确列为 Deferred。
