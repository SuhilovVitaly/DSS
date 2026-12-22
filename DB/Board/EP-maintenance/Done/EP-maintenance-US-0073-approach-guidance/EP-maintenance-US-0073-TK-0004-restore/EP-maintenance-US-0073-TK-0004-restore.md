---
ticket: EP-maintenance-US-0073-TK-0004
story: EP-maintenance-US-0073
stage: done
---

# Восстановить незавершённый манёвр после загрузки

[История](../EP-maintenance-US-0073-approach-guidance.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0003 проверять кривую из сохранения. Не терять разгон, не пропускать фальсифицированные данные. Устранить дублирование планирования, если проверка и запуск используют одинаковые условия.

## Code context

- src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs
- src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs
- src/DeepSpaceSaga.Engine/SimulationEngine.SetSpeed.cs
- tests/DeepSpaceSaga.Engine.Tests/ApproachToEngineTests.cs

## Результат

Проверка загрузки восстанавливает решение от исходного состояния и отклоняет изменённые границы времени. Новый приказ тяги сразу сбрасывает ожидание пересмотра.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/CheckEngine.trx`.
