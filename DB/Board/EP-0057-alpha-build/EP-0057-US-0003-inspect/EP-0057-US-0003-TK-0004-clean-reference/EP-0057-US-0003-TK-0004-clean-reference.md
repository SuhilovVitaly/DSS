---
epic: EP-0057-alpha-build
story: EP-0057-US-0003-inspect
ticket: EP-0057-US-0003-TK-0004-clean-reference
title: "Проверять состав до создания эталона"
stage: implemented
approval_kind: workflow
layer: tooling
depends_on: ["EP-0057-US-0003-TK-0003-profile-guard"]
files_touched: 2
serves: ["AC-02"]
---
# Проверять состав до создания эталона

[История](../EP-0057-US-0003-inspect.md) · [Эпик](../../Documentation.md)

## Why

При добавлении протокола в чистый publish до создания package.json он становился частью эталона. Заблокировать внешние файлы, неизвестные бинарные зависимости и вывод в каталог игрока.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0057-US-0003-TK-0003-profile-guard/EP-0057-US-0003-TK-0003-profile-guard.md) в рамках AC-02.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `tools/DeepSpaceSaga.Performance/AlphaPackage.cs` | Затронутый путь AC-02 | Проверять состав до создания эталона |
| `tools/DeepSpaceSaga.Performance.Tests/Alpha/Alpha5734.cs` | Затронутый путь AC-02 | Проверять состав до создания эталона |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `Alpha5734.RejectReportsAndPersonalOutput`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия a51bec129. См. описание воспроизведения выше.

## Исполнение

Эталон отклоняет внешние протоколы и DLL вне deps.json. Путь отчёта сверяется до создания каталога с теми же ограничениями, что для проверочного профиля. Сборка Release и проверка формата C# выполнены (журнал 32fix.log в каталоге [реестра](../../Tickets.md)). Тесты на момент публикации NOT RUN, запланированы методы Alpha5734 после всех тикетов истории. Результат и SHA см. в реестре.
