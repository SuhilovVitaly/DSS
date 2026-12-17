---
epic: EP-maintenance
story: EP-maintenance-US-0056-aurora-docking
ticket: EP-maintenance-US-0056-TK-0005-checks
title: Проверка прохождения и описание стыковки
stage: done
approval_kind: workflow
layer: tests
depends_on: [EP-maintenance-US-0056-TK-0004-autodock]
serves: [AC5]
files_touched: 7
revision: 1
---

# Проверка прохождения и описание стыковки

## Why
[История](../EP-maintenance-US-0056-aurora-docking.md), AC5. Пройти маршрут, проверить отладочные переходы, сохранения и подсказки.

## Code context
- `DB/Documentation/02-FirstRelease/Screens/Dialog.md`
- `DB/Documentation/04-Engineering/ApproachRoutes.md`
- `DB/Documentation/04-Engineering/DemoCampaign.md`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterFlow.cs`
- `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0022ExportTests.cs`
- `tests/DeepSpaceSaga.Client.Tests/Aurora/AuroraDockHintTests.cs`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/AuroraDockTests.cs`

## Decisions
Использовать штатные команды, диалоги и состояние главы. Пройти маршрут, проверить отладочные переходы, сохранения и подсказки.

## Implementation steps
Проверка прохождения и описание стыковки. Проверить сценарий после загрузки.

## Out of scope
Другие станции и сюжетные линии.

## Invariants
Подтверждение стыковки остаётся за игроком.

## Tests
Целевые тесты Авроры без запуска игры, лимит 300000 мс.

## Definition of Done
AC5 подтверждён проверками.

## Результат

Выполнено. [Проверки](D:/DeepSpaceSaga/artifacts/validation/aurora-docking/1797340922851/Validation.md) охватывают 92 теста движка, 129 тестов клиента и 7 тестов редактора. Нативное окно игры не запускалось.
