---
name: level-gated-cashout
description: Implement or audit the reusable level-gated cashout mode for Unity projects when the user says “使用这种提现模式”, including cash balance, configurable level eligibility, reduction prompts, Native transaction callbacks, withdrawal UI, and Lanhu-first visual replacement.
---

# Level-Gated CashOut

Use this skill only when the user explicitly provides this path or invokes `$level-gated-cashout`. It is intentionally stored in `AIProjectKnowledge`, not installed globally.

## Reading And Task Scope

Follow [execution rules](../../shared/workflow.md) for authorization, partial blockers, and verification scope. Read the target project's AGENTS/CLAUDE and applicable profile once.

- Full integration: read the canonical [cashout contract](../../modules/level-gated-cashout.md), [progression contract](../../modules/level-progression.md), and [implementation recipe](../../recipes/monetization/integrate-level-gated-cashout.md).
- Incremental changes or audits: read the affected contract sections and their dependencies. An audit does not authorize implementation, and a small change does not require delivering the full foundation again.
- Read [source evidence](references/source-evidence.md) only for provenance or comparison with MarbleSortBalls.
- Read [fallback assets](references/fallback-ui-assets.md) when temporary assets are needed.
- Select relevant verification from the single [acceptance checklist](references/acceptance-checklist.md).

The cashout module owns product defaults, scope exclusions, Native contracts, and transaction semantics. Do not maintain another copy here. This skill does not authorize unrelated reward, advertising, gameplay, account, certificate, or release changes.

## Project Mapping First

For full integration, map the following project equivalents before coding. For incremental work, inspect affected entries and dependencies:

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

## Contract And Configuration

Use the [canonical cashout module](../../modules/level-gated-cashout.md) for eligibility, balance, currency, Native readiness, callback and ACK rules. [Example configuration](assets/config/withdrawal-config.example.json) is an implementation aid; use the target project's configuration source and export pipeline.

## UI And Lanhu

Visual priority is strict:

1. The current task's designer-provided Lanhu design/export.
2. Other current designer-approved assets in the target project.
3. This Skill's `assets/temporary-ui/` files as temporary placeholders.

When Lanhu exists, rebuild layout, typography, spacing, sprites, and animation to match it while preserving business fields, button meaning, state transitions, persistence, and Native contract. When Lanhu does not exist, copy only the required temporary asset groups, document every copied file, and mark them for replacement.

Do not copy Unity `.meta` files, project Prefabs, namespaces, or source code from MarbleSortBalls into another project. The bundled PNGs are visual placeholders and layout references, not a transferable framework.

## Execution

For an audit, inspect and report gaps without implementing changes. For implementation, select the affected steps below:

1. Produce the project mapping and identify actual gaps.
2. Implement configuration, state, storage, currency, progression adapter, Native boundary, and UI through project-owned entry points.
3. Preserve unrelated user changes and follow target-project Unity tooling rules.
4. Use the acceptance checklist for affected behavior; reuse valid evidence under the execution rules. Full integration uses the full applicable baseline.
5. State explicitly whether Android real-device withdrawal and ACK were verified or remain deferred.

## Output

For full integration, the following fields are useful. For a focused change or audit, report only relevant results, evidence and remaining gaps.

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
