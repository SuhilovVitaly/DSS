---
ticket: EP-maintenance-US-0079-TK-0002
story: EP-maintenance-US-0079
stage: done
---

# Сопоставить время симуляции, фактическую позу и темп рисования

[История](../EP-maintenance-US-0079-matching-replay.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить снятие паузы пробелом, переход с разгона на выравнивание скорости и приём нового состояния в работающей игре. Не менять темп симуляции ради ускорения рисования.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
- src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs
- src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Rescue.cs
- tests/DeepSpaceSaga.Engine.Tests/MapReadConcurrencyTests.cs

## Результат

Панель читает опубликованный статус записи без блокировки. Для открытия точки восстановления осталась полная проверка. При захваченной блокировке сессии чтение статуса доступно.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/MatchEngine.trx`.
