---
ticket: EP-maintenance-US-0066-TK-0001
story: EP-maintenance-US-0066
stage: done
layer: Engine Motion
---

# Боковая точка вне радиуса разворота вызывает бесконечный облёт

[История](../EP-maintenance-US-0066-navigation.md) · [Исходный тикет](../../../../EP-0055-navigation-commands/EP-0055-US-0004-pass/EP-0055-US-0004-TK-0002-legacy-pass/EP-0055-US-0004-TK-0002-legacy-pass.md)

## Критерий приёмки

Пролететь через (150,0) на скорости 1 км/с при 4 град/с. Закрепить поведение автоматической проверкой EP-0055 в соответствующем проекте Tests.

## Проверка

Для боковой точки учитывается запас полного разворота. В тесте проверены точки с обеих сторон корабля.

- `Engine.Tests/Ep0055ReviewTests.LateralPassFinishes` — пройдено. Результат в `D:/DeepSpaceSaga/artifacts/validation/ep55-fixes/1797520170301/Engine.epic.trx`.
