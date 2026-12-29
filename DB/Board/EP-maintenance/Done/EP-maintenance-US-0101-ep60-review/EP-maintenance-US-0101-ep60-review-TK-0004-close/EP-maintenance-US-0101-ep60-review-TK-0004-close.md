---
epic: EP-maintenance
story: EP-maintenance-US-0101-ep60-review
ticket: EP-maintenance-US-0101-ep60-review-TK-0004-close
stage: done
layer: client
depends_on: ["EP-maintenance-US-0101-ep60-review-TK-0001-autosave"]
files_touched: 2
serves: ["AC-04"]
---
# Освобождать кандидата при закрытии окна

[История](../EP-maintenance-US-0101-ep60-review.md) · [EP-0060-US-0001](../../../../EP-0060-alpha-recovery/EP-0060-US-0001-harbour)

## Why

В `SkiaWindow.ReplaceFromSaveAsync` после создания `newSession` подготовка ресурсов (`ScenarioResources.PrepareAsync`) идёт асинхронно, продолжение зависит от оконного `SynchronizationContext`. При выходе из `_window.Run()` выполняется один последний `_uiContext.Drain()`; если подготовка закончится позже, продолжение с проверкой `_closing` и освобождением кандидата так и останется в очереди — новое соединение, фоновые задачи и изображения не освобождаются.

## Decisions

Регистрировать незавершённого кандидата и освобождать его в процедуре закрытия окна независимо от оконной очереди (либо дожидаться его с ограничением времени перед последним `Drain`).

## Assumptions

Есть способ проверить это тестом без реального окна; если без нового тестового шва в `SkiaWindow.cs` нельзя — допустим внутренний шов в этом же файле.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Освобождение только в продолжении | Учёт и освобождение кандидата при закрытии |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6014.cs` | Тесты возврата | Тест закрытия во время подготовки кандидата |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест (задержать подготовку, закрыть, отпустить — кандидат освобождён), затем исправление. Если правка требует `WindowThreadContext.cs` или `ScenarioResources.cs` — остановиться и сообщить.

## Out of scope

Общий рефакторинг жизненного цикла окна.

## Invariants

Обычная загрузка и возврат.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha6014"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

`Alpha6014.CloseDuringPreparationReleasesCandidateWithoutAnotherDrain` воспроизвёл утечку (1 ошибка из 6). В тесте окно без нативной графики закрывается до окончания подготовки. После последнего `Drain` освобождаются хэндл и изображения, в том числе при позднем завершении подготовки. Прошли 6 из 6 тестов. `WindowThreadContext.cs` и `ScenarioResources.cs` не менялись.

TRX и логи — `D:/DeepSpaceSaga/artifacts/validation/us0101-ep60-review/20261227-214222/tk4-*`. Фильтр из раздела Tests. `git diff --cached --check` прошёл.
