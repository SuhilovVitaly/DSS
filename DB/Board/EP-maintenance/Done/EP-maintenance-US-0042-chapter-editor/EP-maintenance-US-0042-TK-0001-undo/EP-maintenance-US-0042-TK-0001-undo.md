---
epic: EP-maintenance
stage: done
id: EP-maintenance-US-0042-TK-0001
title: "Отмена правки сохраняет переводы последующих сцен"
---

# Отмена правки сохраняет переводы последующих сцен

Исправление по ревью [EP-0053-US-0003-TK-0002](../../../../EP-0053-aurora-chapter-one/EP-0053-US-0003-dialogue-editor/EP-0053-US-0003-TK-0002-graph/EP-0053-US-0003-TK-0002-graph.md). Слой DialogueEditor.

## Критерий приёмки

Отмена правки сохраняет переводы последующих сцен. Проверить сценарий и отсутствие регрессий в тематической выборке.

## Code context

- `tools/DeepSpaceSaga.DialogueEditor/DialogueGraph.cs`
- `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/Ep0053Us0003Tk0002Tests.cs`

## Проверка

Пройдены проверки `UndoPreservesNewSceneTranslations`. [Результаты прогона](../EP-maintenance-US-0042-chapter-editor.md#проверка).
