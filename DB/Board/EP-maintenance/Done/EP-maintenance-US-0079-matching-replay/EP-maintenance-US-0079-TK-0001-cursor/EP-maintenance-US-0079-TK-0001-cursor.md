---
ticket: EP-maintenance-US-0079-TK-0001
story: EP-maintenance-US-0079
stage: done
---

# Сохранить предыдущий прогноз при поступлении снимка

[История](../EP-maintenance-US-0079-matching-replay.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Переносить уже рассчитанную часть манёвра в сверку двух снимков. Продолжать частичный интервал в Matching, при изменении команды, объекта или обратном времени пересчитать от наблюдения. Проверить по данным кадров Default_500 на ×100.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightPrediction.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationTimingTests.cs

## Результат

Интервалы до смены снимка и после перехода в Matching продолжаются с предыдущей позиции. Проверены поза и затраты при разбиении.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/MatchClient.trx`.
