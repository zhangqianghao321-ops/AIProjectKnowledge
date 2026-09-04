# Recipe: Add UI Page

## When To Use

需要新增 HUD、常驻 UI 或普通页面。

## Inputs Needed

- UI 名称。
- 所在层级。
- prefab 路径或设计来源。
- 动态数据字段。
- 打开时机。
- 关闭或隐藏时机。

## Steps

1. 读取 `modules/ui-system.md`。
2. 读取当前项目 profile。
3. 找到项目 UIManager 和现有 UI 注册方式。
4. 如果 UI 来源是蓝湖或设计稿,先执行 `recipes/ui/build-unity-ui-from-lanhu.md` 生成 prefab 和脚本外壳。
5. 新增 prefab 或复用现有 prefab。
6. 注册 UI 逻辑名。
7. 新增 UI 脚本,只处理数据刷新和事件。
8. 通过 UIManager 打开。
9. 确认关闭时解绑事件。
10. 做可观察验证。

## Checklist

- 不直接实例化 runtime UI。
- 不给普通 UI 额外加 Canvas。
- 动态文案走多语言参数。
- 资源路径走注册表或项目既有入口。
