---
epic: EP-maintenance
story: EP-maintenance-US-0044-comic
ticket: EP-maintenance-US-0044-TK-0004-scenes
title: "Поставить кадры пролёта, контакта, допроса и архива"
stage: done
approval_kind: workflow
layer: content-data
depends_on: [EP-maintenance-US-0044-TK-0003-panels]
files_touched: 5
serves: [AC-4]
created: 2026-12-15T10:33:55.117Z
revision: 1
---

# Поставить кадры пролёта, контакта, допроса и архива

## Why
[Комикс для сюжетных диалогов](../EP-maintenance-US-0044-comic.md), AC-4. Связано с [EP-0053](../../../../EP-0053-aurora-chapter-one/Documentation.md).

## Decisions
Сохранить стиль засады у маяка.

## Assumptions
Без настройки доступен один говорящий.

## Code context
| Файл | Изменение |
|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/passage.json` | Поставить кадры пролёта, контакта, допроса и архива |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/ambush.json` | Поставить кадры пролёта, контакта, допроса и архива |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/interrogation.json` | Поставить кадры пролёта, контакта, допроса и архива |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Dialogues/security.json` | Поставить кадры пролёта, контакта, допроса и архива |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/ComicDialogueTests.cs` | Проверить результат |

## Public API after the change
Опциональные поля узла comic и listenerId относятся к представлению. Слот сохраняет прежний формат.

## Implementation steps
Поставить кадры пролёта, контакта, допроса и архива. Проверить совместимость с прежними сценами.

## Out of scope
Изменение сюжета и последствий ответов.

## Invariants
Состояние подтверждает Engine.

## Tests
DeepSpaceSaga.Client.Tests, фильтр Comic или Dialogue, лимит дерева процессов 300000 мс. Вывод в каталог проверки по AGENTS.md.

## Definition of Done
Выполнен AC-4, проверены сборка и релевантные тесты. Визуальная приёмка владельцем отдельно.

## Self-containment check
Входные данные и зависимости указаны в истории и таблице файлов.

## Результат

Реализовано локально. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/dialogue-comic/1797330793581/Validation.md) · 18 Engine, 42 Client, 2 Contracts и 8 DialogueEditor прошли. Окно игры не запускалось. Приёмка владельцем открыта.
