# Issue: Cocos 试玩在 MRAID/Unity Ads Tester 首场景前黑屏

## Scope

适用于 Cocos Creator 3.8.x 的 web-mobile 试玩包，尤其是经过 playable adapter 打成单 HTML、在 Unity Ads Tester 或其他 MRAID WebView 中运行的产物。

已验证项目：

- `jam_playable`：不需要运行时 3D 物理，关闭 Bullet 后恢复。
- `MarbleSortBalls_playable`：弹珠下落和碰撞依赖 3D 物理，切换为 Cannon 后保留物理并规避 Bullet WASM。

## Symptoms

- 本地 Cocos 预览、PC Chrome 或手机浏览器可以运行。
- 同一个 HTML 上传 OSS 后，在 Unity Ads Tester 中完全不能加载，表现为黑屏或只有 Tester 壳层。
- 错误发生在第一个场景加载之前，场景脚本中的 `onLoad()` 和普通游戏内弹窗可能完全没有机会执行。
- Cocos 运行时可能停在 `cc.director.getScene() === null`。

## Root Cause

Cocos Creator 空项目默认可能启用 `physics-ammo`。该后端会加载 Bullet WASM。试玩 adapter 会把资源压缩/内嵌到单 HTML，并在运行时通过 adapter 的资源映射提供文件；Unity/MRAID WebView 下页面地址可能是 `blob:` URL。

Bullet WASM 初始化使用页面 URL 作为相对 URL 基准时，在 `blob:` 环境可能抛出 `TypeError: Invalid URL`。随后会出现 Bullet 导出函数缺失（例如 `...Broadphase_new is not a function`），Cocos `PhysicsSystem` 初始化异常，首场景无法进入，最终只看到黑屏。

本地 `http://localhost/` 或普通文件服务器的 URL 基准合法，因此本地验证不能排除该问题。

## Diagnosis

按以下顺序定位：

1. **同容器对照**：将一个已知可运行的试玩项目上传同一 OSS，并在同一 Unity Ads Tester 中测试。对照项目可运行时，优先检查当前产物的引擎模块和 adapter 资源链路。
2. **历史产物对照**：测试旧版本 HTML。如果旧版本也黑屏，说明不是最近玩法代码改动导致，应检查长期未在真实 MRAID 容器验证的引擎配置。
3. **本地浏览器对照**：本地 HTTP 服务运行正常只能说明普通 URL 环境正常，不能证明 MRAID `blob:` 环境正常。
4. **首场景前插桩**：临时把诊断脚本放在最终 HTML 的 `<head>`，位置必须早于 `adapter-main`、`System.import(cc)` 和首场景加载。诊断层应捕获：
   - `console.error` / `console.warn`
   - `window.error` / `unhandledrejection`
   - `HTMLCanvasElement.getContext()`
   - `mraid.getState()` / `mraid.isViewable()`
   - Cocos runtime、`director.getScene()`、`PhysicsSystem.instance`
5. 重点搜索 `bullet`、`ammo`、`wasm`、`Invalid URL`、`Broadphase`、`PhysicsSystem`。如果面板停在 Cocos runtime 之前且命中这些关键词，优先按物理后端处理，不要先修改玩法脚本。

## Fix Pattern

### Case A: 项目不需要运行时 3D 物理

在 `settings/v2/packages/engine.json` 中关闭物理模块，并从 `includeModules` 移除对应后端：

- `physics._value = false`
- `physics-ammo._value = false`
- `physics-2d._value = false`（项目不使用 2D 物理时）
- `physics-2d-box2d._value = false`
- 移除 `physics-ammo` 和不需要的 Box2D 模块

同时确认代码没有依赖 `PhysicsSystem`、`RigidBody`、`Collider` 等运行时物理 API。`jam_playable` 采用的就是此方案。

### Case B: 项目必须使用运行时 3D 物理

不要直接关闭 `physics`。将后端从 Bullet/Ammo 切换为不依赖 Bullet WASM 的 Cannon：

- `physics._value = true`
- `physics._option = "physics-cannon"`
- `physics-ammo._value = false`
- `physics-cannon._value = true`
- `includeModules` 使用 `physics-cannon`，不要同时打包 `physics-ammo`

Cannon 保留 `RigidBody`、`SphereCollider`、`MeshCollider` 等 Cocos 物理组件接口，但必须在目标玩法上重新验证刚体、碰撞回调、速度和重力参数。`MarbleSortBalls_playable` 采用此方案。

### 构建和发布要求

- 修改 `engine.json` 或 HTML 模板后必须重新执行完整 Cocos build + adapter + 渠道后处理。
- 不要使用 `--adapter-only` 复用旧 Cocos 产物，否则旧的物理后端仍可能被打包进去。
- 临时诊断脚本只用于定位，验证完成后从模板和最终产物移除，避免正式试玩显示信息框。

## Verification

- 测试同一份最终 Unity HTML，而不是只测 `build/web-mobile/index.html`。
- Unity Ads Tester 中首屏不再黑屏，并能进入首场景。
- 若项目需要物理：确认 `PhysicsSystem` 初始化成功、刚体创建成功、碰撞回调触发，且没有 Bullet/WASM/`Invalid URL` 错误。
- 若项目不需要物理：确认代码没有访问物理 API，且产物中不再包含 Ammo/Bullet 后端。
- 本地浏览器和 Unity Ads Tester 都完成一次启动验证。

## Scope Boundary

这不是“所有 Cocos 试玩都必须禁用物理”的规则，也不是 Android Vulkan 问题。是否关闭物理或切换 Cannon，取决于项目是否真实使用运行时物理；判断依据是引擎配置、代码引用和目标容器验证结果。

## Future Default

以后创建或迁移 Cocos 试玩工程时，按以下基线执行：

1. **没有运行时物理**：关闭 `physics`、`physics-ammo` 以及项目不需要的 2D 物理模块，并从 `includeModules` 移除；同时确认代码和场景没有物理组件引用。
2. **使用运行时物理**：根据玩法需要选择物理后端，并在目标试玩容器验证刚体、碰撞和性能。
3. **MRAID/Unity Ads Tester 默认禁用 `physics-ammo`**：`physics-ammo`/Bullet 是本问题中已经确认会在 `blob:` URL 环境触发初始化失败的后端。优先使用兼容的非 Bullet 后端（当前 Cocos 3.8.8 项目优先评估 `physics-cannon`）。
4. **例外**：只有在确实需要 Bullet 特有能力、且同一 MRAID/Unity Ads Tester 环境已经验证 Ammo WASM 可加载时，才允许重新启用 `physics-ammo`；不能仅凭本地浏览器运行正常放行。
