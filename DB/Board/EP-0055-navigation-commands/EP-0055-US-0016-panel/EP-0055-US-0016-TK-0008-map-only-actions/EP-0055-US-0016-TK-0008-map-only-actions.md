---
epic: EP-0055-navigation-commands
story: EP-0055-US-0016-panel
ticket: EP-0055-US-0016-TK-0008-map-only-actions
title: "Оставить выбор координат для объектов с известной географией без контакта"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0016-TK-0007-contact-controls, EP-0055-US-0001-TK-0007-map-only]
files_touched: 2
serves: [AC-1, AC-5]
approval: workflow
---

# Оставить выбор координат для объектов с известной географией без контакта

## Why

Исправление по результатам [истории](../EP-0055-US-0016-panel.md) и [тикета](../../EP-0055-US-0016-panel/EP-0055-US-0016-TK-0007-contact-controls/EP-0055-US-0016-TK-0007-contact-controls.md). Повторное независимое ревью R6. География сгенерированной системы открывает тип объекта до идентификации, но FlightTarget отклоняет такой объект.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Intercept.cs` | Расширение при исполнении | Оставить выбор координат для объектов с известной географией без контакта |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0016Tk0008Tests.cs` | Расширение при исполнении | Оставить выбор координат для объектов с известной географией без контакта |

## Implementation steps

1. Оставить выбор координат для объектов с известной географией без контакта.
2. Повторить набор истории после публикации, сверить с AC-1, AC-5.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0016-TK-0007-contact-controls и полной выборкой истории. Осмотр в игре остаётся оператору.

## Tests

- `FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0008Tests.MapOnlyIsNotAContact`

## Исполнение

Контекстное меню различает картографическую отметку и доступную цель при одинаковом типе объекта.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0016. Игра — оператор.

Проверка истории на 10c19de11ca3c7be3a2bc767b479de9a61fd7517 — PASS для 1 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
