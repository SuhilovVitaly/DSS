---
epic: EP-0052-movement-forecast
story: EP-0052-US-0008-target-tracking
ticket: EP-0052-US-0008-TK-0006-replay-fixture
title: "Сверить повтор залпа с текущей сценой Ep0019"
stage: implemented
layer: client
depends_on: [EP-0052-US-0008-TK-0004-track-replay]
files_touched: 2
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T21:06:07Z
revision: 1
---

# Сверить повтор залпа с текущей сценой Ep0019

## Why

Как пилот, я могу осознанно пропустить доступный выстрел ради сопровождения выбранного противника. Если я удержал эту цель, то на следующем ходу я получаю бонус к точности против неё. Я вижу накопленный бонус и заранее узнаю, какой манёвр его сорвёт.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0008-target-tracking.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PilotCardSalvoBlockTests.cs | стр. 9 · public sealed class PilotCardSalvoBlockTests | Сверить повтор залпа с текущей сценой Ep0019 |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PhaseSalvoTests.cs | стр. 11 · public sealed class PhaseSalvoTests | Сверить повтор залпа с текущей сценой Ep0019 |

## Public API after the change

Сверить повтор залпа с текущей сценой Ep0019. Внешние изменения ограничены перечисленными контрактами.

## Implementation steps

- AC-01, AC-02, AC-03, AC-04 — TrackRoundTrip, TrackBreak. Сериализовать цель с Track и ловушкой, обычное воздержание и старый запрос.
- AC-01, AC-02, AC-03, AC-04 — TrackTurns, BreakMatrix. Явные последовательные ходы дают 10/20/20, без торпеды. Удержание ловушки корректно, другая цель и другой стрелок бонус не наследуют.
- AC-01, AC-02, AC-03, AC-04 — TrackDraft, MaxBonus. Просмотр, смена дрона и отмена не меняют подтверждённый бонус. Сопровождение не рисует план выстрела.
- AC-01, AC-02, AC-03, AC-04 — TrackingIsNotShot, TrackReplay. Проверить отсутствие лишнего выстрела, расхода и ленты при сопровождении, в том числе вместе с ловушкой.

## Out of scope

Не менять тактику ИИ, каталог базового урона и формат активной сессии.

## Invariants

EngineRequirements.md § Тактический бой. Расчёт по открытым данным, без изменения RNG просмотром. Повтор команды не повторяет последствия.

## Tests

PilotCardSalvoBlockTests,PhaseSalvoTests. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.

## Воспроизведение

9e138f42e, R/us8Client.trx 28/31. Ep0019Acceptance фиксирует пять выстрелов и ID по слоту. При текущей ширине три строки факторов дают 95. Сохраняем точные проверки геометрии, попаданий и повторов.

## Исполнение

Проверка реальных слотов, третей строки факторов, пяти выстрелов и трёх попаданий. Ревизия до и после replay должна совпадать. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0008.

Проверка US-0008 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
