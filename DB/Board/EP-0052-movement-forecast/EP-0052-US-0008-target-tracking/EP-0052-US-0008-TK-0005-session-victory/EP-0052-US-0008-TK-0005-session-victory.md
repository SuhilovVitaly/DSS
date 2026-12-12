---
epic: EP-0052-movement-forecast
story: EP-0052-US-0008-target-tracking
ticket: EP-0052-US-0008-TK-0005-session-victory
title: "Сравнить исход с тем же правилом самоликвидации противника"
stage: implemented
layer: engine
depends_on: [EP-0052-US-0008-TK-0001-track-contract]
files_touched: 1
serves: [AC1, AC2, AC3, AC4]
created: 2026-12-12T21:05:31Z
revision: 1
---

# Сравнить исход с тем же правилом самоликвидации противника

## Why

Как пилот, я могу осознанно пропустить доступный выстрел ради сопровождения выбранного противника. Если я удержал эту цель, то на следующем ходу я получаю бонус к точности против неё. Я вижу накопленный бонус и заранее узнаю, какой манёвр его сорвёт.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0008-target-tracking.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/SessionTests.cs | стр. 12 · public sealed class SessionTests | Сравнить исход с тем же правилом самоликвидации противника |

## Public API after the change

Сравнить исход с тем же правилом самоликвидации противника. Внешние изменения ограничены перечисленными контрактами.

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

SessionTests.CompleteSeedOneThroughEngineApiMatchesNewDirectRules. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.

## Воспроизведение

R/us8Engine.trx, 9e138f42e, 59/61. Обе ветки seed 1. В базе TacticalBattleSession устанавливает SelfDestructEnemySide, эталонная сессия не устанавливает, поэтому различается причина поражения.

## Исполнение

Обе ветки ввода сверяются со всей сериализованной проекцией при одинаковом действующем правиле потери крыла. Release build, scoped format и diff проверены. Тесты NOT RUN до проверки US-0008.

Статус после публикации см. [реестр](../../Tickets.md). us8fixClient.trx, PASS. Виза открыта.
