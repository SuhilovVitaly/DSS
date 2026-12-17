---
epic: EP-0055-navigation-commands
story: EP-0055-US-0014-dock
ticket: EP-0055-US-0014-TK-0007-hostile-port
title: "Проверять запрет базы ИИ до выбора причины отказа диалога"
stage: implemented
layer: engine
test_project: DeepSpaceSaga.Engine.Tests
depends_on: [EP-0055-US-0014-TK-0002-execute-autodock]
files_touched: 2
serves: [AC-2]
approval: workflow
---

# Проверять запрет базы ИИ до выбора причины отказа диалога

## Why

Исправление по результатам [истории](../EP-0055-US-0014-dock.md) и [тикета](../../EP-0055-US-0014-dock/EP-0055-US-0014-TK-0002-execute-autodock/EP-0055-US-0014-TK-0002-execute-autodock.md). Release b2904b121, 20/20 в истории, регрессия 4/5. RawDockAndDialogueCannotBypassAiGate выдавал dialogue_start_not_allowed вместо station_access_denied при восстановлении чужого диалога с эффектом Dock. Причина в порядке проверок ValidateDialogueDock. D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/c18251b060/DeepSpaceSaga.Motion.Tests0.trx, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/c18251b060/DeepSpaceSaga.Engine.Tests0.trx, D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/c18251b060/DeepSpaceSaga.Client.Tests0.trx и D:/DeepSpaceSaga/artifacts/validation/ep-0055/20261217-impl-3a0fdc754/062c7d82c5/DeepSpaceSaga.Engine.Tests0.trx.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | Расширение при исполнении | Проверять запрет базы ИИ до выбора причины отказа диалога |
| `tests/DeepSpaceSaga.Engine.Tests/AuthoritativeHostileAccessTests.cs` | Расширение при исполнении | Проверять запрет базы ИИ до выбора причины отказа диалога |

## Implementation steps

1. Проверять запрет базы ИИ до выбора причины отказа диалога.
2. Повторить набор истории после публикации, сверить с AC-2.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0014-TK-0002-execute-autodock и полной выборкой истории. Осмотр в игре остаётся оператору.

## Исполнение

Единая причина запрета для прямого запроса и эффекта Dock в диалоге. Ограничение на тип диалога сохранено и проверено отсутствие списания и стыковки в регрессионном сценарии.

Release DeepSpaceSaga.Engine.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0014. Игра — оператор.

Регрессия в наборе истории на 33ca26a6635b2f3859eaac0a054f143cdddb4f8a — PASS. См. [реестр](../../Tickets.md).
