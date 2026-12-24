---
epic: EP-0057-alpha-build
story: EP-0057-US-0003-inspect
ticket: EP-0057-US-0003-TK-0003-profile-guard
title: "Защитить действующий профиль от проверочного режима"
stage: implemented
approval_kind: workflow
layer: client
depends_on: ["EP-0057-US-0003-TK-0001-verify"]
files_touched: 3
serves: ["AC-01"]
---
# Защитить действующий профиль от проверочного режима

[История](../EP-0057-US-0003-inspect.md) · [Эпик](../../Documentation.md)

## Why

При DSS_ALPHA_PROFILE_ROOT вне стандартного каталога проверяющий мог указать его дочернюю папку. До создания каталога или изменения переменных запретить пересечение со стандартными и явно заданными профилями.

## Decisions

Исправление после ревью [предыдущей карточки](../EP-0057-US-0003-TK-0001-verify/EP-0057-US-0003-TK-0001-verify.md) в рамках AC-01.

## Assumptions

Сохраняем поведение прочих каналов.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/PublicDemoProfile.cs` | Затронутый путь AC-01 | Защитить действующий профиль от проверочного режима |
| `src/DeepSpaceSaga.Client/Program.cs` | Затронутый путь AC-01 | Защитить действующий профиль от проверочного режима |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5733.cs` | Затронутый путь AC-01 | Защитить действующий профиль от проверочного режима |

## Public API after the change

Без изменения внешнего контракта.

## Implementation steps

Закрыть найденный путь, добавить регрессионную проверку. Повторить проверки истории и итоговый набор.

## Out of scope

Новые игровые правила.

## Invariants

Не изменять подтверждённое состояние и файлы при отказе.

## Tests

- `DeepSpaceSaga.Client.Tests.Alpha5733.ProtectCustomProfiles`

## Definition of Done

Release, scoped format, diff, повторная проверка после публикации.

## Self-containment check

Исходная версия 6f4b5b472. См. описание воспроизведения выше.

## Исполнение

Проверка защищает оба явных корня и стандартный профиль, до резервирования папки и подмены окружения процесса. Сборка Release и проверка формата C# выполнены (журнал 33.log в каталоге [реестра](../../Tickets.md)). Тесты на момент публикации NOT RUN, запланированы методы Alpha5733 после всех тикетов истории. Результат и SHA см. в реестре.
