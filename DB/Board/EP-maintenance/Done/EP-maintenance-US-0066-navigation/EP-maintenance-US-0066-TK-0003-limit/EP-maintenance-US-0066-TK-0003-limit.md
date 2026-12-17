---
ticket: EP-maintenance-US-0066-TK-0003
story: EP-maintenance-US-0066
stage: done
layer: Engine
---

# Недоступный предел скорости прерывает действующий приказ

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0023-cruise-limit/EP-0055-US-0023-TK-0002-execute/EP-0055-US-0023-TK-0002-execute.md)

## Критерий приёмки

При отказе замены и правки сохранить ID и предел. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

До снятия действующего приказа проверяется результат замены. Лимит проверяется также для конечного объекта маршрута.

- `Engine.Tests/Ep0055ReviewTests.InfeasibleEscortKeepsRoute` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
- `Engine.Tests/Ep0055ReviewTests.InvalidEditIsAtomic` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
