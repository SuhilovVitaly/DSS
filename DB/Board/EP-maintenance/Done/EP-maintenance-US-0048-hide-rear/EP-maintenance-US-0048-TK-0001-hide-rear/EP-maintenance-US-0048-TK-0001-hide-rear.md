---
epic: EP-maintenance
story: EP-maintenance-US-0048-hide-rear
ticket: EP-maintenance-US-0048-TK-0001-hide-rear
title: Убрать заливку и контуры двух кормовых секторов
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0003-TK-0001-rear]
files_touched: 2
serves: [AC1]
created: 2026-12-15T11:18:03Z
revision: 1
---

# Убрать заливку и контуры двух кормовых секторов

## Why
[История](../EP-maintenance-US-0048-hide-rear.md), AC1. Убрать обе подсветки, добавленные в [EP-0052](../../../../EP-0052-movement-forecast/EP-0052-US-0003-rear-exposure/EP-0052-US-0003-TK-0001-rear/EP-0052-US-0003-TK-0001-rear.md).

## Decisions
Скрыть сектора для всех оформлений.

## Assumptions
Пунктир манёвра остаётся видимым.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Movement.cs` | Убрать отрисовку клиньев в DrawMovement |
| `tests/DeepSpaceSaga.Client.Tests/TacticalBattle/MapMovementTests.cs` | Сравнить растры при разных углах кормовых секторов |

## Public API after the change
Без изменений.

## Implementation steps
Удалить общую для оформлений отрисовку до прогноза второго хода. Проверить выбранный план при наличии противника.

## Out of scope
Изменения механики боя и карточки пилота.

## Invariants
Траектории, область движения и оценка угрозы сохраняются.

## Tests
DeepSpaceSaga.Client.Tests, MapMovementTests, RearExposureTests и EnemyReachTests с лимитом 300000 мс.

## Definition of Done
AC1 подтверждён тестом отрисовки и проверки прошли.

## Self-containment check
Указаны зависимости, оба пути и проверки.

## Результат

Выполнено. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/hide-rear/1797333503671/Validation.md) · 43 из 43 клиентских тестов прошли. Игровое окно не запускалось.
