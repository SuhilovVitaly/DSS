---
ticket: EP-maintenance-US-0066-TK-0012
story: EP-maintenance-US-0066
stage: done
layer: Motion
---

# Время совпадения скоростей включает свободный ход

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0007-match/EP-0055-US-0007-TK-0001-velocity-plan/EP-0055-US-0007-TK-0001-velocity-plan.md)

## Критерий приёмки

Получить 100 мс внутри секундного шага. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Время события отделено от пути за оставшуюся часть интервала.

- `Motion.Tests/Ep0055ReviewTests.MatchReportsContactTimeAndCoastsForRemainder` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Motion.epic.trx`.
