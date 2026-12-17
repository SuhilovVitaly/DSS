---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0040-TK-0001
title: "Квитанция показывает удержание и чистую выплату"
---

# Квитанция показывает удержание и чистую выплату

Исправление по ревью [EP-0053-US-0011-TK-0005](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0011-orders/EP-0053-US-0011-TK-0005-settlement/EP-0053-US-0011-TK-0005-settlement.md). Слой Contracts.

## Критерий приёмки

Квитанция показывает удержание и чистую выплату. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Contracts/StationJobsContracts.cs`

## Проверка

Пройдены проверки `PaymentRetainsDebtDeductionAfterReload`, `SettlementAcceptance`. [Результаты прогона](../EP-maintenance-US-0040-chapter-ledger.md#проверка).
