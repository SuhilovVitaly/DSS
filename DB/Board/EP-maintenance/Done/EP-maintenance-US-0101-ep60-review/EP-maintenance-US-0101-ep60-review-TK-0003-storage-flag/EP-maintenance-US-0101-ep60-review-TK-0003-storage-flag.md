---
epic: EP-maintenance
story: EP-maintenance-US-0101-ep60-review
ticket: EP-maintenance-US-0101-ep60-review-TK-0003-storage-flag
stage: done
layer: localclient
depends_on: []
files_touched: 2
serves: ["AC-03"]
---
# Сохранять признак ошибки диска при отмене повтора

[История](../EP-maintenance-US-0101-ep60-review.md) · [EP-0060-US-0002](../../../../EP-0060-alpha-recovery/EP-0060-US-0002-disk)

## Why

В `LocalGameSessionConnection` (обработка `ConfirmLieutenantCommand`/`ShopCommand`/`ScanWrecksCommand`) каждая попытка начинается с `write.StorageFailed = false`; флаг возвращается только при `IOException`/`UnauthorizedAccessException`. Если повтор завершается `OperationCanceledException`, применённая операция остаётся в `_chapterWrite`, `HasFailedChapterWrite` становится `false`, и `AbandonFailedChapterAsync` бросает `InvalidOperationException`.

## Decisions

Разделить «попытка выполняется» и «подтверждённая ошибка хранения»: при отмене повтора восстанавливать прежнее значение ошибки. Успешная запись по-прежнему снимает её.

## Assumptions

Нет.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs` | Сброс флага в начале попытки | Сохранение флага при отмене |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6021.cs` | Обратная последовательность | Тест: ошибка до replace → повтор → отмена перед replace → `HasFailedChapterWrite` и выход работают |

## Public API after the change

Без изменений.

## Implementation steps

Красный тест, затем исправление.

## Out of scope

Логика `AbandonFailedChapterAsync`.

## Invariants

`Alpha6021`, `Alpha6023`, `Alpha6024`.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha6021|FullyQualifiedName~Alpha6023|FullyQualifiedName~Alpha6024"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

`Alpha6021.CancelledRetryPreservesStorageFailureAndExit` воспроизвёл потерю флага после IOException и отмены до замены файла (1 ошибка из 12). После исправления выход через `AbandonFailedChapterAsync` доступен, байты слота прежние. Первая отмена без ошибки не выставляет флаг, успешная запись сохраняет приоритет. Прошли 12 из 12 тестов.

TRX и логи — `D:/DeepSpaceSaga/artifacts/validation/us0101-ep60-review/20261227-214222/tk3-*`. Фильтр из раздела Tests. `git diff --cached --check` прошёл.
