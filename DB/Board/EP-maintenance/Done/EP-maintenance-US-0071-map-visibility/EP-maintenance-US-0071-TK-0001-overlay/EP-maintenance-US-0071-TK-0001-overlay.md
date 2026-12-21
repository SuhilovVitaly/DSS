---
ticket: EP-maintenance-US-0071-TK-0001
story: EP-maintenance-US-0071
stage: done
---

# Согласовать приоритет отрисовки и мыши для меню поверх панели карты в 1280×720 при 150%.

[История](../EP-maintenance-US-0071-map-visibility.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightLayout.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `CompactMapKeepsPlayerVisibleAndMenuAboveToolbar`, `MapRadioOpensDialogueAndCommitsThePlayersChoice`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).

Кадры Skia — [Compact](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/Compact.png).
