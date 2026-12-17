---
epic: EP-0055-navigation-commands
story: EP-0055-US-0016-panel
ticket: EP-0055-US-0016-TK-0007-contact-controls
title: "Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели"
stage: implemented
layer: client
test_project: DeepSpaceSaga.Client.Tests
depends_on: [EP-0055-US-0016-TK-0001-layout]
files_touched: 4
serves: [AC-1, AC-5]
approval: workflow
---

# Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели

## Why

Исправление по результатам [истории](../EP-0055-US-0016-panel.md) и [тикета](../../EP-0055-US-0016-panel/EP-0055-US-0016-TK-0001-layout/EP-0055-US-0016-TK-0001-layout.md). Независимое ревью на 532997b51. При no_heading кнопка свободного сопровождения перекрывала паузу маршрута и правку. Контекстное меню назначало целью собственный корабль или нераспознанный объект.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.FlightOrders.cs` | Расширение при исполнении | Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Intercept.cs` | Расширение при исполнении | Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Follow.cs` | Расширение при исполнении | Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели |
| `tests/DeepSpaceSaga.Client.Tests/Ep0055Us0016Tk0007Tests.cs` | Расширение при исполнении | Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели |

## Implementation steps

1. Разделить предложение сопровождения и действия маршрута, исключить недопустимые цели.
2. Повторить набор истории после публикации, сверить с AC-1, AC-5.

## Definition of Done

Сборка и форматирование без ошибок. Регрессия проверяется исходными именованными тестами EP-0055-US-0016-TK-0001-layout и полной выборкой истории. Осмотр в игре остаётся оператору.

## Tests

- `FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0007Tests.KnownTargetsOnly`
- `FullyQualifiedName=DeepSpaceSaga.Client.Tests.Ep0055Us0016Tk0007Tests.OfferLeavesRouteAccessible`

## Исполнение

Команды целей доступны только для наблюдаемых сторонних объектов. Строка предложения учитывает паузу, редактирование и возврат. Обработчик видимого действия получает приоритет.

Release DeepSpaceSaga.Client.Tests, dotnet format whitespace --folder --include (изменённые C#), git diff --check — PASS. Тесты NOT RUN до общего прогона US-0016. Игра — оператор.

Проверка истории на 8cfcaf8ce4a7ba6a504aba432c1aeed3b537012a — PASS для 2 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.

Проверка истории на 10c19de11ca3c7be3a2bc767b479de9a61fd7517 — PASS для 2 именованных методов. См. [реестр](../../Tickets.md). Игровая проверка открыта.
