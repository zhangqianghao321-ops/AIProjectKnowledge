# 共享工作流

## 默认执行流程

1. **确定目标。** 按[项目入口](../AGENTS.md)核实项目、版本和用户要求。写清从哪个入口、做什么、要看到什么；有同类工单时，按[开工条件](workflow-details.md#需求边界与开工条件)带入已知漏验场景。分歧会改变结果时，只确认受影响部分，其余已授权工作继续。
2. **选负责人。** 能从当前源码直接核实的单一事实查询，默认由主 Agent 只读办理，答复附上源码位置和依据。单独要求实测时，由对应岗位从实际入口验证。修改由对应实施岗位完成并自验。跨端排查或独立判断交相应岗位。参见[同一动效的三种请求](workflow-details.md#同一动效的三种请求)。
3. **按影响验证。** 局部修改由实施者从实际入口[按场景取证](workflow-details.md#按本单涉及的场景取证)。奖励、余额、存档写入、异步回调、共享接口或多人合并时查看独立审查与 QA 条件，命中哪项就执行哪项。
4. **交付。** 达到约定终点，给出结果、证据和未验边界。需接续时更新原工单；出现可复用经验时按项目入口做知识更新判断。

**按任务选读细则**

- 开工与接续 · <a id="需求边界与开工条件"></a>[需求](workflow-details.md#需求边界与开工条件) · <a id="授权与信息缺口"></a>[授权](workflow-details.md#授权与信息缺口) · <a id="局部阻塞"></a>[阻塞](workflow-details.md#局部阻塞) · <a id="任务接续与分支边界"></a>[接续](workflow-details.md#任务接续与分支边界) · <a id="变更文档职责"></a>[文档职责](workflow-details.md#变更文档职责)
- 实施与派工 · [实施与工具](workflow-details.md#默认执行流程) · [竞品](competitor-analysis.md#竞品任务入口) · <a id="unity-ui-制作与验收"></a>[UGUI](workflow-details.md#unity-ui-制作与验收) · <a id="unity-玩法与业务派工"></a>[玩法](workflow-details.md#unity-玩法与业务派工) · <a id="unity-android-联调派工"></a>[宿主联调](workflow-details.md#unity-android-联调派工) · <a id="unity-多系统并行派工"></a>[多系统](workflow-details.md#unity-多系统并行派工) · <a id="减少重复工作"></a>[交接](workflow-details.md#减少重复工作)
- 验证与收尾 · <a id="code-review"></a>[独立审查](workflow-details.md#code-review) · <a id="unity-独立-qa-派工"></a>[独立 QA](workflow-details.md#unity-独立-qa-派工) · <a id="验证范围"></a>[验证范围](workflow-details.md#验证范围) · <a id="测试现场保护"></a>[现场保护](workflow-details.md#测试现场保护) · <a id="验证结束条件"></a>[结束条件](workflow-details.md#验证结束条件) · <a id="收尾与提交"></a>[提交](workflow-details.md#收尾与提交) · <a id="自动复盘与效果验证"></a>[复盘](workflow-details.md#自动复盘与效果验证)
- 性能专项 · <a id="unity-性能验证的触发时机"></a>[触发条件](workflow-details.md#unity-性能验证的触发时机) · <a id="unity-性能基线"></a>[基线](workflow-details.md#unity-性能基线) · <a id="unity-性能测量指标"></a>[指标](workflow-details.md#unity-性能测量指标) · <a id="unity-性能通过标准"></a>[标准](workflow-details.md#unity-性能通过标准) · <a id="unity-性能问题闭环"></a>[复验](workflow-details.md#unity-性能问题闭环)
- 专项工具 · <a id="使用-codegraph-核对调用关系"></a>[CodeGraph](workflow-details.md#使用-codegraph-核对调用关系) · <a id="主动引入新技能"></a>[引入技能](workflow-details.md#主动引入新技能) · <a id="用-darwin-验证技能效果"></a>[Darwin 对照](workflow-details.md#用-darwin-验证技能效果)
