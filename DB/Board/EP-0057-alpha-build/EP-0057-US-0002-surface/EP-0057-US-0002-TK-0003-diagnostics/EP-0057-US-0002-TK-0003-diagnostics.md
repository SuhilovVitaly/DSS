---
epic: EP-0057-alpha-build
story: EP-0057-US-0002-surface
ticket: EP-0057-US-0002-TK-0003-diagnostics
title: "Закрыть служебную выгрузку карты"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0057-US-0002-TK-0001-controls"]
files_touched: 5
serves: ["AC-01"]
---
# Закрыть служебную выгрузку карты

[История](../EP-0057-US-0002-surface.md) · [Эпик](../../Documentation.md)

## Why

В альфе нажать Snapshot на карте или панели навигации. В рабочий каталог попадает JSON. DSS_TRACE_PAUSE_RESUME=1 также может записать относительный Logs. Оба пути должны быть недоступны в альфе.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0057-US-0002-TK-0001-controls/EP-0057-US-0002-TK-0001-controls.md) в рамках AC-01.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | Затронутый путь AC-01 | Закрыть служебную выгрузку карты |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs` | Затронутый путь AC-01 | Закрыть служебную выгрузку карты |
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.Diagnostics.cs` | Затронутый путь AC-01 | Закрыть служебную выгрузку карты |
| `src/DeepSpaceSaga.Client/UI/PauseResumeDiagnostics.cs` | Затронутый путь AC-01 | Закрыть служебную выгрузку карты |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5723.cs` | Затронутый путь AC-01 | Закрыть служебную выгрузку карты |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5723.NoDiagnosticCapture`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия 0ed5970ca. См. описание воспроизведения выше.

## Исполнение

В Aurora α убраны оба пути запроса снимка, активная область освобождается, закрыта запись относительного лога паузы. F10 остаётся доступен. Сборка Release и проверка формата C# выполнены (журнал 23.log в каталоге [реестра](../../Tickets.md)). Тесты на момент публикации NOT RUN, запланированы методы Alpha5723 после всех тикетов истории. Результат и SHA см. в реестре.
