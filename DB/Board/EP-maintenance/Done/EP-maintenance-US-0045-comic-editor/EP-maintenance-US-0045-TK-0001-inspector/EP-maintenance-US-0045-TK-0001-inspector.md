---
epic: EP-maintenance
story: EP-maintenance-US-0045-comic-editor
ticket: EP-maintenance-US-0045-TK-0001-inspector
title: "Выбирать композицию и собеседника, отменять и сохранять правки"
stage: done
approval_kind: workflow
layer: tooling
depends_on: []
files_touched: 3
serves: [AC-1]
created: 2026-12-15T10:33:55.117Z
revision: 1
---

# Выбирать композицию и собеседника, отменять и сохранять правки

## Why
[Комикс в редакторе диалогов](../EP-maintenance-US-0045-comic-editor.md), AC-1. Связано с [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md).

## Decisions
Сохранить стиль засады у маяка.

## Assumptions
Без настройки доступен один говорящий.

## Code context
| Файл | Изменение |
|---|---|
| `tools/DeepSpaceSaga.DialogueEditor/FrameInspector.cs` | Выбирать композицию и собеседника, отменять и сохранять правки |
| `tools/DeepSpaceSaga.DialogueEditor/Inspector.html` | Выбирать композицию и собеседника, отменять и сохранять правки |
| `tools/DeepSpaceSaga.DialogueEditor.Tests/Aurora/ComicEditorTests.cs` | Проверить результат |

## Public API after the change
Опциональные поля узла comic и listenerId относятся к представлению. Слот сохраняет прежний формат.

## Implementation steps
Выбирать композицию и собеседника, отменять и сохранять правки. Проверить совместимость с прежними сценами.

## Out of scope
Изменение сюжета и последствий ответов.

## Invariants
Состояние подтверждает Engine.

## Tests
DeepSpaceSaga.DialogueEditor.Tests, фильтр Comic или Dialogue, лимит дерева процессов 300000 мс. Вывод в каталог проверки по AGENTS.md.

## Definition of Done
Выполнен AC-1, проверены сборка и релевантные тесты. Визуальная приёмка владельцем отдельно.

## Self-containment check
Входные данные и зависимости указаны в истории и таблице файлов.

## Результат

Реализовано локально. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/dialogue-comic/1797330793581/Validation.md) · 18 Engine, 42 Client, 2 Contracts и 8 DialogueEditor прошли. Окно игры не запускалось. Приёмка владельцем открыта.
