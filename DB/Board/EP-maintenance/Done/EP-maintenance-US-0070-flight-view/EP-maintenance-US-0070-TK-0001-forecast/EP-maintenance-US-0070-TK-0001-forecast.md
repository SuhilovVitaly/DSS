---
ticket: EP-maintenance-US-0070-TK-0001
story: EP-maintenance-US-0070
stage: done
---

# Согласовать начальные условия прогноза и полёта при заданной скорости или удержании тяги.

[История](../EP-maintenance-US-0070-flight-view.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/NavigationTrajectoryProjector.cs

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Proposal.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightEstimate.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `PreviewAndActiveContactUseSameThrottle`, `ShortPassEstimateEndsAtWaypointDuringBraking`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).

Кадры Skia — [CoastPreview](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/CoastPreview.png), [CoastActive](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/CoastActive.png), [MatchPreview](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/MatchPreview.png), [MatchActive](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/MatchActive.png).
