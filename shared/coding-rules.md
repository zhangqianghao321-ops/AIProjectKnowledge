# Coding Rules

## 通用规则

- 先理解项目现有模式,再改代码。
- 只改需求相关范围。
- 不顺手重构相邻代码。
- 不手动编辑自动生成文件。
- 不把项目特殊做法提升为全局规则。
- 涉及奖励、广告、Native、存档、关卡进度时,必须读相关模块文档和 project profile。

## 验证规则

Unity 项目:

- 优先用 Unity Editor / MCP / 可观察现象验证。
- `.csproj` 和 `.sln` 由 Unity 自动生成,不要手动编辑。
- 修改 `.cs` 后需要触发 Unity 刷新或编译。

Cocos 项目:

- 注意 `assets/Scripts/Data/` 中自动生成文件。
- 代码生成由项目脚本或工具负责,不要直接改生成物。
- 事件监听必须成对解绑。

## 文档规则

- 稳定规则必须可执行。
- 项目差异写入 project profile。
- 不确定内容写入 proposal。
- 变更知识库时更新 changelog。

