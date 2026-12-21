---
ticket: EP-maintenance-US-0071-TK-0003
story: EP-maintenance-US-0071
stage: done
---

# Для активного маршрута и черновика помещать оставшиеся точки и кривую в кадр и отмечать цель за краем.

[История](../EP-maintenance-US-0071-map-visibility.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `ExistingEditorRestartsOnlyEditedRoutes`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).
