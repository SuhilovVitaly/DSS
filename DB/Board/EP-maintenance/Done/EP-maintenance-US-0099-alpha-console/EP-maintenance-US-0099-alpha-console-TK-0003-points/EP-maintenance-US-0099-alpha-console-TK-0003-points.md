---
epic: EP-maintenance
story: EP-maintenance-US-0099-alpha-console
ticket: EP-maintenance-US-0099-alpha-console-TK-0003-points
stage: done
layer: client
depends_on: ["EP-maintenance-US-0099-alpha-console-TK-0002-next"]
files_touched: 5
serves: ["AC-03"]
---
# Доставить и загрузить каталог точек Aurora v2

[История](../EP-maintenance-US-0099-alpha-console.md) · [Исходное решение EP-0057](../../../../EP-0057-alpha-build/Documentation.md)

## Why

Запрос игрока отменяет запрет консольных команд закрытой альфы.

## Decisions

Альфа содержит только точки Aurora v2. Список и переход доступны в сессии, обычный мир изолирован.

## Assumptions

Остальные ограничения альфы сохраняются.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| `src/DeepSpaceSaga.Client/AuroraAlpha.targets` | Правило EP-0057 | Доставить и загрузить каталог точек Aurora v2 |
| `src/DeepSpaceSaga.Client/Program.cs` | Правило EP-0057 | Доставить и загрузить каталог точек Aurora v2 |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5711.cs` | Правило EP-0057 | Доставить и загрузить каталог точек Aurora v2 |
| `tests/DeepSpaceSaga.Client.Tests/Alpha/Alpha5721.cs` | Правило EP-0057 | Доставить и загрузить каталог точек Aurora v2 |
| `tests/DeepSpaceSaga.Client.Tests/DebugConsole/KillDroneDebugCommandTests.cs` | Ожидается прямой выход с победой на карту | Подтвердить единственный расчёт потерь и экран результатов завершённого боя |

## Public API after the change

Существующий интерфейс команд сохраняется.

## Implementation steps

Доставить и загрузить каталог точек Aurora v2. Проверить по AC-03 истории.

## Out of scope

Песочница, панель настройки двигателей и выбор кампании.

## Invariants

Сценарий aurora/2, отдельный профиль и изоляция обычного продолжения.

## Tests

Alpha5711.OnlyChapterShips, Alpha5721.AlphaPointTransition и KillDroneDebugCommandTests.LastEnemyKillEndsBattleThenExitBattleSettlesOnce. По результату первого прогона проверено требование SkiaWindow.ExitTutorialBattleAsync и тест FinishedTutorialOpensItsRequiredResults. Завершённый бой требует экрана результатов без повторного вызова ExitTacticalBattleAsync. Проверка Release, лимит 300000 мс на процесс тестов.

## Definition of Done

Критерий подтверждён, проверен diff, результаты записаны в истории.

## Self-containment check

См. перечень файлов и требуемое поведение выше.

## Проверка

Выполнено. [Результаты и пути к доказательствам](../EP-maintenance-US-0099-alpha-console.md#completion-evidence).
