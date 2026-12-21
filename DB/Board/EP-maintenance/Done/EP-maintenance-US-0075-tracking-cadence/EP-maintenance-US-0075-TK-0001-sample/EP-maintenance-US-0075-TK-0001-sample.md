---
ticket: EP-maintenance-US-0075-TK-0001
story: EP-maintenance-US-0075
stage: done
---

# Сохранить состояние коррекции на неполном интервале

[История](../EP-maintenance-US-0075-tracking-cadence.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

Неполный управляющий интервал переносит состояние гистерезиса. Старые снимки остаются читаемыми.

## Code context

- src/DeepSpaceSaga.Contracts/FlightContracts.cs

## Результат

Снимок переносит предыдущее состояние регулятора дистанции и по умолчанию совместим с прежним форматом.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/Track1Motion.trx`.
