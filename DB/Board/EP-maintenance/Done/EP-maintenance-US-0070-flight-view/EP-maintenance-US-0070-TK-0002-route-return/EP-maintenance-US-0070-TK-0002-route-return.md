---
ticket: EP-maintenance-US-0070-TK-0002
story: EP-maintenance-US-0070
stage: done
---

# Восстанавливать оставшийся маршрут через существующий редактор и старт, без новых команд интерфейса.

[История](../EP-maintenance-US-0070-flight-view.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightLayout.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs
- DB/Documentation/04-Engineering/NavigationCommands.md

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `ExistingEditorRestartsOnlyEditedRoutes`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).

Кадры Skia — [Editor](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/Editor.png).
