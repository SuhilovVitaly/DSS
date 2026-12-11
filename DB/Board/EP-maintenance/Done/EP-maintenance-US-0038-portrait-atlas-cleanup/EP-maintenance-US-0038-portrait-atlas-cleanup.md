---
epic: EP-maintenance
story: EP-maintenance-US-0038-portrait-atlas-cleanup
title: Удаление атласов W9 и W10 из репозитория
stage: done
dependencies: []
created: 2026-12-11T07:06:27Z
current_review: complete
revision: 1
---

# Удаление атласов W9 и W10 из репозитория

## Входное техническое задание

> пройдись по W9 W10 и удали папки \_sheets они нам не нужны для игры

## User story

Как разработчик DSS, я хочу убрать экспортные атласы W9 и W10 из дерева проекта и продолжать использовать индивидуальные кадры в игре.

## Acceptance criteria

- AC-1. В деревьях `Images/Persons/W9` и `Images/Persons/W10` отсутствуют папки `_sheets`.
- AC-2. Индивидуальные кадры и прочие файлы вне `_sheets` сохранены.

## Non-goals

Переписывание истории Git и изменение конвейера портретов выходят за пределы задачи.

## Dependencies

Нет.

## Approved ticket map

| Тикет | Критерии |
|---|---|
| [Удаление папок атласов](EP-maintenance-US-0038-TK-0001-remove-w9-w10-sheets/EP-maintenance-US-0038-TK-0001-remove-w9-w10-sheets.md) | AC-1, AC-2 |

## Gaps and backlog

После публикации уменьшится объём файлов в новой ревизии. Исторические версии атласов сохраняются в Git.
