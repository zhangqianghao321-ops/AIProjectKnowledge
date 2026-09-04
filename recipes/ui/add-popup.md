# Recipe: Add Popup

## When To Use

需要新增奖励、确认、设置、提示等弹窗。

## Inputs Needed

- 弹窗名称。
- 触发条件。
- 所属优先级。
- 是否和其他弹窗冲突。
- 关闭后是否触发后续流程。
- 是否需要广告或奖励。

## Steps

1. 读取 `modules/ui-system.md` 和 `modules/reward-flow.md`。
2. 确认项目弹窗基类和 PopupLayer。
3. 如果弹窗来源是蓝湖或设计稿,先执行 `recipes/ui/build-unity-ui-from-lanhu.md` 生成 prefab 和脚本外壳。
4. 创建或接入弹窗 prefab。
5. 创建弹窗脚本,实现 Init、按钮事件、Close。
6. 注册弹窗。
7. 如果会和其他弹窗竞争,接入队列或 pending 释放机制。
8. 关闭时派发或触发统一 close event。
9. 验证打开、关闭、重复触发、队列顺序。

## Forbidden

- 用固定延迟代替弹窗队列。
- 关闭时不通知外部流程。
- 广告失败仍然关闭并发奖励。
