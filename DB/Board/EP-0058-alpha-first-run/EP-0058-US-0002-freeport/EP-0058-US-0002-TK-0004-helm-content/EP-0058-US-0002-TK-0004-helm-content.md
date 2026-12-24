---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0002-freeport
ticket: EP-0058-US-0002-TK-0004-helm-content
title: "Восстановить перевод и проверки формы"
stage: verified
approval_kind: workflow
layer: content-data
depends_on: ["EP-0058-US-0002-TK-0001-helm"]
files_touched: 4
serves: ["AC-01"]
---
# Восстановить перевод и проверки формы

[История](../EP-0058-US-0002-freeport.md) · [Эпик](../../Documentation.md)

## Why

Коммит db38d4cdc записал статус TK-0001 без изменений содержимого из-за сбоя подготовки данных. Поставить оба словаря, тесты TK-0001 и проверку длины инструкций.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0058-US-0002-TK-0001-helm/EP-0058-US-0002-TK-0001-helm.md) в рамках AC-01.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/Russian.json` | Затронутый путь AC-01 | Восстановить перевод и проверки формы |
| `src/DeepSpaceSaga.Client/Scenarios/AuroraV2/Locale/English.json` | Затронутый путь AC-01 | Восстановить перевод и проверки формы |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5821.cs` | Затронутый путь AC-01 | Восстановить перевод и проверки формы |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5824.cs` | Затронутый путь AC-01 | Восстановить перевод и проверки формы |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5824.CommsFit`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия db38d4cdc. См. описание воспроизведения выше.

## Исполнение

Оба словаря и оба файла тестов проверены в diff. Запуск Alpha5821 и Alpha5824 после всех изменений истории. Сборка Release и scoped format пройдены. Журналы в каталоге 24 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5824 из раздела Tests и соседние сценарии.
