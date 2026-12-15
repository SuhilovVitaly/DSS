---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0039-TK-0002
title: "После сбоя записи сессия ждёт повтора исходной команды"
---

# После сбоя записи сессия ждёт повтора исходной команды

Исправление по ревью [EP-0053-US-0015-TK-0004](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0015-trade-in/EP-0053-US-0015-TK-0004-transfer/EP-0053-US-0015-TK-0004-transfer.md). Слой LocalClient.

## Критерий приёмки

После сбоя записи сессия ждёт повтора исходной команды. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs`
- `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.ScenarioPoints.cs`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `FailedCheckpointBlocksSecondPurchaseUntilOriginalRetry`, `ProfileAndScanPersistExactlyOnceAfterFailure`. [Результаты прогона](../EP-maintenance-US-0039-chapter-checkpoints.md#проверка).
