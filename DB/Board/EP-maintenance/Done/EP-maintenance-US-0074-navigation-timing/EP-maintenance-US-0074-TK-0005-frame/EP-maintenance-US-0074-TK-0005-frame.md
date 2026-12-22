---
ticket: EP-maintenance-US-0074-TK-0005
story: EP-maintenance-US-0074
stage: done
---

# Согласовать прогноз с текущей позицией и исключить повторное наведение

[История](../EP-maintenance-US-0074-navigation-timing.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0001 и TK-0004 одна и та же проекция активного приказа используется для корабля и карты. Черновик начинается в наблюдаемой позе. Проверить движение между снимками, повторную отрисовку, ускорение и смену контакта.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Proposal.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightPrediction.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationTimingTests.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.RouteEditor.cs

## Результат

Один расчёт обслуживает корабль и маршрут в пределах кадра. Для перехвата при смене скорости прогноз продолжает обработку с прошлого кадра. На новом снимке состояние сбрасывается.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Timing1Client.trx`.
