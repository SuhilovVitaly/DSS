---
ticket: EP-maintenance-US-0069-TK-0003
story: EP-maintenance-US-0069
stage: done
---

# Считать явный радиус 8 км достигнутым только на 7,6–8,4 км. Зона задания допускает вход внутрь.

[История](../EP-maintenance-US-0069-pilot-control.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- tests/DeepSpaceSaga.Motion.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Motion.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `ManualDistanceIsAnAnnulus`. Протоколы [Motion](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseMotion.trx).
