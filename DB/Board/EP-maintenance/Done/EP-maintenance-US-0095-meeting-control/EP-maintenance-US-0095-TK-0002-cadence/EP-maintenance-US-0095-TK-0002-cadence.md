---
story: EP-maintenance-US-0095-meeting-control
ticket: EP-maintenance-US-0095-TK-0002-cadence
layer: Motion
stage: done
---
# Независимость от шага симуляции

[История](../EP-maintenance-US-0095-meeting-control.md) · [Условия встречи](../../../../EP-0055-navigation-commands/EP-0055-US-0019-rendezvous/EP-0055-US-0019-rendezvous.md)

## Code context

PilotNavigation.cs, MeetingGuidance.cs, MeetingGuidanceTests.cs

## Проверка

Фиксировать решение по времени движения. Сравнить дробный и крупный шаг, паузы и переход к синхронизации. Зависит от TK-0001.

Проверено в Release. Указанные проверки прошли. Состав прогонов и ограничения приведены в истории.
