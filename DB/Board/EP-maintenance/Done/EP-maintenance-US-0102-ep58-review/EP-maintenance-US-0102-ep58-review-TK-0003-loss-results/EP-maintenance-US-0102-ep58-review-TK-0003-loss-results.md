---
epic: EP-maintenance
story: EP-maintenance-US-0102-ep58-review
ticket: EP-maintenance-US-0102-ep58-review-TK-0003-loss-results
stage: done
layer: client
depends_on: []
files_touched: 3
serves: ["AC-03"]
---
# Ждать подтверждённый исход на экране поражения

[История](../../../EP-maintenance-US-0102-ep58-review/EP-maintenance-US-0102-ep58-review.md) · [EP-0058-US-0001](../../../../EP-0058-alpha-first-run/EP-0058-US-0001-ambush)

## Why

После успешного `OpenResultsAsync()` экран итогов открывается сразу, а `ChapterResult` (`BattleResultsScreen.cs`) берётся из асинхронного `Session.DemoCampaign`. До прихода снимка он может быть `null`: показывается обычная кнопка возврата на карту, `CanSaveLoad` разрешает F5/F9, сообщение о завершении запуска не видно.

## Decisions

Пока снимок с соответствующим `BattleId` и подтверждённой ревизией не получен, экран считает исход неопределённым: кнопки возврата/продолжения и F5/F9 недоступны, показывается ожидание. Либо использовать подтверждённый результат команды, если он уже содержит исход. Выбор — на исполнителе.

## Assumptions

Защита сохранений после поражения (EP-0060) остаётся.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs` | Исход из текущего снимка | Неопределённый исход до подтверждения |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Открытие итогов после `OpenResultsAsync` | Передать подтверждённый результат при необходимости |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5813.cs` | Тесты исхода засады | Тест: снимок задержан → нет возврата на карту и F5/F9 |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест с задержанной публикацией снимка, затем исправление.

## Out of scope

Правила исхода боя в Engine.

## Invariants

Победа и обычные бои: итоги как раньше. Тесты `Alpha581*`, `PostbattleResults`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha581|FullyQualifiedName~BattleResults"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

- До исправления Enter выдавал AcknowledgeBattleResults на старой ревизии. Проверены ожидание при задержке снимка и при другом BattleId, блокировка Enter и F5/F9, разрешение выхода после подтверждения поражения.
- Client Alpha581|BattleResults — 30/30. TRX в D:/DeepSpaceSaga/artifacts/validation/us0102-ep58-review/tk3-green-Client-20261228-083125928/.
