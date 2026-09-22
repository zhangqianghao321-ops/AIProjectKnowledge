# Save System

## Responsibility

负责本地数据读写、默认值、清理、迁移和项目差异。

## Default Rules

- 业务代码不要直接散落底层存档 API。
- 清进度仅清理已授权用户、命名空间和范围内的相关 key。
- 存档 key 要有统一定义或文档。
- 奖励领取、广告次数、弹窗触发历史必须有明确 key。

## Unity Rules

- 新通用基础包默认使用 Unity `PlayerPrefs`,通过 `ProjectPrefs` 封装。
- 不默认使用 ES3。
- 如果旧项目已经使用 ES3,必须记录在 project profile,并按项目事实处理。

## Cocos Rules

- `chips` 使用 `StorageManager`,底层基于 localStorage。

## Verification

- 清进度后关卡、奖励、弹窗历史都回到预期状态。
- 只清一部分存档不会造成假重置。


测试写入遵循 [统一流程的现场保护](../shared/workflow.md#测试现场保护)，优先隔离命名空间；清理测试数据不能扩大到用户原存档。
