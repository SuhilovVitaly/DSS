---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0040-TK-0002
title: "Оплаченный заказ нельзя открыть повторно"
---

# Оплаченный заказ нельзя открыть повторно

Исправление по ревью [EP-0053-US-0011-TK-0005](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0011-orders/EP-0053-US-0011-TK-0005-settlement/EP-0053-US-0011-TK-0005-settlement.md). Слой Engine.

## Критерий приёмки

Оплаченный заказ нельзя открыть повторно. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraOrders.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraDelivery.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraBase.cs`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `PaidInspectionCannotReopen`, `EarlierSave22WithoutItemizedPaymentsUpgradesOnNextSave`. [Результаты прогона](../EP-maintenance-US-0040-chapter-ledger.md#проверка).
