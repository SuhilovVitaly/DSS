---
epic: EP-maintenance
story: EP-maintenance-US-0046-longley
ticket: EP-maintenance-US-0046-TK-0003-text
title: "Поставить пять окон на двух языках и назвать корабль Longley"
stage: done
approval_kind: workflow
layer: content-data
depends_on: [EP-maintenance-US-0046-TK-0002-opening]
files_touched: 5
serves: [AC-3]
created: 2026-12-15T11:04:35.845Z
revision: 1
---

# Поставить пять окон на двух языках и назвать корабль Longley

## Why
[Пять окон до боя у червоточины](../EP-maintenance-US-0046-longley.md), AC-3. Вступление [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md) меняется по поручению владельца.

## Decisions
Пять подтверждений от журнала до приказа поднять крыло.

## Assumptions
Дату брать из записи. Время игры не изменять.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/passage.json` | Поставить пять окон на двух языках и назвать корабль Longley |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/ambush.json` | Поставить пять окон на двух языках и назвать корабль Longley |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Поставить пять окон на двух языках и назвать корабль Longley |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Поставить пять окон на двух языках и назвать корабль Longley |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/scenario.json` | Поставить пять окон на двух языках и назвать корабль Longley |

## Public API after the change
Композиция log и необязательный listenerTextKey для duo. Сохранить команды enter и launch.

## Implementation steps
Поставить пять окон на двух языках и назвать корабль Longley. Проверить на пакете AuroraV2.

## Out of scope
Изменения боевого баланса и календаря.

## Invariants
Единственный переход на другую сторону и один запуск боя.

## Tests
DeepSpaceSaga.Client.Tests, фокус на Comic, Dialogue и EP-0053. Лимит дерева 300000 мс.

## Definition of Done
Покрыт AC-3. Результат отмечен в Board.

## Self-containment check
Связанные материалы и зависимости указаны выше.

## Результат

[Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/longley-opening/1797332622017/Validation.md) · Прошли 76 тестов Engine, 46 Client, 2 Contracts и 8 DialogueEditor. В браузере проверены сохранение второй реплики и завершение сцены. Игровое окно не запускалось. Приёмка владельцем открыта.
