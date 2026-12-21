---
ticket: EP-maintenance-US-0074-TK-0003
story: EP-maintenance-US-0074
stage: done
---

# Отразить темп локального движка после запроса

[История](../EP-maintenance-US-0074-navigation-timing.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0002 проверить отклонённое ускорение во время сцены, не снимать блокировки движка.

## Code context

- src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs
- tests/DeepSpaceSaga.Engine.Tests/DemoEp0043Us0002Tk0003Tests.cs

## Результат

Локальное соединение возвращает фактическую скорость движка. Проверена блокировка вступительной сценой.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Dispatch2Engine.trx`.
