---
ticket: EP-maintenance-US-0069-TK-0002
story: EP-maintenance-US-0069
stage: done
---

# При смене наведения сохранять активный разгон и удержание пилота. Старые приказы загружать по прежним правилам.

[История](../EP-maintenance-US-0069-pilot-control.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Code context

- src/DeepSpaceSaga.Engine/SimulationEngine.FlightOrders.cs
- tests/DeepSpaceSaga.Engine.Tests/PilotSpeedEngineTests.cs

## Проверка

Воспроизвести описанный случай в Release через DeepSpaceSaga.Engine.Tests. Проверить соседние режимы. Не расширять набор команд интерфейса.

## Результат

В Release прошли проверки `ChangingGuidanceDoesNotDiscardPreset`. Протоколы [Engine](D:/DeepSpaceSaga/artifacts/validation/navigation-fix/20261220-0910-n1/SerialEngine.trx).
