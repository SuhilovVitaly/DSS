---
epic: EP-maintenance
story: EP-maintenance-US-0056-aurora-docking
ticket: EP-maintenance-US-0056-TK-0004-autodock
title: Автодок «Авроры» после ручной стыковки
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0056-TK-0003-hints]
serves: [AC4]
files_touched: 3
revision: 1
---

# Автодок «Авроры» после ручной стыковки

## Why
[История](../EP-maintenance-US-0056-aurora-docking.md), AC4. Только после первой успешной стыковки. Обычный запрос и решение игрока, отказ без повторов.

## Code context
- `src/DeepSpaceSaga.Engine/Scenario/ScenarioContext.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDock.cs`

## Decisions
Использовать штатные команды, диалоги и состояние главы. Только после первой успешной стыковки. Обычный запрос и решение игрока, отказ без повторов.

## Implementation steps
Автодок «Авроры» после ручной стыковки. Проверить сценарий после загрузки.

## Out of scope
Другие станции и сюжетные линии.

## Invariants
Подтверждение стыковки остаётся за игроком.

## Tests
Целевые тесты Авроры без запуска игры, лимит 300000 мс.

## Definition of Done
AC4 подтверждён проверками.

## Результат

Выполнено. [Проверки](D:/DeepSpaceSaga/artifacts/validation/aurora-docking/1797340922851/Validation.md) охватывают 92 теста движка, 129 тестов клиента и 7 тестов редактора. Нативное окно игры не запускалось.
