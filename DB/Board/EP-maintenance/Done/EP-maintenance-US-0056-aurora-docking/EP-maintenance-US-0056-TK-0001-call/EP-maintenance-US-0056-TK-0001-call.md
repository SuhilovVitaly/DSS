---
epic: EP-maintenance
story: EP-maintenance-US-0056-aurora-docking
ticket: EP-maintenance-US-0056-TK-0001-call
title: Первый вызов на 200 км и разрешение порта
stage: done
approval_kind: workflow
layer: content-data
depends_on: []
serves: [AC1]
files_touched: 10
revision: 1
---

# Первый вызов на 200 км и разрешение порта

## Why
[История](../EP-maintenance-US-0056-aurora-docking.md), AC1. Диспетчер W10, имя лейтенанта из анкеты, повтор инструкции, RU и EN.

## Code context
- `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/freeport.json`
- `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json`
- `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json`
- `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/ScenarioContent.json`
- `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json`
- `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs`
- `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs`
- `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs`
- `tools/DeepSpaceSaga.DialogueEditor/ScenePreview.cs`
- `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/arrival.json`

## Decisions
Использовать штатные команды, диалоги и состояние главы. Диспетчер W10, имя лейтенанта из анкеты, повтор инструкции, RU и EN.

## Implementation steps
Первый вызов на 200 км и разрешение порта. Проверить сценарий после загрузки.

## Out of scope
Другие станции и сюжетные линии.

## Invariants
Подтверждение стыковки остаётся за игроком.

## Tests
Целевые тесты Авроры без запуска игры, лимит 300000 мс.

## Definition of Done
AC1 подтверждён проверками.

## Результат

Выполнено. [Проверки](D:/DeepSpaceSaga/artifacts/validation/aurora-docking/1797340922851/Validation.md) охватывают 92 теста движка, 129 тестов клиента и 7 тестов редактора. Нативное окно игры не запускалось.
