---
name: level-gated-cashout
description: Implement or audit the reusable level-gated cashout mode for Unity projects when the user says “使用这种提现模式”, including cash balance, configurable level eligibility, reduction prompts, Native transaction callbacks, withdrawal UI, and Lanhu-first visual replacement.
---

# Level-Gated CashOut

Use this skill only when the user explicitly provides this path or invokes `$level-gated-cashout`. It is intentionally stored in `AIProjectKnowledge`, not installed globally.

## Required Reading

1. Read the target project's `AGENTS.md` or `CLAUDE.md` and preserve its project-specific facts.
2. Read [`../../modules/level-gated-cashout.md`](../../modules/level-gated-cashout.md) completely. It is the canonical business truth source.
3. Read [`../../modules/level-progression.md`](../../modules/level-progression.md) completely to obtain the canonical main-level/sub-level contract consumed by CashOut.
4. For Unity implementation, read [`../../recipes/monetization/integrate-level-gated-cashout.md`](../../recipes/monetization/integrate-level-gated-cashout.md) completely.
5. Read [`references/source-evidence.md`](references/source-evidence.md) only when tracing why a rule exists or comparing against MarbleSortBalls.
6. Read [`references/fallback-ui-assets.md`](references/fallback-ui-assets.md) when no final Lanhu design is available or when mapping temporary assets.
7. Read [`references/acceptance-checklist.md`](references/acceptance-checklist.md) before verification and delivery.

Do not treat this Skill as permission to modify unrelated reward, advertising, gameplay, platform account, certificate, or release configuration.

## Scope

Deliver the minimum complete withdrawal foundation:

```text
user-scoped USD cash balance
+ country/currency presentation
+ configurable main-level eligibility and reductions
+ accumulated unpaid qualifications
+ HUD and withdrawal popups
+ canReceive readiness notification
+ showWithdraw/showWithdrawCallBack/ackWithdrawCallBack
+ idempotent local transaction commit
```

Exclude reward amount algorithms, win reward curves, rewarded-ad multipliers, standard analytics events, and project-specific full-framework copying unless separately requested.

## Project Mapping First

Before writing code, inspect and map the target project's existing equivalents for:

```text
Progression adapter
Config loader/source/export
Session and user namespace
Save facade
Cash balance and currency formatting
UI manager/layers/registry
Resource loader
Native facade and receiver
Initialization pipeline
```

Reuse equivalent modules. Never create a second UI manager, save layer, Native receiver, currency service, or reward foundation merely to match MarbleSortBalls names.

## Stable Product Defaults

- All levels and reduction nodes come from configuration.
- Default configuration is in [`assets/config/withdrawal-config.example.json`](assets/config/withdrawal-config.example.json).
- Eligibility means reaching a main level, not completing it.
- Catch up every reached qualification after skips or migration.
- Qualification count and successful transaction count are separate.
- One unique transaction consumes one oldest qualification and clears the entire canonical USD balance.
- Internal balance is USD; display and `showWithdraw.money` use configured local currency.
- The top withdrawal entry remains clickable; the red dot indicates reached unpaid eligibility.
- There are no `withdrawFail`, `withdrawCancel`, or Native page-close callbacks.
- Do not add standard cashout analytics events.

## Native Boundary

After Config, Session, user data, and the Native receiver are ready, send parameterless `canReceive` once per App process when the first interactive main UI finishes initialization.

Use the logical contract exactly:

```text
showWithdraw(localMoney, currentMainLevel, oldestUnpaidTarget, nextTarget)
showWithdrawCallBack({ transactionId, amount? })
ackWithdrawCallBack(transactionId)
```

Persist a valid new transaction and the zeroed balance before publishing state or sending ACK. Duplicate IDs only resend ACK. Invalid IDs, uninitialized services, and failed saves do not ACK. Use short click debounce only; do not wait indefinitely for a callback that Android does not send on cancel.

## UI And Lanhu

Visual priority is strict:

1. The current task's designer-provided Lanhu design/export.
2. Other current designer-approved assets in the target project.
3. This Skill's `assets/temporary-ui/` files as temporary placeholders.

When Lanhu exists, rebuild layout, typography, spacing, sprites, and animation to match it while preserving business fields, button meaning, state transitions, persistence, and Native contract. When Lanhu does not exist, copy only the required temporary asset groups, document every copied file, and mark them for replacement.

Do not copy Unity `.meta` files, project Prefabs, namespaces, or source code from MarbleSortBalls into another project. The bundled PNGs are visual placeholders and layout references, not a transferable framework.

## Execution

1. Produce the project mapping and identify actual gaps.
2. Implement configuration, state, storage, currency, progression adapter, Native boundary, and UI through project-owned entry points.
3. Preserve unrelated user changes and follow target-project Unity tooling rules.
4. Verify logic, persistence, UI lifecycle, Native packing, callback idempotency, and visual output.
5. State explicitly whether Android real-device withdrawal and ACK were verified or remain deferred.

## Output

```text
ProjectMapping:
Configuration:
StorageKeys:
ProgressionAdapter:
CashAndCurrency:
WithdrawalStateMachine:
NativeContract:
UIAndAssets:
Validation:
DeferredExternalChecks:
```
