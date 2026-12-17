---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0040-TK-0003
title: "Отвергать потерю пассажирского договора и невозможный контакт"
---

# Отвергать потерю пассажирского договора и невозможный контакт

Исправление по ревью [EP-0053-US-0012-TK-0005](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0012-delivery/EP-0053-US-0012-TK-0005-expiry/EP-0053-US-0012-TK-0005-expiry.md). Слой Engine.

## Критерий приёмки

Отвергать потерю пассажирского договора и невозможный контакт. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `PassengerAndDeliveryContactMustAgreeWithLedger`. [Результаты прогона](../EP-maintenance-US-0040-chapter-ledger.md#проверка).
