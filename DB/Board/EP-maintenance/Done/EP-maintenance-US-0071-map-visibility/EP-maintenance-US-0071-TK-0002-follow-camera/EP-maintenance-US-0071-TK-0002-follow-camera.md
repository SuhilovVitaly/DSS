---
ticket: EP-maintenance-US-0071-TK-0002
story: EP-maintenance-US-0071
stage: done
---

# В режиме слежения при перекрытии центра панелями оставить корабль в видимой части карты.

[История](../EP-maintenance-US-0071-map-visibility.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `FirstFrameOfRangeKeepsShipOutOfToolbar`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).

Кадры Skia — [Default500](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/Default500.png).
