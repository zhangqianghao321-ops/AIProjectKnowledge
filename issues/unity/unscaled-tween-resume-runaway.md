# Issue: Unity Unscaled Tween Resume Runaway After App Resume

## Scope

适用于 Unity 中同时满足以下条件的自循环 UI 动画：

- 动画使用 `unscaledTime`、`unscaledDeltaTime` 或等价的不受 `Time.timeScale` 影响的时间源。
- 当前动画在完成回调中创建下一段动画。
- Tween 框架的 Update 遍历会继续处理本轮中新加入的 Tween，或具有等价的可重入行为。
- 应用从后台恢复时，首帧收到较大的非缩放时间增量。

该问题最初在 `unity_jam` 的多倍奖励弹窗指针动画中得到代码、日志和 EditMode 测试验证。本文沉淀的是通用故障机制；`Watermelon.Tween.NextFrame` 只是该项目使用的具体 API 示例，不是所有项目必须采用的接口。

## Symptoms

- 打开含自循环动画的奖励弹窗后切到后台，再回到游戏，主线程卡住或界面无响应。
- 恢复后 Tween 数量在一个更新阶段内快速增长。
- 日志反复报告 Tween 容器扩容或活动 Tween 数量异常。
- 调用栈集中在 Tween 的 Update、完成回调和新增 Tween 路径。

已验证日志特征包括：

```text
[Tween]: The amount of the tweens (update) was adjusted. Current size - 143150
Watermelon.TweensHolder:AddTween(TweenCase)
Watermelon.Tween:AddTween(TweenCase)
Watermelon.TweenCase:StartTween()
Watermelon.UILevelComplete:MovePointerToNext()
Watermelon.TweenCase:InvokeCompleteEvent()
Watermelon.TweensHolder:Update(Single, Single)
```

## Reproduction

1. 打开包含持续往返或逐段循环 Tween 的 UI 弹窗。
2. 确认该 Tween 使用非缩放时间，并在完成回调中同步启动下一段。
3. 保持弹窗开启，将应用切到后台并等待一段时间。
4. 从后台恢复应用。
5. 观察恢复首帧的响应、Tween 活动数量、容器容量和调用栈。

## Expected

- 恢复首帧最多推进当前动画到完成状态。
- 下一段循环动画在后续帧开始。
- 同一 UI 动画链在任意时刻最多只有一条活动链。
- 弹窗隐藏、卸载或完成业务动作后不再保留活动 Tween。

## Actual

- 较大的恢复帧 `unscaledDeltaTime` 使当前 Tween 立即完成。
- 完成回调在 Tween Update 遍历内部同步创建下一条 Tween。
- 新 Tween 在同一轮遍历中继续消费相同的大时间增量并再次完成。
- “完成 → 新建 → 同轮完成”的链条持续执行，Tween 容器增长到十万级，最终阻塞主线程。

## Root Cause

根因不是单独使用 `unscaledTime`，也不是单独使用循环动画，而是以下条件组合形成的同帧递归式续链：

1. 后台时间被计入恢复首帧的非缩放时间增量。
2. 当前 Tween 在该大增量下直接完成。
3. `OnComplete` 或等价回调同步创建并启动下一 Tween。
4. Tween 容器的当前遍历能够访问本轮新加入的 Tween。
5. 新 Tween 再次收到同一轮的大增量并完成，重复步骤 3–5。

因此，诊断时必须同时确认时间源、完成回调续链方式和 Tween 容器遍历语义。只看到 `unscaledTime` 不能直接判定存在此问题。

## Diagnosis

按以下顺序检查：

1. 从卡死时的日志或 Profiler 确认 Tween 数量是否在恢复后突增。
2. 检查调用栈是否在 `Update → InvokeComplete/OnComplete → Add/Start Tween` 间重复。
3. 搜索弹窗内在完成回调中直接调用自身、下一段或重新 Start 的动画链。
4. 确认该链是否使用非缩放时间。
5. 阅读当前 Tween 框架的更新遍历实现，确认遍历长度是否会随本轮新增元素增长。
6. 检查弹窗隐藏、卸载、领奖或销毁路径是否 Kill Tween 并清空引用。

如果 Tween 框架在每帧开始时固定遍历快照，或恢复首帧会钳制时间增量，必须通过大时间增量测试确认是否仍会同帧续链；无论测试结果如何，生命周期清理都必须验证。

## Fix Pattern

### 通用机制

自循环 UI Tween 必须同时满足以下要求：

1. **单链守卫**：启动前先停止旧链，避免重复打开或重复初始化产生多条并行循环。
2. **跨帧续链**：完成回调只安排下一段在后续帧启动，不在当前 Tween Update 遍历中同步创建可立即被处理的新 Tween。
3. **完整生命周期清理**：弹窗 Hide、Unload、领奖完成、销毁等所有终止路径都 Kill 当前 Tween、取消待续任务并清空引用。
4. **幂等停止**：重复调用 Stop 不产生异常，也不会留下可在下一帧复活的续链回调。

伪代码：

```csharp
void StartLoop()
{
    StopLoop();
    loopActive = true;
    StartSegment();
}

void StartSegment()
{
    if (!loopActive)
        return;

    activeTween = CreateTween(useUnscaledTime: true)
        .OnComplete(() => ScheduleForLaterFrame(() =>
        {
            if (loopActive)
                StartSegment();
        }));
}

void StopLoop()
{
    loopActive = false;
    CancelScheduledContinuation();
    activeTween?.Kill();
    activeTween = null;
}
```

`ScheduleForLaterFrame` 可以是项目 Tween 框架、协程、PlayerLoop 调度器或 UI 生命周期框架提供的等价后续帧机制。选择项目已有入口，不要为此另建全局动画管理器。

### Watermelon API 示例

在已验证的 Watermelon Tween 项目中，完成回调使用 `Tween.NextFrame` 延迟续接。启动新链前调用弹窗自有 Stop，Hide、Unload 和领取奖励路径 Kill Tween 并清空引用。

这只是 Watermelon 的实现示例。其他 Tween 框架应使用其等价的“后续帧调度”能力，而不是照搬不存在的 `Tween.NextFrame` API。

## Forbidden

- 禁止在可处理本轮新增元素的 Tween Update 遍历中，由完成回调同步无限续建下一 Tween。
- 禁止只提高 Tween 容器默认容量；这只能延后卡死，不能消除失控续链。
- 禁止只对某个手机型号或后台停留时长做特判。
- 禁止仅在正常关闭按钮中清理，而遗漏 Hide、Unload、领奖、销毁等路径。
- 禁止把局部弹窗生命周期问题直接扩展为全局 Tween 框架重构，除非已证明多个调用方都受同一框架缺陷影响。
- 禁止要求所有项目使用 `Tween.NextFrame`；必须使用当前项目可用的等价跨帧调度机制。

## Validation

至少验证以下行为：

1. 模拟后台停留 `100s` 后恢复的首帧时间增量，Tween 容器不扩容。
2. 弹窗开启期间，目标指针或等价循环动画的活动链数量始终为 1。
3. 当前段完成后，下一段在后续帧正常继续，不在同一 Update 遍历中无限续建。
4. 弹窗关闭、卸载或完成领奖后，相关活动 Tween 数量为 0，且后续帧不会重新启动。

`unity_jam` 的对应 EditMode 回归结果为 `1/1 Passed`，并验证了上述四项行为。其他项目必须使用自身 Tween 框架和 UI 生命周期补充等价测试，不能把该项目的测试结果当作跨项目通过证据。

## Applicability

- **Default**：适用于 Unity UI 中使用非缩放时间的自循环、往返、逐段衔接 Tween。
- **Exception**：若框架明确对恢复帧增量做钳制，并且 Update 只遍历帧初快照，仍需验证生命周期清理，但同帧失控续链风险较低。
- **Required Action**：首次接入新的 Tween 框架时，确认新增 Tween 的遍历语义；实现循环 UI 动画时加入跨帧续链和单链生命周期测试。
- **Boundary**：本文不改变 `modules/ui-system.md` 的统一 UI 生命周期规则，也不改变 `modules/reward-flow.md` 的奖励发放与弹窗衔接规则。
