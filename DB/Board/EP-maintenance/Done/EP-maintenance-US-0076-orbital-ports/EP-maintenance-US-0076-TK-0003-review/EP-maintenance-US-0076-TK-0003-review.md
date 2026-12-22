---
ticket: EP-maintenance-US-0076-TK-0003
story: EP-maintenance-US-0076
stage: done
---

# Проверить доступность станций, синхронизацию и разрешение

[История](../EP-maintenance-US-0076-orbital-ports.md) · [EP-0055](../../../../EP-0055-navigation-commands/Documentation.md)

## Задача и проверка

После TK-0001 и TK-0002 повторить на станциях из снимка №25. Сохранить существующие ограничения допуска и подтвердить поведение в документации.

## Code context

- src/DeepSpaceSaga.Engine/SimulationEngine.FlightSave.cs
- tests/DeepSpaceSaga.Engine.Tests/OrbitalPortSaveTests.cs
- DB/Documentation/04-Engineering/NavigationCommands.md

## Результат

Проверены сохранение состояния и запрос разрешения. Траектория проверена на 270 комбинациях.

Проверка выполнена в Release. Протокол — `D:/DeepSpaceSaga/artifacts/validation/solar-navigation/20261221-084853/PortSweep.csv`.
