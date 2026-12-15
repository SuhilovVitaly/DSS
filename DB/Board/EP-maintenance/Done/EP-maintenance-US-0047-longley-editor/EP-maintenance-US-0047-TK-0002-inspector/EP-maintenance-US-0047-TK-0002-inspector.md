---
epic: EP-maintenance
story: EP-maintenance-US-0047-longley-editor
ticket: EP-maintenance-US-0047-TK-0002-inspector
title: "Редактировать журнал и вторую реплику в двух локалях"
stage: done
approval_kind: workflow
layer: tooling
depends_on: [EP-maintenance-US-0047-TK-0001-bindings]
files_touched: 4
serves: [AC-2]
created: 2026-12-15T11:04:35.845Z
revision: 1
---

# Редактировать журнал и вторую реплику в двух локалях

## Why
[Редактирование и продолжение вступления «Лонгли»](../EP-maintenance-US-0047-longley-editor.md), AC-2. Вступление [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md) меняется по поручению владельца.

## Decisions
Пять подтверждений от журнала до приказа поднять крыло.

## Assumptions
Дату брать из записи. Время игры не изменять.

## Code context
| Файл | Изменение |
|---|---|
| `tools/DeepSpaceSaga.DialogueEditor/Inspector.html` | Редактировать журнал и вторую реплику в двух локалях |
| `tools/DeepSpaceSaga.DialogueEditor/FrameInspector.cs` | Редактировать журнал и вторую реплику в двух локалях |
| `tools/DeepSpaceSaga.DialogueEditor/DialogueGraph.cs` | Редактировать журнал и вторую реплику в двух локалях |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/ComicEditorTests.cs` | Проверить результат |

## Public API after the change
Композиция log и необязательный listenerTextKey для duo. Сохранить команды enter и launch.

## Implementation steps
Редактировать журнал и вторую реплику в двух локалях. Проверить на пакете AuroraV2.

## Out of scope
Изменения боевого баланса и календаря.

## Invariants
Единственный переход на другую сторону и один запуск боя.

## Tests
DeepSpaceSaga.DialogueEditor.Tests, фокус на Comic, Dialogue и EP-0053. Лимит дерева 300000 мс.

## Definition of Done
Покрыт AC-2. Результат отмечен в Board.

## Self-containment check
Связанные материалы и зависимости указаны выше.

## Результат

[Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/longley-opening/1797332622017/Validation.md) · Прошли 76 тестов Engine, 46 Client, 2 Contracts и 8 DialogueEditor. В браузере проверены сохранение второй реплики и завершение сцены. Игровое окно не запускалось. Приёмка владельцем открыта.
