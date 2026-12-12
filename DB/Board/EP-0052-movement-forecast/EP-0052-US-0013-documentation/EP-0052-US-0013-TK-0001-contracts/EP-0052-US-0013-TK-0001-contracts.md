---
epic: EP-0052-movement-forecast
story: EP-0052-US-0013-documentation
ticket: EP-0052-US-0013-TK-0001-contracts
title: "Синхронизировать правила и доказательства поставки"
stage: approved
layer: tooling
depends_on: [EP-0052-US-0001-enemy-reach, EP-0052-US-0002-target-opportunity, EP-0052-US-0003-rear-exposure, EP-0052-US-0004-second-turn, EP-0052-US-0005-salvo-outcomes, EP-0052-US-0006-defense-comparison, EP-0052-US-0007-aimed-shot, EP-0052-US-0008-target-tracking, EP-0052-US-0009-drone-recovery, EP-0052-US-0010-rear-outcomes, EP-0052-US-0012-battle-tempo]
files_touched: 5
serves: [AC1, AC2, AC3, AC4, AC5, AC6]
created: 2026-12-12T20:25:01Z
revision: 1
---

# Синхронизировать правила и доказательства поставки

## Why

Как оператор, я нахожу текущие правила и проверяю их на опубликованной версии. Для каждого результата вижу способ воспроизведения и ограничения.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0013-documentation.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| DB/Documentation/01-Requirements/EngineRequirements.md | стр. 1 · # Требования к движку и игровым контрактам | Синхронизировать правила и доказательства поставки |
| DB/Documentation/02-FirstRelease/Screens/TacticalBattle.md | стр. 1 · # Экран тактического боя | Синхронизировать правила и доказательства поставки |
| DB/Documentation/04-Engineering/TacticalBattle.md | стр. 1 · # Тактический бой носителей | Синхронизировать правила и доказательства поставки |
| DB/Board/README.md | стр. 1 · # Board: реестр эпиков | Синхронизировать правила и доказательства поставки |
| DB/Board/EP-0052-movement-forecast/Tickets.md | стр. 1 · # EP-0052 · Исполнение | Синхронизировать правила и доказательства поставки |

## Public API after the change

Синхронизировать правила и доказательства поставки. Внешние изменения ограничены перечисленными контрактами.

## Implementation steps

- Сопоставить итоговый diff со всеми описаниями в репозитории.
- Сверить требования, экран, механику, архитектуру, конфигурацию, сохранения и сценарии.
- Проверить README, Board, сведения рядом с кодом, тестами, утилитами и ресурсами.
- Сохранить исторические замеры отдельно от действующих контрактов.
- Свести статусы, критерии, SHA, тесты и ограничения в единый реестр.
- Проверить ссылки, IDs, количество карточек и перестроить Graphify.

## Out of scope

Не менять тактику ИИ, каталог базового урона и формат активной сессии.

## Invariants

EngineRequirements.md § Тактический бой. Расчёт по открытым данным, без изменения RNG просмотром. Повтор команды не повторяет последствия.

## Tests

Markdown, ссылки, Graphify, diff. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.
