# Configurable Level Progression

## Responsibility

负责“大关 `Level` + 关内关 `SubLevel`”的配置解析、运行时推进、存档恢复、UI 显示语义和对外 adapter 合同。

机制固定，具体如何分关全部由配置决定。本模块不规定某个项目必须从第几关开始出现关内关，也不把 `1/3/5/8` 等项目数值写死在代码中。

本模块不负责实际关卡内容生成、难度选择、奖励数值、提现目标或 UI 美术。它只提供稳定的玩家进度坐标和推进事件。

## Owner / Entry

- `LevelProgressService` 或项目等价服务是分关配置解析和进度坐标计算的唯一负责人。
- `GameManager` 或项目等价玩法入口只通过该服务读取当前规则并提交“当前关内关已完成”。
- `ProjectGameAdapter` 或等价 adapter 向 UI、奖励、提现和其他模块暴露只读进度。
- Save System 保存玩家进度；Config System 加载分关规则；Resource/Level Selection System 决定该坐标实际加载哪个内容资源。

禁止 UI、提现、奖励或关卡 prefab 各自计算一套关内关数量。

## Terminology

```text
Level / ParentLevel / MainLevel
    UI 顶部显示的大关编号，也是对外商业系统使用的关卡编号。

SubLevel / Segment / In-Level Stage
    当前大关内部的挑战序号，使用 1-based 编号。

SubLevelCount (m)
    当前大关一共需要完成的关内关数量。

Progress Coordinate
    (Level, SubLevelIndex, SubLevelCount)，例如 (4, 3, 5)。

Content Sequence Index
    可选的连续内容序号，用于把大小关坐标映射到资源或难度系统；不是玩家显示关卡。
```

## Fixed Semantics

- `Level N` 表示第 N 个大关。
- 玩家只有完成当前大关的最后一个关内关，才能进入 `Level N + 1`。
- `SubLevelIndex` 从 1 开始；禁止运行时出现 `0/m`。
- `SubLevelCount = 1` 表示该大关是单关。
- 失败、重试、返回首页、场景重载和重新进入游戏都不得回退已保存的 `(Level, SubLevelIndex)`。
- 提现等只按大关工作的模块读取 `Level`，不得把 `SubLevelIndex` 或连续内容序号当作大关。

## Configuration Contract

项目可以使用 Excel、JSON、ScriptableObject 或等价配置源，但必须能表达以下字段：

```text
ruleId
levelFrom
levelTo              # 0 表示无上限
levelMode            # Normal / Composite，或项目等价枚举
subLevelCountRule    # 一个正整数或正整数循环序列
progressVisible
enabled
remark               # 仅说明，不参与运行时判断
```

推荐运行时结构：

```json
{
  "rules": [
    {
      "ruleId": "Normal_1_3",
      "levelFrom": 1,
      "levelTo": 3,
      "levelMode": "Normal",
      "subLevelCountRule": [1],
      "progressVisible": false,
      "enabled": true
    },
    {
      "ruleId": "Composite_4",
      "levelFrom": 4,
      "levelTo": 4,
      "levelMode": "Composite",
      "subLevelCountRule": [5],
      "progressVisible": true,
      "enabled": true
    },
    {
      "ruleId": "Composite_5",
      "levelFrom": 5,
      "levelTo": 5,
      "levelMode": "Composite",
      "subLevelCountRule": [8],
      "progressVisible": true,
      "enabled": true
    },
    {
      "ruleId": "Composite_6_Plus",
      "levelFrom": 6,
      "levelTo": 0,
      "levelMode": "Composite",
      "subLevelCountRule": [3, 5, 8],
      "progressVisible": true,
      "enabled": true
    }
  ]
}
```

以上只是可直接采用的默认示例，不是代码常量。项目可以通过配置把 Level 3 改成 3 个关内关、改变循环、隐藏进度或定义其他范围。

如果项目配置管线只能保存字符串，`"3,5,8"` 可以作为导出格式；配置层必须先解析为正整数数组，业务层不得重复解析字符串。

## Configuration Validation

加载时必须 fail fast：

- `ruleId` 非空且唯一。
- 启用规则按 `levelFrom` 严格递增。
- `levelFrom >= 1`；有限范围满足 `levelTo >= levelFrom`。
- 启用范围从 Level 1 连续覆盖，不重叠、不留空档。
- `levelTo = 0` 只允许出现在最后一个启用规则。
- `subLevelCountRule` 至少包含一个值，所有值必须大于 0。
- `Normal` 默认要求所有数量均为 1；如果项目需要隐藏的多阶段玩法，应使用明确的项目模式名，不能伪装为普通单关。
- `progressVisible` 只控制显示，不得改变推进或存档。

非法配置必须指出 `ruleId` 和字段；禁止静默退回代码中的旧分关表。

## Rule Resolution

给定大关 `level`：

```text
rule = first enabled rule where
       level >= levelFrom
       and (levelTo == 0 or level <= levelTo)

offset = level - rule.levelFrom
subLevelCount = rule.subLevelCountRule[offset % rule.subLevelCountRule.length]
```

示例中：

```text
Level 4 -> 5
Level 5 -> 8
Level 6 -> 3
Level 7 -> 5
Level 8 -> 8
Level 9 -> 3
```

## Runtime State

最小持久状态：

```text
currentLevel
currentSubLevelIndex
```

派生状态不得重复保存：

```text
currentSubLevelCount = resolve(currentLevel)
isLastSubLevel = currentSubLevelIndex >= currentSubLevelCount
progressVisible = resolvedRule.progressVisible && currentSubLevelCount > 1
```

如果资源选择使用随机袋、压力池或其他有状态映射，其状态属于 Resource/Level Selection System，必须按 `(Level, SubLevelIndex)` 或稳定内容坐标关联，并单独记录迁移策略。

## Initialization And Normalization

启动时：

1. 配置完成加载和校验。
2. Session 建立用户命名空间。
3. 读取 `currentLevel`，缺失时为 1。
4. 读取 `currentSubLevelIndex`，缺失时为 1。
5. 用当前配置解析 `m`。
6. 将 `Level` 限制为至少 1，将 `SubLevelIndex` 限制在 `1..m`。
7. 只有归一化结果变化时才回写存档。
8. 使用归一化坐标加载实际内容。

Default migration：配置更新后如果旧 `SubLevelIndex > 新 m`，保持原大关并收敛到 `m/m`，不自动跳过整个大关。产品要求其他迁移时，必须在发布配置前给出版本化迁移函数。

## Progression

当前关内关成功后计算下一坐标：

```text
if currentSubLevelIndex < currentSubLevelCount:
    next = (currentLevel, currentSubLevelIndex + 1)
else:
    next = (currentLevel + 1, 1)
```

Required order：

```text
accept current completion once
-> finish required reward/transition gate
-> compute next coordinate once
-> persist next Level + SubLevelIndex in one save boundary
-> load next content
-> publish progress/level events
```

- 同一次完成事件必须防重复，不能连续推进两个关内关。
- 保存失败时不得销毁当前可恢复状态或宣布进入下一坐标。
- 最终内容边界由项目关卡内容系统处理；不能生成不存在的资源。

## Failure, Retry And Re-entry

- 失败只改变当前挑战状态，不修改 `Level` 或 `SubLevelIndex`。
- Retry、Reload、返回首页和冷启动都重新解析同一保存坐标。
- 如果当前子关使用有状态资源映射，Retry/Reload 必须恢复相同资源，不得推进随机袋或重新抽取。
- 临时 Continue、复活或道具恢复成功后仍停留在当前坐标，直到真正完成该关内关。

## Content Sequence Index

只有目标项目需要连续内容序号时才计算：

```text
contentSequenceIndex =
    sum(resolveSubLevelCount(level) for level in 1..currentLevel-1)
    + currentSubLevelIndex
```

- 该值是 1-based 内容坐标，不是 UI Level。
- 大范围循环规则应按完整周期求和，避免启动时逐关扫描。
- 修改早期分关数量会让后续所有 `contentSequenceIndex` 位移。例如把 Level 3 从 3 个关内关改为 1 个，会让 Level 4 之后整体前移 2。
- 如果资源、随机种子、压力牌堆或存档以该序号为键，修改配置前必须制定重算、清理或版本迁移方案。

## UI Contract

```text
single level:
    Level N

composite level with visible progress:
    Level N  n/m
```

- UI 的 `N` 只读取 adapter 的 `CurrentLevel`。
- `n/m` 读取 `CurrentSubLevelIndex/CurrentSubLevelCount`。
- 显示条件必须读取 `progressVisible && m > 1`，不能仅凭关卡编号写死“Level 4 起显示”。
- 进入复合大关时从 `1/m` 开始。
- 多语言系统负责 `Level` 标签；数字与进度作为参数或独立字段显示。

## Adapter And Events

对外 adapter 至少提供：

```text
CurrentLevel
CurrentSubLevelIndex
CurrentSubLevelCount
IsLastSubLevel
OnLevelProgressChanged      # 任意 Level/SubLevel 坐标变化
OnLevelChanged              # 只有大关变化
```

事件必须在新坐标保存并成功加载到可用状态后发布。监听和解绑必须成对出现。

Consumers：

- HUD 使用完整坐标显示。
- 提现、功能解锁和以大关为口径的商业逻辑只使用 `CurrentLevel`。
- 奖励系统消费“关内关完成”事件；是否每个关内关发奖由 Reward Flow/项目需求决定。
- 资源选择系统消费完整坐标或内容序号，不反向修改玩家进度。

## Exceptions

- 旧项目已有等价的 Chapter/Stage/Wave 体系时，先建立术语映射，不要求为了命名一致而重构。
- 项目只有单层关卡时，可以让所有规则返回 `m=1`，不需要额外 UI。
- 服务器权威进度项目由服务端存储坐标；本模块的推进与显示语义保持不变，本地存档只作缓存。

## Forbidden

- 在代码中写死“Level 4=5、Level 5=8、Level 6 起循环”。
- 用资源关编号、连续内容序号或 `n` 替代 UI 大关编号。
- 每帧或每个 UI 各自解析分关配置。
- 失败、重载或返回首页时把 `SubLevelIndex` 重置为 1。
- 先发布下一关事件、后保存玩家坐标。
- 修改早期分关配置却不评估后续内容序号和已有玩家存档。
- 让提现模块自行推算大关/关内关关系。

## Related Modules

- `modules/config-system.md`
- `modules/save-system.md`
- `modules/event-system.md`
- `modules/ui-system.md`
- `modules/resource-system.md`
- `modules/reward-flow.md`
- `modules/level-gated-cashout.md`

## Verification

- 配置覆盖检查：Level 1 起无空档、无重叠，循环规则重复执行稳定。
- 解析检查：对每个固定规则边界及至少两个完整循环验证 `m`。
- 推进检查：`1/m -> ... -> m/m -> next Level 1/nextM`。
- 显示检查：单关不显示 `n/m`；复合关按配置显示且不出现 `0/m`。
- 恢复检查：失败、Retry、Reload、返回首页和冷启动保持相同坐标与资源。
- 防重检查：同一完成事件只推进一次。
- 配置迁移检查：缩短、增加早期关内关数量后，当前坐标和内容映射按迁移方案处理。
- 消费者检查：提现和大关解锁只读 `CurrentLevel`，HUD 读取完整坐标。
