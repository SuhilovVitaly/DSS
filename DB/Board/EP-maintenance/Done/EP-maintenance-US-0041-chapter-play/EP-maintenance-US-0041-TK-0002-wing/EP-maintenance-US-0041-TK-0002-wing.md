---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0041-TK-0002
title: "После боя назначать свободного пилота на исправную машину"
---

# После боя назначать свободного пилота на исправную машину

Исправление по ревью [EP-0053-US-0017-TK-0002](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0017-wing/EP-0053-US-0017-TK-0002-hire/EP-0053-US-0017-TK-0002-hire.md). Слой Engine.

## Критерий приёмки

После боя назначать свободного пилота на исправную машину. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `SurvivingLieutenantTakesReserveDrone`. [Результаты прогона](../EP-maintenance-US-0041-chapter-play.md#проверка).
