# Recipe: Export Excel Config To JSON

## When To Use

Cocos 项目使用 Excel 维护配置表,运行时通过 `assets/resources/config/*.json` 读取配置。

## Inputs Needed

- Excel 源文件目录: `tools/config/` 或项目 profile 记录的等价路径。
- 转换脚本: `tools/tools/change2json.py`。
- 输出目录: `tools/jsonOut/`。
- 运行时配置目录: `assets/resources/config/`。
- Excel 表结构和字段类型。

## Excel Format

- 第 1 行: 字段名。
- 第 2 行: 字段类型。
- 第 3 行: 注释。
- 第 4 行开始: 数据。
- 第 1 列: 行 key;空 key 行不导出。
- 类型 `none`: 不导出该字段。
- 支持类型: `number`、`num`、`string`、`array1string`、`array1`、`array1number`、`array1num`、`array2string`、`array2`、`array2number`、`array2num`。

## Steps

1. 读取 `modules/config-system.md`。
2. 确认项目 profile 中记录的工具目录和运行时配置目录。
3. 按 `AGENTS.md` 的 Excel Python 操作规则,修改并校验 `tools/config/*.xlsx` 中的字段或数据。
4. 在项目根目录执行 `python3 tools/tools/change2json.py`。
5. 确认脚本生成 `tools/jsonOut/*.json`。
6. 确认脚本已复制 JSON 到 `assets/resources/config/`。
7. 如果新增配置文件,同步更新 `ClientConfig` 或等价配置注册表。
8. 启动项目,确认 `StepInitRes` 或等价步骤能加载新 JSON。

## Level Tables

- `Level.xlsx` 和 `Level_*.xlsx` 使用 `tools/tools/level_converter.py`。
- Level 表输出数组格式 JSON。
- `WordGroup` 必须满足 `Xaxis * Yaxis == WordGroup.length`。
- 多语言 Level 表输出文件名保持小写,例如 `Level_en.xlsx` -> `level_en.json`。

## Forbidden

- 不要手动编辑由 Excel 生成的运行时 JSON。
- 不要打开 Excel 应用手工修改源表;使用 Python 读取、写入和校验 Excel。
- 不要跳过 `ClientConfig` 或等价配置入口直接读取散落 JSON。
- 不要把 Excel 表结构写成只对单个项目成立的通用规则。
- 不要把 `.DS_Store`、临时 Excel 文件或 `~$` 缓存文件纳入配置源。

## Verification

- 脚本日志显示所有目标 Excel 已转换完成。
- `tools/jsonOut/` 中存在目标 JSON。
- `assets/resources/config/` 中目标 JSON 已更新。
- JSON 能被解析,启动时配置加载无 Error。
- 新配置能通过统一配置入口读取。
