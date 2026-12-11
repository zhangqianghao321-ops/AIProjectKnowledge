# 外部技能能力入口

本页登记适用条件和维护位置，不保存技能正文、脚本或第二套验收清单。跨项目执行规则仍以 [workflow](workflow.md) 为准；具体项目规则和当前状态以项目文档为准。

## 能力路由

| 能力 | 何时使用 / 输入 | 执行入口 | 交付与边界摘要 |
| --- | --- | --- | --- |
| 文档治理 | 用户要求整理项目文档、AGENTS 或入口；提供目标仓库及现有文档索引 | [docs-governance](../../../Desktop/work/codex-skills/skills/docs-governance/SKILL.md) | 收口当前事实、历史归档和导航，检查适用的文档引用；不据此改动玩法代码。具体检查以技能和目标仓库为准 |
| APK 专项分析 | 拆包后解释启动、功能调用链、缓存或首帧；提供 APK/分包与目标问题 | [apk-analysis](../../../Desktop/work/codex-skills/skills/apk-analysis/SKILL.md) | 按技术栈定点取证；区分静态机制与运行观测，不自动扩展成工程复建 |
| Unity APK 核心玩法复建 | 从 Unity APK/XAPK 恢复资源、配置和玩法并复建工程；提供原包、输出工程和用户约定范围 | [unity-apk-core-rebuild](../../../Desktop/work/codex-skills/skills/unity-apk-core-rebuild/SKILL.md) | 交付可编辑工程与恢复证据；仅导出文件不等于玩法可用。Editor、视觉及设备边界以技能和项目约定为准；非 Unity 包或单个方法逆向不走此端到端入口 |

### Darwin 技能入口

主 Agent 按[技能效果验证](workflow.md#用-darwin-验证技能效果)调用已安装的 `darwin-skill`，读取其 `SKILL.md` 及所引用的评估协议。本机安装位置为 `~/.codex/skills/darwin-skill/`。技能正文、盲评配对和计票脚本由 [Darwin 上游仓库](https://github.com/alchaincyf/darwin-skill)维护。

## 维护和接入

- 上表自维护技能的唯一来源为 [codex-skills](../../../Desktop/work/codex-skills/README.md)；指令和脚本只在该仓库更新。本知识库仅维护路由和适用条件，既有 `skills/` 内容不在本次迁移范围内。
- 当前本机通过 `~/.codex/skills/docs-governance` 、`~/.codex/skills/apk-analysis` 和 `~/.codex/skills/unity-apk-core-rebuild` 链接发现。使用前确认源文件可读；这些本机相对链接不保证其他机器拥有同一目录布局。
- 换机器或移动仓库时先找到独立源，按其 README 接入并更新本页链接；缺失时说明具体缺口，继续不受影响的工作，不临时复制一份指令作为新真相源。导航登记本身不等于安装技能。
- 技能中的通用摘要不覆盖用户指令、项目差异或现有模块合同。Pixel Gem Loop 的关卡数据、恢复记录和验收状态继续留在项目，不能推广为其他项目的默认事实。
- `codex-skills/archive` 是历史材料，不作为启用入口。变更技能后按技能自身要求验证；仅修改导航时核对入口可读、链接有效和规则归属，不触发 Unity 或设备测试。
