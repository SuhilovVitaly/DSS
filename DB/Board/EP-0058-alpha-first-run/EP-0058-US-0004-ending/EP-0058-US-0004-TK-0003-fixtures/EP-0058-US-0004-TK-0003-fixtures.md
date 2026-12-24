---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0004-ending
ticket: EP-0058-US-0004-TK-0003-fixtures
title: "Дождаться окончания диалога в проверке скана"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0058-US-0004-TK-0002-closure"]
files_touched: 2
serves: ["AC-02"]
---
# Дождаться окончания диалога в проверке скана

[История](../EP-0058-US-0004-ending.md) · [Эпик](../../Documentation.md)

## Why

На d0d161c60 тесты записи пытались открыть точку до обработки ответа launch. В старой проверке локалей отсутствовал arrival, хотя уже df804d4ba содержит Dialogues/arrival.json в ScenarioContent.json. Сравнение манифеста и прежнего теста с базой не показывает изменений.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0058-US-0004-TK-0002-closure/EP-0058-US-0004-TK-0002-closure.md) в рамках AC-02.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5842.cs` | Затронутый путь AC-02 | Дождаться окончания диалога в проверке скана |
| `tests/DeepSpaceSaga.Client.Tests/Aurora/Ep0053Us0022Tk0001Tests.cs` | Затронутый путь AC-02 | Дождаться окончания диалога в проверке скана |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5842.FailedWriteNotFinal`

- `DeepSpaceSaga.Client.Tests.Alpha5842.ScanShowsFinalOnce`
- `DeepSpaceSaga.Client.Tests.Ep0053Us0022Tk0001Tests.TranslationsAcceptance`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия d0d161c60. См. описание воспроизведения выше.

## Исполнение

Точка доступна только после снимка без диалога. Для локалей сохранено строгое равенство перечня диалогов, включая первый вызов. Сборка Release и scoped format пройдены. Журналы в каталоге 43 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5842 и TranslationsAcceptance из раздела Tests и соседние сценарии.
