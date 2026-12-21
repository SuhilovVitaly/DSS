---
ticket: EP-maintenance-US-0070-TK-0004
story: EP-maintenance-US-0070
stage: done
---

# Синхронизировать отдельные оси с физическими ограничениями как на приборах. Сохранить урок стыковки.

[История](../EP-maintenance-US-0070-flight-view.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MatchVelocity.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationRegressionTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Client.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `SingleAxisSyncUsesPilotControls`. Протоколы [Client](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/ReleaseClient.trx).
