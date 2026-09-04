# Config System

## Responsibility

负责配置加载、查询、只读访问、生成物边界和多语言占位符。

## Default Rules

- 配置必须在业务 UI 打开前完成加载。
- 配置加载失败要定位到配置名和步骤。
- 有 Excel 源表时,Excel 是配置源,运行时 JSON 是导出结果。
- Excel 源表的读取、写入、批量修改和校验遵循 `AGENTS.md` 的 Python 操作规则。
- Excel 导出 JSON 必须走项目统一工具,不要手写转换脚本。
- UI 脚本只传入多语言参数,不要拼接多语言句子。
- 多语言占位符统一使用 `{0}`、`{1}`、`{2}`。
- 自动生成配置文件不要手动编辑。

## Unity Rules

- 新通用基础包使用 `ConfigRegistry` 或等价配置入口。
- 配置表、语言表、国家配置、奖励配置、CashOut 配置必须写清位置和加载时机。

## Cocos Rules

- `chips` 使用 `ClientConfig.init()` 加载 JSON 配置。
- Cocos 通用框架配置工具位于 `tools/tools/change2json.py`。
- Excel 源表放在 `tools/config/`,导出中间结果放在 `tools/jsonOut/`,运行时 JSON 放在 `assets/resources/config/`。
- Excel 表第 1 行是字段名,第 2 行是字段类型,第 3 行是注释,第 4 行开始是数据。
- Excel 第 1 列作为行 key;空 key 行不导出。
- 类型 `none` 不导出字段。
- `Level.xlsx` 和 `Level_*.xlsx` 使用 `tools/tools/level_converter.py` 生成数组格式 JSON。
- `gameconfig.json`、`language.json`、`currency.json`、`dealcolor.json`、`bwm.json` 是关键配置。
- 注意进度语义差异: `mCurProgress` 是当前最大进度,`mCurTargetProgress` 是目标进度。

## Verification

- 启动日志能看出配置加载完成。
- Excel 导出后,目标 JSON 同时出现在 `tools/jsonOut/` 和 `assets/resources/config/`。
- 新功能配置在 UI 打开前可读。
- 默认值和缺失配置行为明确。
