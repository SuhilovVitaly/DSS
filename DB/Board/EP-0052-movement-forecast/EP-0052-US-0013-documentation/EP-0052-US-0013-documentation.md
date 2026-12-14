---
epic: EP-0052-movement-forecast
story: EP-0052-US-0013-documentation
title: "Правила прогнозирования и проверка поставки"
stage: implemented
created: 2026-12-12T20:25:01Z
revision: 1
current_review: complete
source_request: "Выполни эпик 52 по EpicExecutionPrompt.md"
dependencies: [EP-0052-US-0001-enemy-reach, EP-0052-US-0002-target-opportunity, EP-0052-US-0003-rear-exposure, EP-0052-US-0004-second-turn, EP-0052-US-0005-salvo-outcomes, EP-0052-US-0006-defense-comparison, EP-0052-US-0007-aimed-shot, EP-0052-US-0008-target-tracking, EP-0052-US-0009-drone-recovery, EP-0052-US-0010-rear-outcomes, EP-0052-US-0012-battle-tempo]
---

# Правила прогнозирования и проверка поставки

## Связь с техническим заданием

[§6](../../EpicExecutionPrompt.md) и [решения эпика](../Documentation.md).

## User story

Как оператор, я нахожу текущие правила и проверяю их на опубликованной версии. Для каждого результата вижу способ воспроизведения и ограничения.

## Зависимости

Все функциональные истории из dependencies.

## Completion evidence

- Сопоставить итоговый diff со всеми описаниями в репозитории.
- Сверить требования, экран, механику, архитектуру, конфигурацию, сохранения и сценарии.
- Проверить README, Board, сведения рядом с кодом, тестами, утилитами и ресурсами.
- Сохранить исторические замеры отдельно от действующих контрактов.
- Свести статусы, критерии, SHA, тесты и ограничения в единый реестр.
- Проверить ссылки, IDs, количество карточек и перестроить Graphify.

## Ограничения и gaps

Виза остаётся открытой до явного решения оператора.

## Acceptance criteria

AC1 и следующие соответствуют пунктам Completion evidence по порядку.

## Non-goals

Границы заданы исключениями эпика. Native и виза остаются оператору.

## Approved ticket map

План исполнения создан автоматически. Подтверждения оператора нет.

| ID | Название | Слой | Зависимости | Критерии истории |
|---|---|---|---|---|
| [EP-0052-US-0013-TK-0001-contracts](EP-0052-US-0013-TK-0001-contracts/EP-0052-US-0013-TK-0001-contracts.md) | Синхронизировать правила и доказательства поставки | tooling | EP-0052-US-0001-enemy-reach, EP-0052-US-0002-target-opportunity, EP-0052-US-0003-rear-exposure, EP-0052-US-0004-second-turn, EP-0052-US-0005-salvo-outcomes, EP-0052-US-0006-defense-comparison, EP-0052-US-0007-aimed-shot, EP-0052-US-0008-target-tracking, EP-0052-US-0009-drone-recovery, EP-0052-US-0010-rear-outcomes, EP-0052-US-0012-battle-tempo | AC1, AC2, AC3, AC4, AC5, AC6 |

[Проверка истории, замечания и итоговые доказательства](../Tickets.md). Виза оператора открыта.
