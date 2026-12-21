---
ticket: EP-maintenance-US-0071-TK-0005
story: EP-maintenance-US-0071
stage: done
---

# Локализовать слои карты в RU и EN.

[История](../EP-maintenance-US-0071-map-visibility.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs
- src/DeepSpaceSaga.Client/Data/Locale/Russian.json
- src/DeepSpaceSaga.Client/Data/Locale/English.json
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `FirstFrameOfRangeKeepsShipOutOfToolbar`, `MapLayerControlsTests`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).

Кадры Skia — [Default500](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/Default500.png).
