---
epic: EP-maintenance
story: EP-maintenance-US-0056-aurora-docking
ticket: EP-maintenance-US-0056-TK-0002-pause
title: Пауза на границе и после манёвров
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0056-TK-0001-call]
serves: [AC2]
files_touched: 5
revision: 1
---

# Пауза на границе и после манёвров

## Why
[История](../EP-maintenance-US-0056-aurora-docking.md), AC2. Без пролёта на 100×. Восстановление разговора из сохранения. После подтверждения начинается контроль.

## Code context
- `src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOpening.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.EconomyTime.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs`

## Decisions
Использовать штатные команды, диалоги и состояние главы. Без пролёта на 100×. Восстановление разговора из сохранения. После подтверждения начинается контроль.

## Implementation steps
Пауза на границе и после манёвров. Проверить сценарий после загрузки.

## Out of scope
Другие станции и сюжетные линии.

## Invariants
Подтверждение стыковки остаётся за игроком.

## Tests
Целевые тесты Авроры без запуска игры, лимит 300000 мс.

## Definition of Done
AC2 подтверждён проверками.

## Результат

Выполнено. [Проверки](D:/DeepSpaceSaga/artifacts/validation/aurora-docking/1797340922851/Validation.md) охватывают 92 теста движка, 129 тестов клиента и 7 тестов редактора. Нативное окно игры не запускалось.
