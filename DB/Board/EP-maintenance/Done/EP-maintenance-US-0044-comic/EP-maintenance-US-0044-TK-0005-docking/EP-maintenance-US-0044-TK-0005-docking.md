---
epic: EP-maintenance
story: EP-maintenance-US-0044-comic
ticket: EP-maintenance-US-0044-TK-0005-docking
title: Сохранить проверку несюжетной стыковки
stage: done
approval_kind: workflow
layer: client
depends_on: [EP-maintenance-US-0044-TK-0003-panels]
files_touched: 1
serves: [AC-5]
created: 2026-12-15T10:48:45.573Z
revision: 1
---

# Сохранить проверку несюжетной стыковки

## Why
[Граница сюжетных диалогов](../EP-maintenance-US-0044-comic.md). При проверке выявлена несовместимость подготовки DialogueIntegrationTests с запуском Aurora v2 по умолчанию.

## Decisions
Использовать один пакет Default и станцию SPC-0002 с оператором.

## Assumptions
Общая служебная стыковка остаётся самостоятельным диалогом.

## Code context
| Файл | Изменение |
|---|---|
| `tests/DeepSpaceSaga.Client.Tests/DialogueIntegrationTests.cs` | Изолировать сценарий теста от текущего рабочего старта |

## Public API after the change
Без изменений.

## Implementation steps
Выбрать пакет Default явно, загрузить его исходную станцию без генерации. Сохранить проверки портрета, ответов и оплаты.

## Out of scope
Изменения правил стыковки и стоимости.

## Invariants
Диалог ставит время на паузу и возобновляет его после завершения.

## Tests
DeepSpaceSaga.Client.Tests, DialogueIntegrationTests. Лимит дерева процессов 300000 мс.

## Definition of Done
Проверки проходят с прежними утверждениями.

## Self-containment check
Пакет, станция и метод указаны выше.

## Результат

Реализовано локально. [Проверки и кадры](D:/DeepSpaceSaga/artifacts/validation/dialogue-comic/1797330793581/Validation.md) · 18 Engine, 42 Client, 2 Contracts и 8 DialogueEditor прошли. Окно игры не запускалось. Приёмка владельцем открыта.
