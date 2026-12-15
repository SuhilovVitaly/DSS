---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0041-TK-0001
title: "Учитывать завершённый брифинг и фактическую цель при next"
---

# Учитывать завершённый брифинг и фактическую цель при next

Исправление по ревью [EP-0053-US-0021-TK-0002](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0021-debug/EP-0053-US-0021-TK-0002-replay/EP-0053-US-0021-TK-0002-replay.md). Слой Engine.

## Критерий приёмки

Учитывать завершённый брифинг и фактическую цель при next. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Engine/ScenarioPointChapter.cs`
- `src/DeepSpaceSaga.Engine/ScenarioPointReplay.cs`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `RelativePointUsesActualOrder`, `ReplayAcceptance`. [Результаты прогона](../EP-maintenance-US-0041-chapter-play.md#проверка).
