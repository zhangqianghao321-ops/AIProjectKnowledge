# Proposal: Unity Bootstrap / Session / Config Responsibility Split

Status: proposed
Evidence project: `/Users/zhangqiang/Desktop/work/MarbleSortBalls`
Validated: 2026-07-22

## Problem

Existing guidance names `ConfigRegistry`, localization, Session, Native, and bootstrap modules but does not fully define responsibility boundaries. A Registry can accidentally register keys, load resources, and parse JSON; Native bridge readiness can be confused with the later `enterGame` notification; generic Storage/Data steps can exist without actually owning those operations.

## Proposed Rule

Default Unity foundation structure:

```text
ConfigKeys -> fixed logical names and paths
ConfigLoader -> load, parse, validate, fail with config/path context
ClientConfig -> read-only loaded typed data
ConfigCatalog -> optional pure metadata registry only when dynamic extension is required

NativeApi / ReceiveEventManager -> raw platform bridge
SessionProvider -> obtain Native/Editor/fallback raw context
SessionManager -> validate/normalize, set save namespace, initialize language/country
Language -> numeric-id runtime lookup when the project table uses numeric IDs
CountryContext -> normalized read-only current country
```

Recommended startup flow:

```text
Environment
-> NativeBridge ready
-> Config load
-> Session provider/context
-> Save namespace
-> Language/Country context
-> scene-owned user/game data
-> Game
-> UI
-> first rendered frame
-> enterGame
```

Required steps stop the remaining bootstrap pipeline on failure. Native Session failure uses one complete fallback context rather than partially initialized fields.

## Namespace Migration Guidance

When an existing Unity project moves from a fixed `default` namespace to a Native user id:

- migrate only when the previously active namespace is `default`;
- check the target namespace first;
- copy only compatible gameplay/preferences when the target has no data;
- do not copy Native-authoritative language/country;
- validate with temporary user ids before device rollout.

## Evidence

MarbleSortBalls passed:

- deterministic Excel -> JSON export and `--check`;
- Unity MCP refresh/compile with no Error/Exception;
- API smoke for four configs, numeric language lookup, country normalization, fallback language, and safe migration;
- Play smoke with all seven steps Completed, core managers, `PathFollower=23`, HUD, and missing scripts `0`;
- Play exit with clean Console and non-dirty scene.

## Impact

If approved, update:

- `modules/config-system.md`;
- `modules/session-system.md`;
- `modules/native-bridge.md`;
- Unity project structure/new-project-loop guidance;
- relevant Unity common-foundation skill/package instructions.

## Compatibility

This does not require every project to use numeric language IDs. Numeric IDs are a project/table contract; semantic string keys remain valid when documented. The universal rule is to separate serialized config DTOs from the runtime language query service.
