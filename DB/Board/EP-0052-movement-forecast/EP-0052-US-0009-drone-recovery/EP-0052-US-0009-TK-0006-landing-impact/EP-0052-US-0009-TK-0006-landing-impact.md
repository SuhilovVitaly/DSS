---
epic: EP-0052-movement-forecast
story: EP-0052-US-0009-drone-recovery
ticket: EP-0052-US-0009-TK-0006-landing-impact
title: "Сохранить точку попадания до посадки и подпись состояния после неё"
stage: implemented
layer: engine, client
depends_on: [EP-0052-US-0009-TK-0002-land-wing]
files_touched: 5
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T21:32:54Z
revision: 1
---

# Сохранить точку попадания до посадки и подпись состояния после неё

## Why

Как командир, я выбираю возврат повреждённого дрона и веду его обычными манёврами к родному носителю. Пока дрон возвращается, он уязвим и может только защищаться в фазе огня. После залпа я вижу, принят ли дрон на борт, и не могу повторно выпустить его в том же бою.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0009-drone-recovery.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs | стр. 7 · internal sealed record TacticalCandidate(TacticalUnit Target, double D | Сохранить точку попадания до посадки и подпись состояния после неё |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs | стр. 8 · internal static class TacticalBattleSnapshotBuilder | Сохранить точку попадания до посадки и подпись состояния после неё |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0009Tk0003Tests.cs | стр. 6 · public class Ep0052Us0009Tk0003Tests | Сохранить точку попадания до посадки и подпись состояния после неё |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleForecastTab.cs | стр. 12 · internal sealed class TacticalBattleForecastTab | Сохранить точку попадания до посадки и подпись состояния после неё |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0009Tk0005Tests.cs | стр. 8 · public class Ep0052Us0009Tk0005Tests | Сохранить точку попадания до посадки и подпись состояния после неё |

## Public API after the change

Сохранить точку попадания до посадки и подпись состояния после неё. Внешние изменения ограничены перечисленными контрактами.

## Implementation steps

- AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 — ReturnWire, RecoveredState. Сравнить старый пакет, три состояния намерения, сериализацию и повтор после загрузки результата.
- AC-01, AC-04, AC-05, AC-06, AC-07 — LandingBoundary, PersistentWing. Применить к двум носителям, проверить 29,99/30/30,01, пролёт через зону, уничтожение до посадки, посадку группы и D12.
- AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 — ReturnAtomic, DefenseOnly, ReturnCampaign. Проверить отказ для здорового, чужого, недоступного носителя и ошибочной строки без расходов. Пройти начало, продление, отмену и повтор команды.
- AC-01, AC-02, AC-03, AC-04, AC-06 — ReturnDraft, LastWingWarning. Проверить изменение только флага, перенос при правках движения, отмену, сброс при отказе и блокировку по состоянию.
- AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 — RecoveryScene, RecoveredResults. Проверить радиус, номер носителя, уязвимость до конца очереди, доступные защитные действия и отключение до посадки.

## Out of scope

Не менять тактику ИИ, каталог базового урона и формат активной сессии.

## Invariants

EngineRequirements.md § Тактический бой. Расчёт по открытым данным, без изменения RNG просмотром. Повтор команды не повторяет последствия.

## Tests

Ep0052Us0009Tk0003Tests, Ep0052Us0009Tk0005Tests. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.

## Воспроизведение

Ревью P1 и P2. Дрон принимает огонь в 30 единицах от центра и садится. После посадки снимок выстрела обращался к текущей позиции, а вкладка к отсутствующему ключу Recovered.

## Исполнение

Позиции фиксируются при выстреле до перемещения в центр носителя. Для принятого дрона выводится штатная подпись Command.OnBoard в RU/EN. Регрессия проверяет расстояние ровно 30. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0009.

Проверка истории PASS на 212ae058f53df5229ed95bb700d0f29bf4cb5477 · [реестр](../../Tickets.md).
