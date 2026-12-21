---
ticket: EP-maintenance-US-0069-TK-0005
story: EP-maintenance-US-0069
stage: done
---

# Уход заканчивается за 60 секунд движения мира даже после остановки пилотом.

[История](../EP-maintenance-US-0069-pilot-control.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Motion/PilotNavigation.cs
- src/DeepSpaceSaga.Motion/EscapePlan.cs
- tests/DeepSpaceSaga.Motion.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Motion.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `StoppingDoesNotSuspendEscapeTimer`. Протоколы [Motion](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseMotion.trx).
