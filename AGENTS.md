# Agent Instructions

全部思考和回复使用简体中文。

本知识库是 AI 可执行、可审慎进化、单一真相源的项目知识库。工作目标是减少用户重复描述,并让每次项目经验可以安全沉淀。

## 工作入口

1. 真实项目先读项目根目录 `AGENTS.md` 或 `CLAUDE.md`,再读本文件。
2. 读取 [index.md](index.md) 定位适用 profile 和当前任务相关 module、engine、recipe、issue；没有匹配 profile 时依据项目文件继续,不套用其他项目。
3. 先读[共享工作流入口](shared/workflow.md)，命中专项条件时再读所链接的对应章节。通用执行规则以这套工作流为准。
4. 修改知识库时读取 `_system/evolution-rules.md`、`_system/update-policy.md`、`_system/consistency-check.md`；出现规则冲突时再读 `_system/conflict-resolution.md`。

同一任务已读且未变化的文档不重复读取。纯知识库任务不强制匹配游戏 profile。

## 工具选择

- 操作 Excel 文件时,包括读取、写入、批量修改、公式或格式调整和结果校验,必须直接使用 Python 处理。
- 项目已有 Python 导表或 Excel 处理脚本时,必须优先调用现有脚本;现有脚本不满足需求时,再编写最小范围的 Python 脚本补充能力。
- 不要省略 Excel 操作方式,也不要把打开 Excel 应用后手工编辑作为默认方案。

## Knowledge Update Check

每个项目任务结束后判断是否产生可复用知识；无新知识时无需创建文档。

更新等级、既有授权、proposal 去重和稳定区准入统一遵循 [_system/evolution-rules.md](_system/evolution-rules.md)。知识更新的待决定事项不阻塞原任务中可以独立完成的工作。

## 单一真相源

稳定规则只能放在一个主文档中。Skill 和模板负责路由与编排,需要摘要时标明以真相源为准,不另维护业务合同或验收清单。

- 需求边界、开工条件、授权、阻塞、验证范围和结束条件: `shared/workflow.md`
- 知识演进与提案准入: `_system/evolution-rules.md`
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
