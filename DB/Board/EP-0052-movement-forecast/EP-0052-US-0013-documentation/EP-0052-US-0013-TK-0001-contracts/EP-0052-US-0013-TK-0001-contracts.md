---
epic: EP-0052-movement-forecast
story: EP-0052-US-0013-documentation
ticket: EP-0052-US-0013-TK-0001-contracts
title: "Синхронизировать правила и доказательства поставки"
stage: implemented
layer: tooling
depends_on: [EP-0052-US-0001-enemy-reach, EP-0052-US-0002-target-opportunity, EP-0052-US-0003-rear-exposure, EP-0052-US-0004-second-turn, EP-0052-US-0005-salvo-outcomes, EP-0052-US-0006-defense-comparison, EP-0052-US-0007-aimed-shot, EP-0052-US-0008-target-tracking, EP-0052-US-0009-drone-recovery, EP-0052-US-0010-rear-outcomes, EP-0052-US-0012-battle-tempo]
files_touched: 79
serves: [AC1, AC2, AC3, AC4, AC5, AC6]
created: 2026-12-12T20:25:01Z
revision: 1
---

# Синхронизировать правила и доказательства поставки

## Why

Как оператор, я нахожу текущие правила и проверяю их на опубликованной версии. Для каждого результата вижу способ воспроизведения и ограничения.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0013-documentation.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| DB/Documentation/01-Requirements/EngineRequirements.md | стр. 1 · # Требования к движку и игровым контрактам | Синхронизировать правила и доказательства поставки |
| DB/Documentation/02-FirstRelease/Screens/TacticalBattle.md | стр. 1 · # Экран тактического боя | Синхронизировать правила и доказательства поставки |
| DB/Documentation/04-Engineering/TacticalBattle.md | стр. 1 · # Тактический бой носителей | Синхронизировать правила и доказательства поставки |
| DB/Board/README.md | стр. 1 · # Board: реестр эпиков | Синхронизировать правила и доказательства поставки |
| DB/Board/EP-0052-movement-forecast/Tickets.md | стр. 1 · # EP-0052 · Исполнение | Синхронизировать правила и доказательства поставки |
| DB/Documentation/02-FirstRelease/Screens/BattleResults.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Documentation/04-Engineering/SaveFormat.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Documentation/06-Tooling/GraphifyRebuild.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Documentation/README.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0015-tactical-carrier-battle/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0017-pilot-initiative/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0019-tactical-battle-ui-redesign/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0020-tactical-battle-mechanics/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0023-pilot-card-commands/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0024-battle-field-redesign/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0029-unified-carrier-and-torpedoes/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0042-postbattle-results-and-loot/Documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0001-enemy-reach/EP-0052-US-0001-enemy-reach.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0002-target-opportunity/EP-0052-US-0002-target-opportunity.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0003-rear-exposure/EP-0052-US-0003-rear-exposure.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0004-second-turn/EP-0052-US-0004-second-turn.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-salvo-outcomes.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0006-defense-comparison/EP-0052-US-0006-defense-comparison.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0007-aimed-shot/EP-0052-US-0007-aimed-shot.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0008-target-tracking/EP-0052-US-0008-target-tracking.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0009-drone-recovery/EP-0052-US-0009-drone-recovery.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0010-rear-outcomes/EP-0052-US-0010-rear-outcomes.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0012-battle-tempo/EP-0052-US-0012-battle-tempo.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0013-documentation/EP-0052-US-0013-documentation.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0001-enemy-reach/EP-0052-US-0001-TK-0001-reach/EP-0052-US-0001-TK-0001-reach.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0002-target-opportunity/EP-0052-US-0002-TK-0001-opportunity/EP-0052-US-0002-TK-0001-opportunity.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0003-rear-exposure/EP-0052-US-0003-TK-0001-rear/EP-0052-US-0003-TK-0001-rear.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0003-rear-exposure/EP-0052-US-0003-TK-0002-partial-absorption/EP-0052-US-0003-TK-0002-partial-absorption.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0004-second-turn/EP-0052-US-0004-TK-0001-second/EP-0052-US-0004-TK-0001-second.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0004-second-turn/EP-0052-US-0004-TK-0002-seed-speed/EP-0052-US-0004-TK-0002-seed-speed.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0001-salvo-kernel/EP-0052-US-0005-TK-0001-salvo-kernel.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0002-forecast-rules/EP-0052-US-0005-TK-0002-forecast-rules.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0003-forecast-content/EP-0052-US-0005-TK-0003-forecast-content.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0004-load-modifiers/EP-0052-US-0005-TK-0004-load-modifiers.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0005-outcome-card/EP-0052-US-0005-TK-0005-outcome-card.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0006-catalog-reference/EP-0052-US-0005-TK-0006-catalog-reference.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0007-pilot-reference/EP-0052-US-0005-TK-0007-pilot-reference.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0008-three-targets/EP-0052-US-0005-TK-0008-three-targets.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0009-playback-visibility/EP-0052-US-0005-TK-0009-playback-visibility.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0010-visible-launch-count/EP-0052-US-0005-TK-0010-visible-launch-count.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0011-scene-contract/EP-0052-US-0005-TK-0011-scene-contract.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0006-defense-comparison/EP-0052-US-0006-TK-0001-decoy-alternatives/EP-0052-US-0006-TK-0001-decoy-alternatives.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0006-defense-comparison/EP-0052-US-0006-TK-0002-incoming-values/EP-0052-US-0006-TK-0002-incoming-values.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0006-defense-comparison/EP-0052-US-0006-TK-0003-compare-defense/EP-0052-US-0006-TK-0003-compare-defense.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0001-aim-contract/EP-0052-US-0007-TK-0001-aim-contract.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0002-aim-math/EP-0052-US-0007-TK-0002-aim-math.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0003-execute-aim/EP-0052-US-0007-TK-0003-execute-aim.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0004-aim-preview/EP-0052-US-0007-TK-0004-aim-preview.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0007-aimed-shot/EP-0052-US-0007-TK-0005-aim-controls/EP-0052-US-0007-TK-0005-aim-controls.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0001-track-contract/EP-0052-US-0008-TK-0001-track-contract.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0002-track-lifecycle/EP-0052-US-0008-TK-0002-track-lifecycle.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0003-track-card/EP-0052-US-0008-TK-0003-track-card.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0004-track-replay/EP-0052-US-0008-TK-0004-track-replay.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0005-session-victory/EP-0052-US-0008-TK-0005-session-victory.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0006-replay-fixture/EP-0052-US-0008-TK-0006-replay-fixture.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0007-tracking-preview/EP-0052-US-0008-TK-0007-tracking-preview.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0001-return-contract/EP-0052-US-0009-TK-0001-return-contract.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0002-land-wing/EP-0052-US-0009-TK-0002-land-wing.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0003-return-orders/EP-0052-US-0009-TK-0003-return-orders.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0004-return-control/EP-0052-US-0009-TK-0004-return-control.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0005-on-board/EP-0052-US-0009-TK-0005-on-board.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0006-landing-impact/EP-0052-US-0009-TK-0006-landing-impact.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0009-drone-recovery/EP-0052-US-0009-TK-0007-explicit-landing-target/EP-0052-US-0009-TK-0007-explicit-landing-target.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0010-rear-outcomes/EP-0052-US-0010-TK-0001-rear-distribution/EP-0052-US-0010-TK-0001-rear-distribution.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0010-rear-outcomes/EP-0052-US-0010-TK-0002-resolve-rear/EP-0052-US-0010-TK-0002-resolve-rear.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0010-rear-outcomes/EP-0052-US-0010-TK-0003-rear-display/EP-0052-US-0010-TK-0003-rear-display.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0010-rear-outcomes/EP-0052-US-0010-TK-0004-rear-regression/EP-0052-US-0010-TK-0004-rear-regression.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0010-rear-outcomes/EP-0052-US-0010-TK-0005-rear-config-oracle/EP-0052-US-0010-TK-0005-rear-config-oracle.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0010-rear-outcomes/EP-0052-US-0010-TK-0006-rear-forecast-oracle/EP-0052-US-0010-TK-0006-rear-forecast-oracle.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0012-battle-tempo/EP-0052-US-0012-TK-0001-tempo-labels/EP-0052-US-0012-TK-0001-tempo-labels.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0012-battle-tempo/EP-0052-US-0012-TK-0002-approach-state/EP-0052-US-0012-TK-0002-approach-state.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0012-battle-tempo/EP-0052-US-0012-TK-0003-approach-input/EP-0052-US-0012-TK-0003-approach-input.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |
| DB/Board/EP-0052-movement-forecast/EP-0052-US-0012-battle-tempo/EP-0052-US-0012-TK-0004-approach-parity/EP-0052-US-0012-TK-0004-approach-parity.md | стр. 1 | Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений |

Расширение по §3. Сверка изменённых контрактов, исторических ссылок, карт и статусов по §6, без изменения исходных решений.

## Public API after the change

Синхронизировать правила и доказательства поставки. Внешние изменения ограничены перечисленными контрактами.

## Implementation steps

- Сопоставить итоговый diff со всеми описаниями в репозитории.
- Сверить требования, экран, механику, архитектуру, конфигурацию, сохранения и сценарии.
- Проверить README, Board, сведения рядом с кодом, тестами, утилитами и ресурсами.
- Сохранить исторические замеры отдельно от действующих контрактов.
- Свести статусы, критерии, SHA, тесты и ограничения в единый реестр.
- Проверить ссылки, IDs, количество карточек и перестроить Graphify.

## Out of scope

Не менять тактику ИИ, каталог базового урона и формат активной сессии.

## Invariants

EngineRequirements.md § Тактический бой. Расчёт по открытым данным, без изменения RNG просмотром. Повтор команды не повторяет последствия.

## Tests

Markdown, ссылки, Graphify, diff. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.

## Исполнение

Синхронизированы требования, расчёты и команды, оба вида карточек, результаты и Save22. [Инвентаризация и план](../../Tickets.md). Проверены файлы и локальные связи, 12 историй, 50 тикетов. Graphify перестроен по рабочим источникам, 38 987 узлов и 96 887 рёбер. Проверены 2 837 входов, 25 семантических источников и 18 выходов. Сборка и формат C# неприменимы к Markdown. Проверка опубликованной US-0013 — NOT RUN до push.

Проверка опубликованной истории PASS · fc8a952a6 · [реестр](../../Tickets.md).
