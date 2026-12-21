---
ticket: EP-maintenance-US-0071-TK-0004
story: EP-maintenance-US-0071
stage: done
---

# Рисовать стрелки перестановки точек независимо от шрифта.

[История](../EP-maintenance-US-0071-map-visibility.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.AlignTo.cs

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `CompactMapKeepsPlayerVisibleAndMenuAboveToolbar`, `ExistingEditorRestartsOnlyEditedRoutes`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).

Кадры Skia — [Editor](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/Editor.png), [Directions](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/Directions.png).
