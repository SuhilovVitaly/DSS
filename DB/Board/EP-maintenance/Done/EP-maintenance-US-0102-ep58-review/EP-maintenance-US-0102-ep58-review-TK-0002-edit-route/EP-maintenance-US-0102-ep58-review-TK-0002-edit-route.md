---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep58-review
ticket: EP-maintenance-US-0102-ep58-review-TK-0002-edit-route
stage: done
layer: client
depends_on: ["EP-maintenance-US-0102-ep58-review-TK-0001-route-contract"]
files_touched: 3
serves: ["AC-02"]
---
# Сохранять привязки при редактировании маршрута

[История](../../../EP-maintenance-US-0102-ep58-review/EP-maintenance-US-0102-ep58-review.md) · [EP-0058-US-0003](../../../../EP-0058-alpha-first-run/EP-0058-US-0003-journal)

## Why

`EditRemainingRoute()` очищает `_journalStops` (`src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs`), а `AppendWaypoint()` выходит при `_journalStops.Count == 0`. После редактирования запущенного маршрута добавленные цели не регистрируются: маршрут A, добавить B через контекстное меню, расторгнуть B в журнале, подтвердить — маршрут к B стартует без проверки.

## Decisions

Регистрировать цель заказа в `AppendWaypoint` независимо от наличия прежних записей; при `EditRemainingRoute` переносить привязки оставшихся точек выполняемого маршрута, а не очищать их. Вместе с TK-0001 ID договоров уходят в Engine.

## Assumptions

Точки без цели заказа не регистрируются, как раньше.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs` | Очистка и ранний выход | Сохранение и регистрация привязок |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5836.cs` | Только первоначальный черновик | Сценарий редактирования запущенного маршрута |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5839.cs` | Только первоначальный черновик | Расторжение дополнительного заказа после редактирования |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест по сценарию выше, затем исправление.

## Out of scope

Изменение UI редактора.

## Invariants

Тесты `Alpha583*`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha583"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

- На выполняемом маршруте до исправления пропадали ID и допускался старт после расторжения B. После исправления приказ сохраняет A и B без пройденной точки, расторжение B возвращает в журнал без отправки.
- Client Alpha583 — 16/16. TRX в D:/DeepSpaceSaga/artifacts/validation/us0102-ep58-review/tk2-green-Client-20261228-082936369/.
