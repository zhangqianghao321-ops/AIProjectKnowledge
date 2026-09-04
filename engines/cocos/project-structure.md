# Cocos Project Structure

## chips Structure

```text
tools/
├── config/
├── jsonOut/
└── tools/

assets/Scripts/
├── Framework/
├── Module/
├── Platform/
├── Common/
├── View/
└── Data/
```

## Rules

- `Data/` 中自动生成文件不要手动编辑。
- Prefab 和配置定义通过工具生成。
- Excel 配置源放在 `tools/config/`。
- Excel 导出工具放在 `tools/tools/`。
- 导出的运行时 JSON 放在 `assets/resources/config/`。
- UI 打开关闭通过 `UIManager`。
- 事件通信通过 `EventCenter`。
- 本地数据通过 `StorageManager`。
- Android 平台交互通过 `NativeApi` 和接收回调管理器。

## Verification

- 新增模块有明确目录。
- 新增 UI 有 prefab 定义或注册。
- 新增配置有 Excel 源或项目 profile 明确说明为手写 JSON。
- 事件监听有解绑。
- 编辑器预览有平台 fallback。
