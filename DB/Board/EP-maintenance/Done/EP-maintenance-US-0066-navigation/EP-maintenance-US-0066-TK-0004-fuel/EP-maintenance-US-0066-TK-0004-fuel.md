---
ticket: EP-maintenance-US-0066-TK-0004
story: EP-maintenance-US-0066
stage: done
layer: Client Motion
---

# Предпросмотр списывает резерв рейса из свободного топлива

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0021-fuel-preview/EP-0055-US-0021-TK-0005-view/EP-0055-US-0021-TK-0005-view.md)

## Критерий приёмки

Сравнить расчёт прямого рейса и расход на отклонении. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Для прямого финиша у станции рейса расчёт использует зарезервированный участок. Измеренная длина пути сохраняется, дополнительный путь учитывается отдельно.

- `Client.Tests/Ep0055ReviewTests.VoyageCenterUsesReservationOnce` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Client.epic.trx`.
