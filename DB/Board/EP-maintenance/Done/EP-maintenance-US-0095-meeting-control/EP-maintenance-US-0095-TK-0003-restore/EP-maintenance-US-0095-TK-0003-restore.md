---
story: EP-maintenance-US-0095-meeting-control
ticket: EP-maintenance-US-0095-TK-0003-restore
layer: Engine
stage: done
---
# Восстановление времени синхронизации

[История](../EP-maintenance-US-0095-meeting-control.md) · [Условия встречи](../../../../EP-0055-navigation-commands/EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md)

## Code context

SimulationEngine.FlightSave.cs, PilotSpeedEngineTests.cs

## Проверка

Проверить сохранение промежуточного участка, точность после загрузки и отказ при недопустимом остатке. Зависит от TK-0001.

Проверено в Release. Указанные проверки прошли. Состав прогонов и ограничения приведены в истории.
