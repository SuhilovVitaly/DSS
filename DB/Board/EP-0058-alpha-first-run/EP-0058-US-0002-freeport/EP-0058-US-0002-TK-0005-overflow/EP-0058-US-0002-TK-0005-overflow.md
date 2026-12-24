---
epic: EP-0058-alpha-first-run
story: EP-0058-US-0002-freeport
ticket: EP-0058-US-0002-TK-0005-overflow
title: "Не отправлять остаток переполненного поля"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0058-US-0002-TK-0002-pilot"]
files_touched: 2
serves: ["AC-02"]
---
# Не отправлять остаток переполненного поля

[История](../EP-0058-US-0002-freeport.md) · [Эпик](../../Documentation.md)

## Why

При посимвольном вводе 12345 отправлялся возраст 45. Вставка длиннее 32 символов стирала имя. Символ ҂ проходил клиентскую проверку, но отклонялся движком.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0058-US-0002-TK-0002-pilot/EP-0058-US-0002-TK-0002-pilot.md) в рамках AC-02.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/Dialogue/LieutenantForm.cs` | Затронутый путь AC-02 | Не отправлять остаток переполненного поля |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5825.cs` | Затронутый путь AC-02 | Не отправлять остаток переполненного поля |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5825.RejectOverflow`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия b10b71c3e. См. описание воспроизведения выше.

## Исполнение

Отклоняем переполнение без потери текста и не разрешаем отправку до правки. Проверка букв совпадает с движком. Сборка Release и scoped format пройдены. Журналы в каталоге 25 [реестра](../../Tickets.md). До публикации истории тесты NOT RUN. Запланированы методы Alpha5825 из раздела Tests и соседние сценарии.
