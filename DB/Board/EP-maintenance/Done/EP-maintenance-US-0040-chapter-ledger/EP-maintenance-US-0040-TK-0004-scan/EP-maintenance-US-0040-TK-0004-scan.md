---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0040-TK-0004
title: "Проверять исчезновение факта скана при чтении Save22"
---

# Проверять исчезновение факта скана при чтении Save22

Исправление по ревью [EP-0053-US-0019-TK-0002](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0019-wrecks/EP-0053-US-0019-TK-0002-detect/EP-0053-US-0019-TK-0002-detect.md). Слой Engine.

## Критерий приёмки

Проверять исчезновение факта скана при чтении Save22. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Engine/Scenario/DemoCampaignData.cs`
- `src/DeepSpaceSaga.Engine/SimulationEngine.OpeningInvestigation.cs`
- `tests/DeepSpaceSaga.Engine.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `ScanCannotDisappearFromSave`. [Результаты прогона](../EP-maintenance-US-0040-chapter-ledger.md#проверка).
