# 事故复盘：Unity IL2CPP Release 提现回调解析失败

## 范围与状态

- 事故日期：2026-09-16；整理日期：2026-09-17。
- 来源项目：`unity_jam` / Flip Hexa Puzzle，Unity `2022.3.62f3`，Android 包 `com.fliphexa.puzzle.game`，测试版本 `1.0.3`。
- 适用条件：Unity IL2CPP 构建、Managed Stripping、Newtonsoft 通过反射创建回调 DTO；项目类名和金额只作为事故实例，不要求其他项目照搬。
- 状态：Unity 修复已提交，用户真机反馈“已解决”。构造函数缺失错误和日志开关生效有 Agent 直接抓取的设备日志；修复后的完整成功日志未再次归档，重复回调、重启恢复等扩展回归不能据此声称全部通过。
- 仅修改 Unity；Android 返回 JSON、发送接口和业务参数未为本次修复修改。
- 业务合同仍以[关卡资格型提现](../../modules/level-gated-cashout.md)为准，传输边界见 [Native Bridge](../../modules/native-bridge.md)，完整业务验收只维护在[提现验收清单](../../skills/level-gated-cashout/references/acceptance-checklist.md)。

## 1. 事故现象

最初用户描述：Android 提现确认后看起来已扣款，再次获得奖励时，之前提现的钱又出现在余额中。后续复现进一步明确：Android 已打印带唯一 ID 的 callback，但 Unity 余额没有变化，也没有向 Android 发出 `ackWithdrawCallBack`。

对已抓到解析错误的这轮复现，问题发生在 Unity 扣款之前：Android 页面的本地扣款或目标推进，不等于 Unity 已完成余额清零。未清零的 Unity 余额在后续展示或入账时会继续使用；不能先把这个现象定性为“Unity 已扣款后又读回旧存档”。

事故相关入口（以下路径相对 `unity_jam` 根目录）：

| 环节 | 入口 |
| --- | --- |
| 打开 Native 提现页、业务处理及 ACK | `Assets/Project Files/Game/Scripts/View/Withdrawal/WithdrawalFlow.cs` |
| Native 参数发送 | `Assets/Watermelon Core/Modules/NativeBridge/Scripts/NativeApi.cs` |
| 回调接收及 JSON 反序列化 | `Assets/Watermelon Core/Modules/NativeBridge/Scripts/NativeEventReceiver.cs` |
| 创建接收对象 | `Assets/Watermelon Core/Modules/NativeBridge/Scripts/NativeBridgeInitModule.cs` |
| 余额清零、后续入账 | `Assets/Watermelon Core/Modules/UserCash/Scripts/UserCash.cs` |
| 裁剪保留 | `Assets/link.xml` |
| ReleaseLog 构建与日志开关 | `unity_build.sh`、`build_il2cpp.sh`、`Assets/Editor/BuildScript.cs`、`Assets/Watermelon Core/Scripts/GameLog.cs`、`Assets/Watermelon Core/Modules/Initializer/Scripts/Initializer.cs` |

## 2. 排查经过与证据

时间均为 2026-09-16，Asia/Shanghai。不同安装包和进程的证据分开看；[脱敏日志摘录](evidence/2026-09-16-withdraw-release.log)保留关键时间、进程、金额和错误，交易 ID 使用稳定别名。

| 阶段 | 观察与动作 | 能得出的结论 |
| --- | --- | --- |
| 初始源码调查 | 追踪 UI → Native → receiver → `WithdrawalFlow` → `UserCash` → 保存 → ACK；比较 Marble 实现 | 两项目都按 ID 去重，余额清零后保存再 ACK；存档实现不同不能直接证明是余额恢复问题 |
| 19:12:54–19:13:07 | 同一轮日志显示余额 475.29 → 0，Android 收到同 ID ACK，再领奖后余额为 7.65 | 这一轮正常，不能用于证明后续重新安装的 Release 包正常，也不能当作最终修复后的回归证据 |
| 19:19:26 后的新包 | Unity 发 `canReceive`，打开页参数为 259.35 / 3 / 12 / 22；19:20:22 Android 打印 callback，未见清零和 ACK；19:25:55 再次打开仍传 259.35 / 3 / 12 / 22 | Unity 余额和未付目标未推进。只见 Android JSON 打印，尚不能区分未送达、解析失败或业务退出 |
| 名称核对 | 本地 Android 源码资源为 `NativeEventReceiver` / `showWithdrawCallBack`；Unity 创建同名 GameObject 并定义同名方法 | 源码匹配。Android 资源有解密步骤，单靠源码不能证明安装包运行时的实际目标；后续接收器报错才直接证明到达 |
| 首次 ReleaseLog 导出 | 构建日志显示 `Development=False`、`Il2CppConfig=Release`、`PlayerLog=True`；产物中 `GameLog` 默认详细日志为 true，但设备仍无 C# 业务日志 | 导出参数执行成功，需追查运行时日志开关，不能反复要求用户重跑同一命令 |
| 修正运行时日志开关后 | 新包安装于 19:37:38；出现 `[NativeApi]`、`[UICashHeader]`、`[IAARewards]` 业务日志，仍为 Release / IL2CPP | ReleaseLog 日志可见性问题已闭合 |
| 19:38:11.815 | `NativeEventReceiver.showWithdrawCallBack` 报找不到 `ShowWithdrawCallBackResult` 构造函数 | 回调确实到达 Unity；失败点是 JSON DTO 创建，尚未进入余额清零与 ACK |
| 修复与交付 | 在 `link.xml` 保留整个提现 DTO，用户重打包后反馈“已解决”，再拆分提交 | 本次修复有用户真机确认；其他未专项验证的事务边界仍保持未验证状态 |

关键失败报文（交易 ID 已脱敏，字段和金额不变）：

```json
{"transactionId":"withdraw-failed-release","amount":241.85}
```

Unity 原始错误：

```text
[NativeEventReceiver] showWithdrawCallBack parse failed: Unable to find a constructor to use for type Watermelon.NativeBridge.NativeEventReceiver+ShowWithdrawCallBackResult. A class should either have a default constructor, one constructor with arguments or a constructor marked with the JsonConstructor attribute. Path 'transactionId', line 1, position 17.
```

这里的 `Path 'transactionId'` 是反序列化处理位置，不表示该字段的拼写或 JSON 语法错误。

## 3. 根因确定

### 直接根因：反射创建 DTO 所需成员未受裁剪保护

接收器调用：

```csharp
JsonConvert.DeserializeObject<ShowWithdrawCallBackResult>(json)
```

该嵌套数据类依赖 Newtonsoft 反射创建，Release 使用 High 裁剪。原 `link.xml` 保留了 `ShowVideoResult` 和 `CurrentRewardResult`，漏掉 `ShowWithdrawCallBackResult`。设备错误明确显示构造函数不可用；补充保留后用户验证恢复，根因闭合为 Release 裁剪保护遗漏。

`DoNotRename` 是防重命名标记，不等于 Unity Linker 的保留声明。类型名、回调方法名还存在，也不保证反射使用的构造函数完整保留。

失败路径：合法 JSON 到达 → 创建 DTO 失败 → 捕获 `JsonException` 并记录错误 → `transactionId` 保持空字符串 → 提前返回 → 不分发 `OnWithdrawSuccess` → 不清零、不保存交易、不 ACK。

### 放大排查成本的原因：Release 运行时关闭所有 C# 日志

项目初始化原来执行：

```csharp
Debug.unityLogger.logEnabled = Debug.isDebugBuild;
```

Release 中 `Debug.isDebugBuild` 为 false。这会在运行时关闭 C# Logger，包括解析失败的 `Debug.LogError`。仅开启 `PlayerSettings.usePlayerLog` 和 `DEBUG_LOGS` 仍不够。

因此“Android 日志正常、Unity 没日志”在这里不是 Unity 未运行的证据，而是观测链缺了一层。

## 4. 解决方案与提交

### 提现解析修复

在既有 `Assets/link.xml` 的 `Assembly-CSharp` 节点内添加：

```xml
<type fullname="Watermelon.NativeBridge.NativeEventReceiver/ShowWithdrawCallBackResult"
      preserve="all"/>
```

- XML 中嵌套类型使用 `/`；异常中的类型名显示 `+`，不能直接照抄为 XML 类型路径。
- 保留整个 DTO 的构造函数和字段。无需修改 Android JSON，也无需新增余额回滚、关卡校验或重试业务。
- 不以全局降低 Release 裁剪等级作为本次正式修复；构造函数单独写出来也不等于会被 Linker 保留。
- 其他项目应按实际程序集、类型及序列化库配置等价保留；不能机械复制本项目类型名。

对应提交：`6d6f6fb` — `fix: 保留提现回调类型以修复 Release 解析失败`。

### Release 日志支持

增加 `bash unity_build.sh releaselog`，继续保持非 Development、IL2CPP Release、High 裁剪；因此能保留本次问题的构建条件，而不会因切成 Debug / Low 裁剪掩盖问题。

三层开关必须一起检查：

1. 构建期间设置 `PlayerSettings.usePlayerLog = true`，保存并在结束后恢复原值。
2. `BuildPlayerOptions.extraScriptingDefines` 为该次构建加入 `DEBUG_LOGS`，使 `GameLog` 详细日志默认开启。
3. `Initializer.Init` 在 `DEBUG_LOGS` 下开启 `Debug.unityLogger.logEnabled`，其余构建沿用原行为。

输出为 `Builds/Android/ReleaseLog`，构建/IL2CPP 日志分别为 `ReleaseLog_build.log`、`ReleaseLog_il2cpp.log`。默认脚本同步既有 Android 壳并编译 ABI 库，APK 仍由宿主打包；本次未因排查改动 Android 业务源码。

对应提交：`24ebcce` — `dev: 增加带日志的 Release 导出模式`。

## 5. 排除项与独立隐患

| 方向 | 本次结论 |
| --- | --- |
| Android JSON 字段/语法错误 | 排除：JSON 合法，非空 ID，错误是 Unity 无法构造目标类型 |
| 回调对象名或方法名不一致 | 对 19:38 的失败轮次排除：接收器自身已输出解析异常 |
| Unity 按当前关卡拒绝扣款 | 当前回调实现不做关卡资格校验；Android 测试加关和目标推进不是 Unity 已结算的证据。本次不改变既有业务合同 |
| 历史累计奖励覆盖余额 | 调查时 `ClaimReward` 只向 `UserCash` 增加本次奖励；`TotalClaimedUsd` 是历史统计，未发现将它写回当前余额的代码 |
| 保存失败导致旧余额恢复 | 不是本轮已确认根因：错误在反序列化阶段，尚未调用保存。独立调查发现 `Serializer.Serialize` 吞写盘异常、普通保存可在后台线程运行；同步保存调用返回不必然代表落盘成功。这些隐患本次没有修复，不得被事故结案掩盖 |
| Marble 的实现是否能证明本项目没问题 | 不能：Marble 余额使用 ProjectPrefs/PlayerPrefs，jam 使用 SaveController 文件存档；必须逐项目检查构建、解析和存档，不因业务流程相似而互相替代验收 |

## 6. 后续遇到同类问题的诊断顺序

1. 记录当前包版本、安装时间、PID、构建类型和日志截止时间；换包后重新划定证据范围。
2. 用同一交易 ID 关联 Native 输出、Game 接收/解析、余额变化和 ACK，不把“打印 JSON”当成消息已经被消费。
3. 没有 Game 日志时先核对 Player 日志、编译定义、运行时 Logger 和日志过滤，再判断回调有没有执行。拿到设备日志可解释错误后，不继续扩大为无关 APK 逆向或全仓搜索。
4. 只有 Release 失败时，检查反射 DTO 的构造函数/字段保留和序列化异常。出现明确错误前记录为候选原因，不把裁剪或保存问题先写成已确认事实。
5. 确认 `UnitySendMessage` 的第一个参数是 GameObject 名称，不是 C# 命名空间或完整类名；资源经过加密/替换时，必要时核对最终运行值。
6. 命中具体漏保留类型后做局部修复，保留 Release 的其他设置，重新走原复现路径；禁止提前 ACK 或吞掉解析失败伪装成功。
7. 将稳定规则补到唯一验收入口；项目事故细节留在本 Issue，其他模块和 profile 用链接导航。

## 7. 验证结果与边界

| 证据 | 状态 |
| --- | --- |
| 事故发生前某轮 475.29 → 0 → ACK → 7.65 | Agent 抓到设备日志；属于对照样本，不是修复后的验证 |
| Release 回调进入 receiver 后构造函数缺失 | Agent 抓到设备日志，确认失败位置 |
| ReleaseLog 保持 Release 且业务日志可见 | 构建产物/构建日志及设备日志确认 |
| XML 格式、目标类型/消费者对应、项目知识链接和 diff | 修改时机械检查通过；提交可追溯 |
| 加入保留声明后问题解决 | 用户明确反馈“已解决”；未额外采集修复后完整日志 |
| 重发去重、领奖后重发、重启恢复、保存失败恢复 | 本轮未完整专项执行，不自动标为通过；按 canonical 验收清单选择受影响项验证 |

本 Issue 是事故复盘与诊断入口，不复制完整业务验收清单。Editor / mock 通过不能替代目标 IL2CPP Release / High 裁剪设备验证。
