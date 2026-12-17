---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0042-TK-0002
title: "Отделить служебные обращения покупателей от сюжетных сцен"
---

# Отделить служебные обращения покупателей от сюжетных сцен

Исправление по ревью [EP-0053-US-0015-TK-0002](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0015-trade-in/EP-0053-US-0015-TK-0002-buyers/EP-0053-US-0015-TK-0002-buyers.md). Слой DialogueEditor.

## Критерий приёмки

Отделить служебные обращения покупателей от сюжетных сцен. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `tools/DeepSpaceSaga.DialogueEditor/ScenarioWorkspace.cs`
- `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0022ExportTests.cs`

## Проверка

Пройдены проверки `ChapterPreviewSurvivesExport`. [Результаты прогона](../EP-maintenance-US-0042-chapter-editor.md#проверка).
