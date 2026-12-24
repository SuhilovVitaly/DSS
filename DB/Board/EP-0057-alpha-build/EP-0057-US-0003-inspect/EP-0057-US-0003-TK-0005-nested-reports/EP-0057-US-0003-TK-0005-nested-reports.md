---
epic: EP-0057-alpha-build
story: EP-0057-US-0003-inspect
ticket: EP-0057-US-0003-TK-0005-nested-reports
title: "Исключить вложенные отчёты"
stage: implemented
approval_kind: workflow
layer: tooling
depends_on: ["EP-0057-US-0003-TK-0004-clean-reference"]
files_touched: 2
serves: ["AC-02"]
---
# Исключить вложенные отчёты

[История](../EP-0057-US-0003-inspect.md) · [Эпик](../../Documentation.md)

## Why

В b2220a5d0 Data/verification.json и Scenarios/AuroraV2/Package.json проходят проверку как игровой контент. Отклонять служебные имена в любой папке без учёта регистра.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0057-US-0003-TK-0004-clean-reference/EP-0057-US-0003-TK-0004-clean-reference.md) в рамках AC-02.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/AlphaPackage.cs` | Затронутый путь AC-02 | Исключить вложенные отчёты |
| `tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha5735.cs` | Затронутый путь AC-02 | Исключить вложенные отчёты |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `Alpha5735.RejectNestedReports`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия a61529e26. См. описание воспроизведения выше.

## Исполнение

Проверка имени файла действует в каждом каталоге. В тесте сначала проходит чистая установка, затем отклоняются четыре вложенных пути. Сборка Release и проверка формата C# выполнены (журнал 32nested.log в каталоге [реестра](../../Tickets.md)). Тесты на момент публикации NOT RUN, запланированы методы Alpha5735 после всех тикетов истории. Результат и SHA см. в реестре.
