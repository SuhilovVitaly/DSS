---
epic: EP-0052-movement-forecast
story: EP-0052-US-0008-target-tracking
ticket: EP-0052-US-0008-TK-0007-tracking-preview
title: "Учитывать серию при движении и показывать смену цели"
stage: implemented
layer: client
depends_on: [EP-0052-US-0008-TK-0004-track-replay]
files_touched: 3
serves: [AC-01, AC-02, AC-03, AC-04]
created: 2026-12-12T21:36:42Z
revision: 1
---

# Учитывать серию при движении и показывать смену цели

## Why

Как пилот, я могу осознанно пропустить доступный выстрел ради сопровождения выбранного противника. Если я удержал эту цель, то на следующем ходу я получаю бонус к точности против неё. Я вижу накопленный бонус и заранее узнаю, какой манёвр его сорвёт.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0008-target-tracking.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs | стр. 11 · internal static class MovementContacts | Учитывать серию при движении и показывать смену цели |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleForecastTab.cs | стр. 12 · internal sealed class TacticalBattleForecastTab | Учитывать серию при движении и показывать смену цели |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0008Tk0004Tests.cs | стр. 7 · public class Ep0052Us0008Tk0004Tests | Учитывать серию при движении и показывать смену цели |

## Public API after the change

Учитывать серию при движении и показывать смену цели. Внешние изменения ограничены перечисленными контрактами.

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

Ep0052Us0008Tk0004Tests. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.

## Воспроизведение

Два P2. При сопровождении карточка и вкладка не прибавляли 10 или 20 п.п. до clamp. Причина смены цели не показывалась рядом с новой серией.

## Исполнение

Проверяется точное совпадение ID и предел поворота по модулю. Во входящем прямом варианте поворот нулевой. Бонус входит в общую формулу до clamp и поглощения. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0008.

Проверка истории PASS на 77026d52408b2dd24c220a438b9018b32c028fce · [реестр](../../Tickets.md).
