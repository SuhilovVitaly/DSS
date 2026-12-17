---
epic: EP-maintenance
story: EP-maintenance-US-0050-dialogue-transition
ticket: EP-maintenance-US-0050-TK-0001-keep-overlay
title: Заменить окно диалога без показа карты между сценами
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0046-TK-0005-route]
files_touched: 2
serves: [AC1]
created: 2026-12-15T11:27:08.380Z
revision: 1
---

# Заменить окно диалога без показа карты между сценами

## Why
[История](../EP-maintenance-US-0050-dialogue-transition.md), AC1. В [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md) при выборе enter движок начинает ambush сразу. Клиент снимает окно passage и показывает карту до следующей проверки переходов.

## Decisions
Если следующая сюжетная сцена уже активна, заменить верхний экран за один переход.

## Assumptions
Смена экземпляра подтверждается данными сессии.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Обработать смену сцены в CloseDialogue |
| `tests/DeepSpaceSaga.Client.Tests/DialogueIntegrationTests.cs` | Проверить стек в окне без нативного вывода |

## Public API after the change
Без изменений.

## Implementation steps
Сохранить карту под диалогом и глубину окна при смене сцен. При завершении последней сцены закрыть диалог в обычном порядке.

## Out of scope
Изменения сценария и переход к бою.

## Invariants
Одна команда на ответ. Движок управляет паузой.

## Tests
DeepSpaceSaga.Client.Tests, DialogueIntegrationTests, DialogueScreenTests, ComicDialogueTests и ScreenStackTests. Лимит 300000 мс.

## Definition of Done
AC1 проверен на AuroraV2, git diff --check проходит.

## Self-containment check
Указаны зависимости и пути реализации и проверки.

## Результат

Выполнено. [Проверки перехода](D:/DeepSpaceSaga/artifacts/validation/dialogue-transition/1797334027175/Validation.md) · Дефект воспроизведён до правки. После правки прошли все 45 тестов клиента из выбранного набора. Нативное окно не запускалось.
