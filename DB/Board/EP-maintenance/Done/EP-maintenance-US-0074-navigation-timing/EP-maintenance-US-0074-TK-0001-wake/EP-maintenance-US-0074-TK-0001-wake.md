---
ticket: EP-maintenance-US-0074-TK-0001
story: EP-maintenance-US-0074
stage: done
---

# Сразу применять ручные и автоматические команды

[История](../EP-maintenance-US-0074-navigation-timing.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

При активном цикле снимков применение команд двигателя и смены темпа не ждёт фоновой секунды. Проверить через RunAsync на паузе и при ускорении, исключить лишние пробуждения от дублей.

## Code context

- src/DeepSpaceSaga.Engine/SimulationEngine.cs
- tests/DeepSpaceSaga.Engine.Tests/NavigationDispatchTests.cs
- tests/DeepSpaceSaga.Engine.Tests/PauseSimulationTests.cs

## Результат

Приказы и изменение темпа пробуждают цикл снимков через существующий семафор. Проверены пауза, возобновление и ручные команды.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Dispatch2Engine.trx`.
