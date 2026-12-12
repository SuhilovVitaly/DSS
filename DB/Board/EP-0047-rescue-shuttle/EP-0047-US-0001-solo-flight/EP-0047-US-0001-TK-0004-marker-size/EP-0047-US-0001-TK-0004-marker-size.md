---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0001-solo-flight
ticket: EP-0047-US-0001-TK-0004-marker-size
title: Показать остекление на штатном маркере
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0047-US-0001-TK-0003-silhouette]
files_touched: 2
serves: [AC-03]
---

# Показать остекление на штатном маркере

## Why

[AC-03](../EP-0047-US-0001-solo-flight.md). Ревью обнаружило, что штатный радиус 5 px исключал детали даже при увеличении карты.

## Decisions

Отдельное исправление после d92a648dddd0d4e854c2ceab1e12f8076daa94d6 по разделу 3 промта.

## Assumptions

Сохранить прежние проверки и их критерии.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs` | См. воспроизведение | Рисовать парные окна и двигатель при штатном радиусе, проверить пиксели и направление. |
| `tests/DeepSpaceSaga.Client.Tests/Ep0047Us0001Tk0003Tests.cs` | См. воспроизведение | Рисовать парные окна и двигатель при штатном радиусе, проверить пиксели и направление. |

## Public API after the change

Без изменений.

## Implementation steps

Рисовать парные окна и двигатель при штатном радиусе, проверить пиксели и направление.

## Out of scope

Несвязанные изменения поведения.

## Invariants

Сохранить независимые проверки исходных данных.

## Tests

Ep0047Us0001Tk0003Tests.GlyphTracksCourse и масштаб карты. Лимит 300000 мс. TRX в validation.

## Definition of Done

Воспроизведение устранено. Повторены проверки истории.

## Self-containment check

Источники и тесты доступны в checkout.

## Реализация

Размер берётся из TacticalMapMarkerPolicy. Координаты окон и сопла попадают в пиксели штатного маркера, контур и область выбора не меняются.

Сборка Debug, dotnet format whitespace для затронутых C# и git diff --cached --check. Тесты NOT RUN до проверки US-0001 по разделу Tests. [Реестр](../../Execution.md).
