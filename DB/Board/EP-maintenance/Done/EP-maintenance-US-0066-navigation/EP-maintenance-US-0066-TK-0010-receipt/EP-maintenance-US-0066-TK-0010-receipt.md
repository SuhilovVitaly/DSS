---
ticket: EP-maintenance-US-0066-TK-0010
story: EP-maintenance-US-0066
stage: done
layer: Engine
---

# Вытеснение квитанции перезапускает отложенный маршрут

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0017-resume/EP-0055-US-0017-TK-0001-restore-matrix/EP-0055-US-0017-TK-0001-restore-matrix.md)

## Критерий приёмки

Повторить приказ после заполнения журнала и проверить индекс. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Защита квитанции отложенного маршрута сохраняется при терминальном состоянии ухода.

- `Engine.Tests/Ep0055ReviewTests.SuspendedReceiptSurvivesEviction` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
