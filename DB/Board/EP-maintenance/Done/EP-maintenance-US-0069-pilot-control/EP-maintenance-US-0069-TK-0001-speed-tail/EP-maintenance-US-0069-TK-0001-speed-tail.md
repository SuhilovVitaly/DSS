---
ticket: EP-maintenance-US-0069-TK-0001
story: EP-maintenance-US-0069
stage: done
---

# После короткого поворота и пролёта продолжать торможение до нуля при разных шагах времени.

[История](../EP-maintenance-US-0069-pilot-control.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- tests/DeepSpaceSaga.Motion.Tests/NavigationRegressionTests.cs
- tests/DeepSpaceSaga.Engine.Tests/PilotSpeedEngineTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Motion.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `StopSurvivesShortManoeuvre`, `StopSurvivesShortFlightAndReload`. Протоколы [Engine](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/SerialEngine.trx), [Motion](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseMotion.trx).
