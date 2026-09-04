# Issue: Android Build

## General Checks

- 引擎版本是否正确。
- 构建配置是否存在。
- Android 原生项目路径是否正确。
- 资源是否复制到目标目录。
- Native bridge 类名和包名是否匹配。
- 真机和编辑器 fallback 是否分开。

## Cocos chips

`chips` 使用 `./cocos_build.sh` 构建 Android 并复制到原生项目。

## Unity

Unity 项目优先使用项目内构建脚本和 Unity Editor 验证。`.csproj` / `.sln` 不手动编辑。

### Vulkan 启动后内容不显示

已验证案例：MarbleSortBalls 使用 Unity `2022.3.62f3` + URP，在 Pixel 2 XL（Android 11 / Adreno）启用 `Auto Graphics API` 且设备进入 Vulkan 路径时，应用启动后内容不显示；关闭自动选择、移除 Vulkan、仅保留 OpenGLES3 后真机恢复。

诊断顺序：

1. 确认 Player Settings 中 Android Graphics APIs 的实际顺序和 `Auto Graphics API` 状态。
2. 不要仅凭高分辨率或高 dpi 判断为 UI 适配问题；先构建仅 OpenGLES3 的 A/B 包。
3. 若 OpenGLES3 包恢复，按 Vulkan 驱动、URP Shader/材质、后处理、RenderTexture 和 Native Surface 链路继续定位。
4. 在代表性 Adreno 设备完成 A/B 前，不要把 Vulkan 或自动 Graphics API 恢复为该项目的发布基线。

该案例是诊断参考，不代表所有 Unity/URP 项目都应全局禁用 Vulkan；最终 Graphics API 基线由各项目 profile 和真机矩阵决定。
