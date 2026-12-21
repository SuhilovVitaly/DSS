---
ticket: EP-maintenance-US-0081-TK-0001
story: EP-maintenance-US-0081
stage: done
---

# Исправить отставание зоны и кормовой точки

[История](../EP-maintenance-US-0081-map-contact-poses.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Показывать окружности дистанции и точку сопровождения у позиции контакта этого кадра. Применять курс движущегося объекта, последний известный курс при остановке. Не возвращать потерянный контакт.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.KeepDistance.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Follow.cs
- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Intercept.cs
- tests/DeepSpaceSaga.Client.Tests/ContactOverlayTests.cs

## Результат

Маркер и зона следуют текущей отображаемой цели с проверкой видимости.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Overlay1Client.trx`.
