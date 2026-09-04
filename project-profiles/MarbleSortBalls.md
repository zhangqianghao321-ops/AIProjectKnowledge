---
status: active
engine: unity
project_path: /Users/zhangqiang/Desktop/work/MarbleSortBalls
last_updated: 2026-09-04
confidence: high
---

# MarbleSortBalls

## Purpose

Unity 休闲益智球分类项目。当前目标是在保留 conveyor、箱子、球分类、关卡加载和胜负闭环的前提下做局部迭代。CashOut、现金奖励、统一 UI、Lanhu 提现视觉和 Native 提现合同已经接入；Android 提现页与回调仍需新包真机验证。

## Engine

- Unity `2022.3.62f3`。
- 主场景:`Assets/MyAssets/Scene/Game.unity`。
- BuildSettings 当前只启用主场景。
- Android package:`com.NextLevelGames.MarbleSort`。
- Unity MCP package:`com.ivanmurzak.unity.mcp` `0.82.4`。
- MCP HTTP endpoint:`http://localhost:23723`。

## Important Paths

- Project rules:`AGENTS.md`。
- Pipeline docs:`docs/unity-new-project-loop-engineering.md`。
- Main gameplay scripts:`Assets/MyAssets/Scripts/`。
- Main scene:`Assets/MyAssets/Scene/Game.unity`。
- Level prefabs:`Assets/Resources/Levels/{level}.prefab`,当前 116 个。
- Common foundation scaffold:`Assets/Project Files/CommonFoundation/Runtime/`。
- Slimming plan/log:`docs/slimming-plan.md`,`docs/slimming-log.md`。
- Gameplay architecture:`docs/gameplay-architecture.md`。
- Adapter design:`docs/project-adapter.md`。
- MCP usage:`docs/unity-mcp-usage.md`。
- Android record:`docs/build-and-device-test.md`。
- CashOut current truth:`docs/withdrawal-level-requirements-2026-08-26.md`。
- Withdrawal UI evidence:`docs/withdrawal-popup-lanhu-2026-08-28.md`。

## Startup Flow

```text
GameLauncher.BootstrapBeforeSceneLoad
-> Environment
-> NativeBridge / ReceiveEventManager ready
-> ConfigLoader.LoadAll
   -> config/language/country/reward
   -> ClientConfig ready
-> SessionManager.Initialize
   -> NativeSessionProvider / EditorSessionProvider / RuntimeFallbackSessionProvider
   -> validate userId/language/country
   -> safe default namespace migration when target is empty
   -> ProjectPrefs user namespace
   -> Language.Initialize / CountryContext.Initialize
Game.unity loaded
-> GameLauncher initializes ProjectGameAdapter and UIManager
-> WithdrawalFlow restores level eligibility and transaction state
-> UIHome initializes -> NativeApi.canReceive once per app launch
-> first rendered frame -> NativeApi.EnterGame
-> GameManager.Awake
-> read ProjectPrefsKeys.Level
-> ResourceManager.Load(ResourceKeys.Level(level))
-> instantiate level and gameplay managers
-> StartPanel
-> GameManager.StartGame
-> gameplay
-> GameManager.CheckGameWin -> Win
-> ConveyorManager.CheckNoSpaceAvailable -> GameManager.Retry
-> GameManager.Next / Reload
```

## Core Modules

- `GameManager`:level load, start, win, next, reload, reset.
- `ConveyorManager`:conveyor flow and no-space retry source.
- `BallBoxSpawner`,`BallBox`,`Box`,`Ball`,`ConveyorHole`,`Tunnel`:core gameplay.
- `PathFollower`:core conveyor follower, migrated to `Assets/MyAssets/Scripts/PathFollower.cs` with original GUID preserved.
- `CoinsManager` and `CoinsAnimation`:current local coin/power-up/win feedback; keep until an explicitly approved replacement exists.
- `ProjectPrefs`:PlayerPrefs storage facade and legacy migration.
- `IProjectGameAdapter`,`ProjectGameAdapter`:current gameplay facade and accepted-state event boundary.
- `GameLauncher`:fail-fast Environment/NativeBridge/Config/Session before scene load, then Game/UI/EnterGame.
- `SessionManager` and providers:Native/Editor/fallback platform context, namespace-before-data, and safe first-user migration.
- `ConfigKeys`,`ConfigLoader`,`ClientConfig`:load and validate typed `config/language/country/reward` JSON generated from project Excel sources where available.
- `Language`,`CountryContext`:numeric-id language lookup and Native-driven read-only country context.
- `ResourceManager`:typed logical-name resource loading/cache; current mapping includes `Level:{n}` and Config assets.
- `NativeApi`,`ReceiveEventManager`:early bridge availability, `getCommonParm` Session request, unified callback receiver, and delayed `enterGame`.
- `UserCash`,`CurrencyService`,`WithdrawalFlow`,`CashOutService`:USD 余额、本地货币展示、大关资格、最早未提现目标和 Native 提现结算。
- `RewardFlow`,`AdManager`:现金奖励领取和正式 Native 广告 facade；不属于提现资格状态机。

## Special Rules

- Project `AGENTS.md` is the primary source for current facts; this profile records stable project differences.
- All Unity state-changing or validation operations must run through Unity MCP, including assets, scenes, prefabs, components, Play Mode, BuildTarget, PlayerSettings, export, and Unity build entry points. Do not invoke Unity batchmode or operate the Editor directly; Git, Gradle, adb, and ordinary file inspection remain separate tools.
- New storage uses `ProjectPrefs` over Unity `PlayerPrefs`; do not use ES3.
- Native receive GameObject/class name is `ReceiveEventManager`.
- Localization placeholders use `{0}`,`{1}`,`{2}`.
- Slimming must use reference scans, Unity refresh, Console checks, and Play Mode validation per batch.
- Use Homebrew Node 22 explicitly for Unity MCP CLI because `/usr/local/bin/node` is still Node 16. Keep `.mcp.json` (`.../mcp`), `.codex/config.toml` (base URL), and `UserSettings/AI-Game-Developer-Config.json` (base host with `streamableHttp`) on the same `localhost:23723` host/port.
- `unity-mcp-cli status` may falsely warn that Unity is not running while `23723` and direct tool calls are healthy; process-path casing and `ImportWorker` are supporting signals only, and direct HTTP tool results are authoritative.
- Android export and debug build do not require a connected device. Device absence blocks only install, launch, hardware gameplay checks, Native/device persistence, and logcat.
- Android Session uses Native `userId/language/country`; Editor/fallback remains `default/en/default`. When the active namespace is `default`, level/coins/sound/music copy to the first real user only when the target has no data. Language/country do not migrate.
- Excel source tables include `Tools/config/config.xlsx`, `language.xlsx`, `Reward_first.xlsx`, `Reward_second.xlsx`, `LevelGroupRule.xlsx`, `LevelProgression.xlsx` and `WithdrawalConfig.xlsx`; `./gen_config.sh --check` verifies committed runtime JSON.
- CashOut uses reached main-level eligibility. Default first target is 12, level 3/4 reductions are 8/6, and later targets add 10. Eligibility progress and unique successful transaction IDs are stored separately.
- Withdrawal Native contract is `canReceive` once after the first home UI initialization, four-argument `showWithdraw`, `showWithdrawCallBack` with a unique transaction ID, and save-before-`ackWithdrawCallBack`.
- Stage 19B historically used project `unity_build.sh`, IL2CPP ARMv7/ARM64, minSdk 26, targetSdk 35, and restored `StandaloneOSX` after syncing the common shell. Do not run its direct Unity batchmode path again; the next export must route all Unity operations through Unity MCP, while Gradle/adb may remain command-line steps.
- Android Graphics APIs 当前必须手动仅保留 `OpenGLES3`，并关闭 `Auto Graphics API`、移除/禁用 `Vulkan`。Pixel 2 XL（Android 11 / Adreno / 1440×2880 / 560dpi）在 Vulkan 路径出现内容不显示，切换为仅 OpenGLES3 后已真机验证恢复；未经 Pixel 2 XL 或同类 Android 11 Adreno 设备 A/B 验证不得恢复 Vulkan 或自动选择。

## Do Not

- Do not delete `Assets/MyAssets/Scripts/PathFollower.cs`.
- Do not delete QuickOutline runtime scripts/resources used by levels.
- Do not delete SensorToolkit core Sensors used by levels.
- Do not delete the entire Epic Toon FX package; `MagicNovaYellow` depends on whitelisted Magic materials/textures.
- Do not remove `CoinsManager`,`CoinsAnimation`,the current Canvas,or current coin UI before a validated replacement exists.
- Do not bypass `WithdrawalFlow`, `UserCash`, `CurrencyService`, `NativeApi` or `ReceiveEventManager` with a second CashOut chain.
- Do not treat Editor/Play Mode withdrawal mocks as Android real-page, callback or ACK validation.
- Do not manually edit or commit generated `*.csproj` or machine-local `UserSettings/`.

## Validation

- Unity MCP endpoint `23723` reachable.
- Editor idle after validation; `Game.unity` loaded and not dirty.
- Isolated Console Error and Exception arrays empty.
- 2026-07-20 Play smoke:core managers present,`PathFollower=23`,`Ball=270`,`Box=90`,`BallBox=30`,`ConveyorHole=23`,`missingScripts=0`.
- 2026-07-22 Foundation C API smoke:`loaded=True`,`ClientConfig ready=True`,`maxLevel=116`,`configs=4`,`reward=0`,`Language.GetText(2,7)=Level 7 complete`,`country=BR`,`migratedLevel=True`.
- 2026-07-22 Play smoke:Environment/NativeBridge/Config/Session/Game/UI/EnterGame all Completed; Session `default/editor/en/default`; `PathFollower=23`; HUD present; missing scripts `0`; Console Error/Exception empty; scene not dirty.
- Android desktop build passed:Unity export succeeded,35 MCP/editor assemblies were stripped,Gradle `:app:assembleDebug` succeeded,and both ARMv7/ARM64 IL2CPP libraries are present.
- Debug APK:`/Users/zhangqiang/Desktop/work/Android/unity_test_android/app/build/outputs/apk/debug/com.blockhex.slide.puzzle.game_100_0720_1234.apk`,226 MB,SHA-256 `bca7a5c40ee88b4225c7b97df857c9d790cb6e8e316cea8122bf723c31aa45f6`.
- Common shell APK package is `com.blockhex.slide.puzzle.game`;Unity PlayerSettings remains `com.NextLevelGames.MarbleSort`.Target delivery shell must unify this before release.
- 2026-07-22 记录中的完整 Android 业务链真机验证当时因 `adb devices -l` 为空而待完成；该历史状态不覆盖后续独立完成的图形 API 专项验证。
- 2026-08-20 Pixel 2 XL 真机图形兼容性验证通过：关闭 Android `Auto Graphics API`、移除 Vulkan、仅保留 OpenGLES3 后，原内容不显示问题消失。当前证据指向 Vulkan 驱动与 Unity `2022.3.62f3` + URP 渲染链兼容性，不指向分辨率或 dpi。
- 2026-09-01 CashOut 隔离验证：首次实际目标与最早未提现目标按 `6 -> 16 -> 26` 推进；Lower View 发送降档后目标；资格推进、红点、交易去重、余额清零和 ACK 的 Editor/Play Mode 路径通过。Android 真实提现页和回调仍 Deferred。

## Knowledge Sources

- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/AGENTS.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/gameplay-architecture.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/slimming-plan.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/slimming-log.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/project-adapter.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/init-flow.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/config-pipeline.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/resource-management.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/unity-mcp-usage.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/build-and-device-test.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/withdrawal-level-requirements-2026-08-26.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/withdrawal-popup-lanhu-2026-08-28.md`
- `/Users/zhangqiang/Desktop/work/MarbleSortBalls/docs/native-bridge.md`
