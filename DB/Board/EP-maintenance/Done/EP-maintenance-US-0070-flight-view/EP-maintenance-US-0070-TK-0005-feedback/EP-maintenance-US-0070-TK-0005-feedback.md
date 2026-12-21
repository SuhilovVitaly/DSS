---
ticket: EP-maintenance-US-0070-TK-0005
story: EP-maintenance-US-0070
stage: done
---

# Показывать причины ожидания, фактическую и заданную дистанцию.

[История](../EP-maintenance-US-0070-flight-view.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.NavigationHints.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Follow.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `WaitingOrbitShowsItsReason`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).

Кадры Skia — [Orbit](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/Orbit.png).
