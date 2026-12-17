---
epic: EP-maintenance
story: EP-maintenance-US-0047-longley-editor
ticket: EP-maintenance-US-0047-TK-0003-preview
title: "Проверить предпросмотр журнала и двух реплик"
stage: done
approval_kind: workflow
layer: tooling
depends_on: [EP-maintenance-US-0047-TK-0002-inspector]
files_touched: 3
serves: [AC-3]
created: 2026-12-15T11:04:35.845Z
revision: 1
---

# Проверить предпросмотр журнала и двух реплик

## Why
[Редактирование и продолжение вступления «Лонгли»](../EP-maintenance-US-0047-longley-editor.md), AC-3. Вступление [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md) меняется по поручению владельца.

## Decisions
Пять подтверждений от журнала до приказа поднять крыло.

## Assumptions
Дату брать из записи. Время игры не изменять.

## Code context
| Файл | Изменение |
|---|---|
| `tools/DeepSpaceSaga.DialogueEditor/Preview.html` | Проверить предпросмотр журнала и двух реплик |
| `tools/DeepSpaceSaga.DialogueEditor/ScenePreview.cs` | Проверить предпросмотр журнала и двух реплик |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0022ExportTests.cs` | Проверить результат |

## Public API after the change
Композиция log и необязательный listenerTextKey для duo. Сохранить команды enter и launch.

## Implementation steps
Проверить предпросмотр журнала и двух реплик. Проверить на пакете AuroraV2.

## Out of scope
Изменения боевого баланса и календаря.

## Invariants
Единственный переход на другую сторону и один запуск боя.

## Tests
DeepSpaceSaga.DialogueEditor.Tests, фокус на Comic, Dialogue и EP-0053. Лимит дерева 300000 мс.

## Definition of Done
Покрыт AC-3. Результат отмечен в Board.

## Self-containment check
Связанные материалы и зависимости указаны выше.

## Результат

[Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/longley-opening/1797332622017/Validation.md) · Прошли 76 тестов Engine, 46 Client, 2 Contracts и 8 DialogueEditor. В браузере проверены сохранение второй реплики и завершение сцены. Игровое окно не запускалось. Приёмка владельцем открыта.
