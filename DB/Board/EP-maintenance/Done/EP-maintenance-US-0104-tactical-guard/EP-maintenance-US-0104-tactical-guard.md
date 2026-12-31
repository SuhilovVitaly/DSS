---
epic: EP-maintenance
story: EP-maintenance-US-0104-tactical-guard
stage: implemented
approval: workflow
---
# Проверка операций TacticalBattle

## Входное техническое задание

«Разберись с падением ForbiddenCallsTests в TacticalBattle и исправь его. Заведи отдельный тикет, сделай коммит и пуш.»

## User story

Разработчик может проверять соблюдение правил детерминированного боя во всех слоях сборки.

## Acceptance criteria

- AC-01. Исходный ForbiddenCallsTests проходит целиком без исключений для отдельных папок и операций.
- AC-02. Сохранены порядок выбора, точность расчётов, дискретные индексы отображения и учёт уникальных событий.

## Non-goals

Правила боя, баланс, публичные контракты и эталоны изображений не меняются.

## Dependencies

[Правила EP-0015](../../../EP-0015-tactical-carrier-battle/Documentation.md).

## Approved ticket map

- [TK-0001](EP-maintenance-US-0104-TK-0001-operations/EP-maintenance-US-0104-TK-0001-operations.md) · AC-01, AC-02. Устранить нарушения, выявленные единой проверкой исходников.

## Completion evidence

Результаты проверок приведены в тикете.
