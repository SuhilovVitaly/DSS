---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0040-TK-0005
title: "В журнале и итогах боя показать удержание и сумму на руки"
---

# В журнале и итогах боя показать удержание и сумму на руки

Исправление по ревью [EP-0053-US-0012-TK-0004](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0012-delivery/EP-0053-US-0012-TK-0004-receipt/EP-0053-US-0012-TK-0004-receipt.md). Слой Client.

## Критерий приёмки

В журнале и итогах боя показать удержание и сумму на руки. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `src/DeepSpaceSaga.Client/UI/Screens/Station/AuroraShopScreen.cs`
- `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs`
- `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json`
- `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json`
- `tests/DeepSpaceSaga.Client.Tests/Aurora/ChapterReviewTests.cs`

## Проверка

Пройдены проверки `JournalShowsActualPayment`. [Результаты прогона](../EP-maintenance-US-0040-chapter-ledger.md#проверка).
