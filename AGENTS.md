# Agent Instructions

全部思考和回复使用简体中文。

本知识库是 AI 可执行、可审慎进化、单一真相源的项目知识库。工作目标是减少用户重复描述,并让每次项目经验可以安全沉淀。

## 工作前必须读取

1. `index.md`
2. `_system/evolution-rules.md`
3. `_system/update-policy.md`
4. `_system/consistency-check.md`
5. 当前项目对应的 `project-profiles/*.md`
6. 当前任务相关的 `modules/`、`engines/`、`recipes/`、`issues/`

如果正在真实项目中工作,还必须优先读取该项目根目录的 `AGENTS.md` 或 `CLAUDE.md`。项目内文档优先描述项目事实,本知识库提供全局规则和模板。

## 默认决策顺序

1. 先判断项目类型: Unity / Cocos / 其他。
2. 读取项目 profile,确认项目路径、引擎版本、框架版本和特殊规则。
3. 读取模块真相源,不要只依赖 recipe。
4. 读取匹配 recipe,按步骤实施。
5. 检查相关 issue,避免重复踩坑。
6. 修改代码后做可观察验证。
7. 任务结束后执行 Knowledge Update Check。

## 工具选择

- 已验证收益:相比不指定 Excel 操作方式,明确使用 Python 直接处理可缩短约 5-10 分钟。
- 操作 Excel 文件时,包括读取、写入、批量修改、公式或格式调整和结果校验,必须直接使用 Python 处理。
- 项目已有 Python 导表或 Excel 处理脚本时,必须优先调用现有脚本;现有脚本不满足需求时,再编写最小范围的 Python 脚本补充能力。
- 不要省略 Excel 操作方式,也不要把打开 Excel 应用后手工编辑作为默认方案。

## Knowledge Update Check

每个项目任务结束后,必须判断是否产生可复用知识。

可以更新知识库的情况:

- 框架规则变得更清楚。
- 出现新的高复用需求模式。
- 修复了会跨项目重复出现的问题。
- 发现项目特有约束。
- 发现现有文档过时、含糊或冲突。

禁止直接更新稳定文档的情况:

- 新知识只来自一次偶然现象,无法判断是否通用。
- 新规则会改变 `modules/` 或 `engines/` 中已有规则。
- 不确定这是通用规则、引擎规则还是项目差异。
- 需要用户确认商业规则、SDK 账号、删除风险或设计取舍。

遇到禁止情况时,写入 `inbox/proposals/`,并在最终回复中说明等待确认点。

## 单一真相源

稳定规则只能放在一个主文档中。

- UI 规则: `modules/ui-system.md`
- 资源规则: `modules/resource-system.md`
- 配置规则: `modules/config-system.md`
- 用户会话规则: `modules/session-system.md`
- 事件规则: `modules/event-system.md`
- 存档规则: `modules/save-system.md`
- 奖励规则: `modules/reward-flow.md`
- 大关与关内关进度规则: `modules/level-progression.md`
- 提现资格与交易规则: `modules/level-gated-cashout.md`
- 广告规则: `modules/ads-system.md`
- Native 规则: `modules/native-bridge.md`
- Unity 引擎规则: `engines/unity/`
- Cocos 引擎规则: `engines/cocos/`
- 项目差异: `project-profiles/`

Recipe 只能引用规则,不能另写一套相互独立的规则。
