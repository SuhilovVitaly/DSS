---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0039-TK-0003
title: "Магазин, анкета и скан повторяют запись без второй операции"
---

# Магазин, анкета и скан повторяют запись без второй операции

Исправление по ревью [EP-0053-US-0019-TK-0002](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0019-wrecks/EP-0053-US-0019-TK-0002-detect/EP-0053-US-0019-TK-0002-detect.md). Слой Client.

## Критерий приёмки

Магазин, анкета и скан повторяют запись без второй операции. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Client/GameSessionHandle.DemoCampaign.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/LieutenantForm.cs`
- `tests/DeepSpaceSaga.Client.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `FailedPurchaseIsOnlyPublishedAfterRetry`. [Результаты прогона](../EP-maintenance-US-0039-chapter-checkpoints.md#проверка).
