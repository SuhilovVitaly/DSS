---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0041-TK-0003
title: "Проверять требования, категории и уникальность каталога"
---

# Проверять требования, категории и уникальность каталога

Исправление по ревью [EP-0053-US-0014-TK-0003](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0014-market/EP-0053-US-0014-TK-0003-price/EP-0053-US-0014-TK-0003-price.md). Слой Engine.

## Критерий приёмки

Проверять требования, категории и уникальность каталога. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Engine/Content/AuroraJobsCatalog.cs`
- `src/DeepSpaceSaga.Engine/Content/AuroraShopCatalog.cs`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `RejectAmbiguousCatalog`. [Результаты прогона](../EP-maintenance-US-0041-chapter-play.md#проверка).
