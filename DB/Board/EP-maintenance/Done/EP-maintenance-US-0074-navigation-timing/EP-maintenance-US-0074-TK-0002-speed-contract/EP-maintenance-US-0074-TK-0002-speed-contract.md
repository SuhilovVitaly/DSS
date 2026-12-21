---
ticket: EP-maintenance-US-0074-TK-0002
story: EP-maintenance-US-0074
stage: done
---

# Передать клиенту фактический темп

[История](../EP-maintenance-US-0074-navigation-timing.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Сохранить совместимость соединений без синхронного подтверждения. Отдельно проверить отказ в ускорении при остановленном мире.

## Code context

- src/DeepSpaceSaga.Contracts/IGameSessionConnection.cs

## Результат

Добавлено необязательное свойство действующей скорости соединения. Существующие реализации поддерживаются.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/All1Contracts.trx`.
