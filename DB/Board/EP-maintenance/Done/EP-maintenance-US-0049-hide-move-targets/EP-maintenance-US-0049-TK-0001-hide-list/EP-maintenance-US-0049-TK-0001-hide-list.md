---
epic: EP-maintenance
story: EP-maintenance-US-0049-hide-move-targets
ticket: EP-maintenance-US-0049-TK-0001-hide-list
title: Удалить таблицу контактов и её расчёт из карточки манёвра
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0002-TK-0001-opportunity, EP-0052-US-0003-TK-0001-rear]
files_touched: 3
serves: [AC1]
created: 2026-12-15T11:21:15.913Z
revision: 1
---

# Удалить таблицу контактов и её расчёт из карточки манёвра

## Why
[История](../EP-maintenance-US-0049-hide-move-targets.md), AC1. В [EP-0052](../../../../EP-0052-movement-forecast/Documentation.md) таблица занимала место под командами пилота даже при отсутствии доступных целей.

## Decisions
Убрать все строки вместе с их заголовком и подсказками о корме.

## Assumptions
Сохранить отдельную подсказку уже сопровождаемой цели.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs` | Сократить высоту и отрисовку, исключить перебор прогнозов |
| `tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PilotCardMoveBlockTests.cs` | Проверить высоту и команды |
| `DB/Documentation/02-FirstRelease/Screens/TacticalBattle.md` | Описать актуальную карточку |

## Public API after the change
Без изменений.

## Implementation steps
Вычислять доступность только для текущего сопровождения. Размер карточки учитывать по видимым действиям.

## Out of scope
Фаза огня и баланс боя.

## Invariants
Команды движения остаются доступными.

## Tests
DeepSpaceSaga.Client.Tests, PilotCardMoveBlockTests, ForecastTabTests, Ep0052Us0008Tk0004Tests, PilotCardFireBlockTests с лимитом 300000 мс.

## Definition of Done
AC1 подтверждён проверками, снимок панели без списка.

## Self-containment check
Изменение затрагивает только клиент, тесты клиента и описание экрана.

## Результат

Выполнено. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/hide-rear/1797333503671/Validation.md) · 43 из 43 клиентских тестов прошли. Игровое окно не запускалось.
