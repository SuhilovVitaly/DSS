---
ticket: EP-maintenance-US-0085-TK-0001
story: EP-maintenance-US-0085
stage: done
---

# Номер снимка и время кадра

[История](../EP-maintenance-US-0085-navigation-frame-evidence.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Проверить смену скорости между отрисовкой и учётом кадра. Использовать фактически показанное состояние для метрик.

## Code context

- src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs
- tests/DeepSpaceSaga.Client.Tests/NavigationTimingTests.cs
- src/DeepSpaceSaga.Client/UI/SkiaWindow.cs

## Результат

Профилировщик SkiaWindow читает снимок, связанный с позами на карте. Текущий ответ движка по-прежнему доступен сразу после команды.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/FrameFinalClient.trx`.
