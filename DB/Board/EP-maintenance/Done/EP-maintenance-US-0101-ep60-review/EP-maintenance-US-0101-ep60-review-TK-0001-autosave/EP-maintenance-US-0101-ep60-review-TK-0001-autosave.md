---
epic: EP-maintenance
story: EP-maintenance-US-0101-ep60-review
ticket: EP-maintenance-US-0101-ep60-review-TK-0001-autosave
stage: done
layer: client
depends_on: []
files_touched: 4
serves: ["AC-01"]
---
# Не давать старому автосохранению перезаписать возврат

[История](../EP-maintenance-US-0101-ep60-review.md) · [EP-0060-US-0001](../../../../EP-0060-alpha-recovery/EP-0060-US-0001-harbour)

## Why

`GameSessionHandle.QueueAutosave` на каждый запрос создаёт новый `Task.Run` и перезаписывает `_pendingAutosave`; `SuspendAutosaveAsync` ждёт только последнюю задачу (и не дольше 5 с). При возврате старое соединение не выводится из записи (`OpenFreeportAsync` не ставит `_retired`/`_staging`), а его фоновая запись `WriteAutosavesAsync` пишет последнее состояние старого мира в тот же `campaign-continuation.json`. Ранняя задача, дошедшая до `RequestAutosaveAsync` после записи нового continuation, вернёт отменённый прогресс.

## Decisions

Гарантировать, что после `SuspendAutosaveAsync` старая сессия больше не может начать запись: одна последовательная очередь в хэндле (новая задача продолжает предыдущую) и/или запрет записи на уровне старого соединения до публикации кандидата. Выбор — на исполнителе, в пределах файлов ниже.

## Assumptions

Обычное автосохранение без возврата ведёт себя как раньше.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/GameSessionHandle.Autosave.cs` | Независимые задачи, ожидание только последней | Последовательная очередь / ожидание всех |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Autosave.cs` | Запись, пока нет `_retired`/`_staging` | Блокировка записи после приостановки |
| `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.Freeport.cs` | Старое соединение остаётся пишущим | Остановить запись старого соединения |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha6014.cs` | Тесты возврата | Регрессионный тест с переставленным порядком двух задач |

## Public API after the change

Без изменений публичных контрактов.

## Implementation steps

Красный тест: две задачи автосохранения, первую задержать до входа в `RequestAutosaveAsync`, дождаться второй, выполнить возврат, отпустить первую — continuation содержит восстановленный мир. Затем исправление.

## Out of scope

Формат continuation.

## Invariants

Атомарная замена файла, отсутствие автосохранения при открытом бою/итогах.

## Tests

`dotnet test tests/DeepSpaceSaga.Client.Tests --filter "FullyQualifiedName~Alpha6014|FullyQualifiedName~Autosave"`.

## Definition of Done

Критерий подтверждён тестом, diff ограничен файлами Code context, результат записан в истории.

## Self-containment check

См. Code context.

## Проверка

`Alpha6014.DelayedAutosaveCannotOverwriteReturn` задержал первый запрос до завершения второго. До исправления после возврата с диска загрузился старый мир с заказом (1 ошибка из 7). После изменения `SuspendAutosaveAsync` ждёт обе записи, с диска загружается первая стоянка. Прошли 7 из 7 тестов.

TRX и логи — `D:/DeepSpaceSaga/artifacts/validation/us0101-ep60-review/20261227-214222/tk1-*`. Фильтр из раздела Tests. `git diff --cached --check` прошёл.
