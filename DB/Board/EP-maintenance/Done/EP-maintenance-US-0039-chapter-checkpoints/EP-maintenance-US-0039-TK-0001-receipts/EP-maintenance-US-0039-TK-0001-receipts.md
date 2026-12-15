---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0039-TK-0001
title: "Чтение диалога не забирает квитанции мира"
---

# Чтение диалога не забирает квитанции мира

Исправление по ревью [EP-0053-US-0007-TK-0002](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0007-lieutenant/EP-0053-US-0007-TK-0002-blast/EP-0053-US-0007-TK-0002-blast.md). Слой Engine.

## Критерий приёмки

Чтение диалога не забирает квитанции мира. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Engine/SimulationEngine.AuroraRescue.cs`
- `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs`

## Проверка

Пройдены проверки `RetryFinalChoicePersistsOriginalCommandAndPreservesWorldReceipts`. [Результаты прогона](../EP-maintenance-US-0039-chapter-checkpoints.md#проверка).
