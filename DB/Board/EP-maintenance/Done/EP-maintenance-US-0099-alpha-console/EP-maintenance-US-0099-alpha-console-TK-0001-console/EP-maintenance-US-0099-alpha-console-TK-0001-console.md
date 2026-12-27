---
epic: EP-maintenance
story: EP-maintenance-US-0099-alpha-console
ticket: EP-maintenance-US-0099-alpha-console-TK-0001-console
stage: done
layer: client
depends_on: []
files_touched: 5
serves: ["AC-01"]
---
# Открыть консоль и передавать отладочные команды

[История](../EP-maintenance-US-0099-alpha-console.md) · [Исходное решение EP-0057](../../../../EP-0057-alpha-build/Documentation.md)

## Why

Запрос игрока отменяет запрет консольных команд закрытой альфы.

## Decisions

Ctrl+Alt+P открывает консоль в альфе и рабочей сборке. Удержание не переключает её повторно. Команды debug.* и боевые команды проходят через сессию. Публичная Demo закрыта.

## Assumptions

Остальные ограничения альфы сохраняются.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/PublicDemoProfile.cs` | Правило EP-0057 | Открыть консоль и передавать отладочные команды |
| `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs` | Правило EP-0057 | Открыть консоль и передавать отладочные команды |
| `src/DeepSpaceSaga.Client/GameSessionHandle.cs` | Правило EP-0057 | Открыть консоль и передавать отладочные команды |
| `src/DeepSpaceSaga.Client/GameSessionHandle.TacticalBattle.cs` | Правило EP-0057 | Открыть консоль и передавать отладочные команды |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5721.cs` | Правило EP-0057 | Открыть консоль и передавать отладочные команды |

## Public API after the change

Существующий интерфейс команд сохраняется.

## Implementation steps

Открыть консоль и передавать отладочные команды. Проверить по AC-01 истории.

## Out of scope

Песочница, панель настройки двигателей и выбор кампании.

## Invariants

Сценарий aurora/2, отдельный профиль и изоляция обычного продолжения.

## Tests

Alpha5721, DebugConsoleControllerTests, DebugDestroyFlowTests. Проверка Release, лимит 300000 мс на процесс тестов.

## Definition of Done

Критерий подтверждён, проверен diff, результаты записаны в истории.

## Self-containment check

См. перечень файлов и требуемое поведение выше.

## Проверка

Выполнено. [Результаты и пути к доказательствам](../EP-maintenance-US-0099-alpha-console.md#completion-evidence).
