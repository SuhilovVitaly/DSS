---
epic: EP-maintenance
story: EP-maintenance-US-0044-comic
ticket: EP-maintenance-US-0044-TK-0002-binding
title: "Проверять композицию и слушателя до открытия сценария и передавать их клиенту"
stage: done
approval_kind: workflow
layer: engine
depends_on: [EP-maintenance-US-0044-TK-0001-view]
files_touched: 4
serves: [AC-2]
created: 2026-12-15T10:33:55.117Z
revision: 1
---

# Проверять композицию и слушателя до открытия сценария и передавать их клиенту

## Why
[Комикс для сюжетных диалогов](../EP-maintenance-US-0044-comic.md), AC-2. Связано с [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md).

## Decisions
Сохранить стиль засады у маяка.

## Assumptions
Без настройки доступен один говорящий.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Engine/Content/DialogueDefinition.cs` | Проверять композицию и слушателя до открытия сценария и передавать их клиенту |
| `src/DeepSpaceSaga.Engine/Content/ScenarioResources.cs` | Проверять композицию и слушателя до открытия сценария и передавать их клиенту |
| `src/DeepSpaceSaga.Engine/SimulationEngine.StoryFlow.cs` | Проверять композицию и слушателя до открытия сценария и передавать их клиенту |
| `tests/DeepSpaceSaga.Engine.Tests/ComicBindingTests.cs` | Проверить результат |

## Public API after the change
Опциональные поля узла comic и listenerId относятся к представлению. Слот сохраняет прежний формат.

## Implementation steps
Проверять композицию и слушателя до открытия сценария и передавать их клиенту. Проверить совместимость с прежними сценами.

## Out of scope
Изменение сюжета и последствий ответов.

## Invariants
Состояние подтверждает Engine.

## Tests
DeepSpaceSaga.Engine.Tests, фильтр Comic или Dialogue, лимит дерева процессов 300000 мс. Вывод в каталог проверки по AGENTS.md.

## Definition of Done
Выполнен AC-2, проверены сборка и релевантные тесты. Визуальная приёмка владельцем отдельно.

## Self-containment check
Входные данные и зависимости указаны в истории и таблице файлов.

## Результат

Реализовано локально. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/dialogue-comic/1797330793581/Validation.md) · 18 Engine, 42 Client, 2 Contracts и 8 DialogueEditor прошли. Окно игры не запускалось. Приёмка владельцем открыта.
