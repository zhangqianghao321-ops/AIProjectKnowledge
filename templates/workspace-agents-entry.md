# Workspace AGENTS Entry

全部思考和回复使用简体中文。

本文件用于 `/Users/zhangqiang/Desktop/work/` 层级,让该目录下的项目发现全局知识库。它只保存入口规则,不保存具体项目规则。

全局知识库:

`/Users/zhangqiang/Documents/AIProjectKnowledge`

## Default

1. 进入真实项目工作时,先读取当前项目根目录的 `AGENTS.md` 或 `CLAUDE.md`;如果二者都不存在,读取本文件后继续下一步。
2. 读取 `/Users/zhangqiang/Documents/AIProjectKnowledge/AGENTS.md`。
3. 根据当前项目路径匹配 `/Users/zhangqiang/Documents/AIProjectKnowledge/project-profiles/*.md`。
4. 只读取当前任务相关的 `modules/`、`engines/`、`recipes/`、`issues/`。
5. 项目内文档和代码优先描述项目事实;全局知识库提供跨项目规则、模板和问题手册。
6. 任务结束后执行 Knowledge Update Check。

## Exception

- 当前任务不属于 `/Users/zhangqiang/Desktop/work/` 下的 Unity 或 Cocos 项目时,不要强制读取项目 profile。
- 当前项目没有 profile 时,先按项目内文档和代码工作;需要沉淀项目差异时再创建或更新 profile。

## Do Not

- 不要把一个项目的 profile 套用到另一个项目。
- 不要把 recipe 当成模块真相源。
- 不要在本文件记录具体项目事实。
