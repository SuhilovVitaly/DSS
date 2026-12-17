---
epic: EP-maintenance
story: EP-maintenance-US-0046-longley
ticket: EP-maintenance-US-0046-TK-0004-comic
title: "Нарисовать журнал без персонажей и обмен репликами в одном окне"
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0046-TK-0003-text]
files_touched: 5
serves: [AC-4]
created: 2026-12-15T11:04:35.845Z
revision: 1
---

# Нарисовать журнал без персонажей и обмен репликами в одном окне

## Why
[Пять окон до боя у червоточины](../EP-maintenance-US-0046-longley.md), AC-4. Вступление [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md) меняется по поручению владельца.

## Decisions
Пять подтверждений от журнала до приказа поднять крыло.

## Assumptions
Дату брать из записи. Время игры не изменять.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/ComicPanel.cs` | Нарисовать журнал без персонажей и обмен репликами в одном окне |
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/DialogueScreen.cs` | Нарисовать журнал без персонажей и обмен репликами в одном окне |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/ComicDialogueTests.cs` | Проверить результат |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0005Tk0004Tests.cs` | Проверить результат |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/ChapterReviewTests.cs` | Проверить результат |

## Public API after the change
Композиция log и необязательный listenerTextKey для duo. Сохранить команды enter и launch.

## Implementation steps
Нарисовать журнал без персонажей и обмен репликами в одном окне. Проверить на пакете AuroraV2.

## Out of scope
Изменения боевого баланса и календаря.

## Invariants
Единственный переход на другую сторону и один запуск боя.

## Tests
DeepSpaceSaga.Client.Tests, фокус на Comic, Dialogue и EP-0053. Лимит дерева 300000 мс.

## Definition of Done
Покрыт AC-4. Результат отмечен в Board.

## Self-containment check
Связанные материалы и зависимости указаны выше.

## Результат

[Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/longley-opening/1797332622017/Validation.md) · Прошли 76 тестов Engine, 46 Client, 2 Contracts и 8 DialogueEditor. В браузере проверены сохранение второй реплики и завершение сцены. Игровое окно не запускалось. Приёмка владельцем открыта.
