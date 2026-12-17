---
epic: EP-maintenance
story: EP-maintenance-US-0056-aurora-docking
ticket: EP-maintenance-US-0056-TK-0003-hints
title: Подсказки на карте и команды навигации
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0056-TK-0002-pause]
serves: [AC3]
files_touched: 6
revision: 1
---

# Подсказки на карте и команды навигации

## Why
[История](../EP-maintenance-US-0056-aurora-docking.md), AC3. Выбор станции, скорость, направление, Dock. Возобновление на 1×. Возврат в радиус по напоминанию.

## Code context
- `src/DeepSpaceSaga.Client/SnapshotBuffer.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/GameSession/Controls/CommandsPanel.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs`
- `src/DeepSpaceSaga.Contracts/DemoCampaign.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AuroraDock.cs`

## Decisions
Использовать штатные команды, диалоги и состояние главы. Выбор станции, скорость, направление, Dock. Возобновление на 1×. Возврат в радиус по напоминанию.

## Implementation steps
Подсказки на карте и команды навигации. Проверить сценарий после загрузки.

## Out of scope
Другие станции и сюжетные линии.

## Invariants
Подтверждение стыковки остаётся за игроком.

## Tests
Целевые тесты Авроры без запуска игры, лимит 300000 мс.

## Definition of Done
AC3 подтверждён проверками.

## Результат

Выполнено. [Проверки](D:/DeepSpaceSaga/artifacts/validation/aurora-docking/1797340922851/Validation.md) охватывают 92 теста движка, 129 тестов клиента и 7 тестов редактора. Нативное окно игры не запускалось.
