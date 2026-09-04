# Unity Overview

## Standard Version

新 Unity 项目默认统一到 `Unity 2022.3.62f3`,除非项目开始时明确指定其他版本。

## Default Architecture

- 单主场景。
- 统一主 Canvas。
- UIManager 分层管理。
- 资源注册和加载入口统一。
- 本地存档使用 `ProjectPrefs` 封装 `PlayerPrefs`。
- Native 回调入口为 `ReceiveEventManager`。
- 具体玩法通过 `IProjectGameAdapter` 或等价 adapter 接入商业化和通用基础包。

## Existing Project Rule

如果旧项目已有核心玩法和状态机,不要为了统一而大改。先用 project profile 记录事实,再做薄适配层。

## Verification

Unity 项目多数没有自动化测试。验证用可观察现象描述:

- 打开什么场景。
- 点什么。
- 看到什么。
- Console 是否有 Error/Exception。

