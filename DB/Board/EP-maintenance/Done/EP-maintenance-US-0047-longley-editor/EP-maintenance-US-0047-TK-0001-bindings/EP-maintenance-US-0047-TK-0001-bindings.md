---
epic: EP-maintenance
story: EP-maintenance-US-0047-longley-editor
ticket: EP-maintenance-US-0047-TK-0001-bindings
title: "Проверять привязки персонажей и совместимость активной сцены с прежним вступлением"
stage: done
approval_kind: workflow
layer: engine
depends_on: []
files_touched: 3
serves: [AC-1]
created: 2026-12-15T11:04:35.845Z
revision: 1
---

# Проверять привязки персонажей и совместимость активной сцены с прежним вступлением

## Why
[Редактирование и продолжение вступления «Лонгли»](../EP-maintenance-US-0047-longley-editor.md), AC-1. Вступление [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md) меняется по поручению владельца.

## Decisions
Пять подтверждений от журнала до приказа поднять крыло.

## Assumptions
Дату брать из записи. Время игры не изменять.

## Code context
| Файл | Изменение |
|---|---|
| `tests/DeepSpaceSaga.Engine.Tests/ComicBindingTests.cs` | Проверить результат |
| `src/DeepSpaceSaga.Engine/Dialogue/SimulationEngine.Dialogue.cs` | Проверять привязки персонажей и совместимость активной сцены с прежним вступлением |
| `src/DeepSpaceSaga.Engine/SimulationEngine.cs` | Проверять привязки персонажей и совместимость активной сцены с прежним вступлением |

## Public API after the change
Композиция log и необязательный listenerTextKey для duo. Сохранить команды enter и launch.

## Implementation steps
Проверять привязки персонажей и совместимость активной сцены с прежним вступлением. Проверить на пакете AuroraV2.

## Out of scope
Изменения боевого баланса и календаря.

## Invariants
Единственный переход на другую сторону и один запуск боя.

## Tests
DeepSpaceSaga.Engine.Tests, фокус на Comic, Dialogue и EP-0053. Лимит дерева 300000 мс.

## Definition of Done
Покрыт AC-1. Результат отмечен в Board.

## Self-containment check
Связанные материалы и зависимости указаны выше.

## Результат

[Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/longley-opening/1797332622017/Validation.md) · Прошли 76 тестов Engine, 46 Client, 2 Contracts и 8 DialogueEditor. В браузере проверены сохранение второй реплики и завершение сцены. Игровое окно не запускалось. Приёмка владельцем открыта.
