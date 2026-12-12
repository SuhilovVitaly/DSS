---
epic: EP-0052-movement-forecast
story: EP-0052-US-0005-salvo-outcomes
ticket: EP-0052-US-0005-TK-0009-playback-visibility
title: "Открывать цели при запуске, причины пропуска и результаты по достижении шага"
stage: implemented
layer: client
depends_on: [EP-0052-US-0005-TK-0005-outcome-card]
files_touched: 9
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T21:38:11Z
revision: 1
---

# Открывать цели при запуске, причины пропуска и результаты по достижении шага

## Why

Как командир, я сравниваю вероятность того, что цель останется в строю, будет отключена с уцелевшим корпусом или уничтожена. Я вижу, как меняется прогноз при добавлении и снятии стрелков. Это помогает решить, насколько важны трофеи и сохранение цели.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0005-salvo-outcomes.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleResults.cs | стр. 8 · public sealed record TacticalShotFlight(TacticalShotSnapshot Shot, int | Открывать цели при запуске, причины пропуска и результаты по достижении шага |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardModel.cs | стр. 8 · internal sealed record PilotStat(string Kind, string Label, string Val | Открывать цели при запуске, причины пропуска и результаты по достижении шага |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardSalvoBlock.cs | стр. 7 · internal static class PilotCardSalvoBlock | Открывать цели при запуске, причины пропуска и результаты по достижении шага |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.Salvo.cs | стр. 8 · internal sealed partial class PhasePanel | Открывать цели при запуске, причины пропуска и результаты по достижении шага |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleForecastTab.cs | стр. 12 · internal sealed class TacticalBattleForecastTab | Открывать цели при запуске, причины пропуска и результаты по достижении шага |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.cs | стр. 10 · internal static partial class TacticalBattleMapRenderer | Открывать цели при запуске, причины пропуска и результаты по достижении шага |
| src/DeepSpaceSaga.Client/Data/Locale/Russian.json | стр. 140 · "TacticalBattle.Panel.FlightTitle": "ОГОНЬ", | Открывать цели при запуске, причины пропуска и результаты по достижении шага |
| src/DeepSpaceSaga.Client/Data/Locale/English.json | стр. 140 · "TacticalBattle.Panel.FlightTitle": "FIRE", | Открывать цели при запуске, причины пропуска и результаты по достижении шага |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/ResultsPhaseTests.cs | стр. 11 · public sealed partial class ResultsPhaseTests | Открывать цели при запуске, причины пропуска и результаты по достижении шага |

## Public API after the change

Открывать цели при запуске, причины пропуска и результаты по достижении шага. Внешние изменения ограничены перечисленными контрактами.

## Implementation steps

- AC-01, AC-02, AC-03, AC-04, AC-05, AC-07 — ThreeStates, QueueOracle. Проверить границы 0, 1, 12, 13 для 40 и 16, 17 для 55. Для носителя два исхода.
- AC-01, AC-06, AC-07 — RulesRoundTrip, LegacyForecast. Перенести набор параметров и флаг через JSON в обе стороны, проверить значения и сохранность прочих полей.
- AC-01, AC-02, AC-04, AC-06, AC-07 — ForecastValues, OutcomeLabels, CommandLocales, CommandReasons. Проверить точный набор полей, положительные множители, диапазоны, присутствие в сборке и неизменные базовые диапазоны всех пяти моделей.
- AC-01, AC-06, AC-07 — RejectBadTuning, PublishModifiers. Испорченный и неполный объект, неверные единицы и неизвестный ключ отвергаются. Исходный каталог и состояние боя не изменяются.
- AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 — CardOutcomes, PlanInvalidation. Сверить границы корпуса, броню, две очереди из AC и сумму подписей 100%. Проверить оба вида карточки и носитель.

## Out of scope

Не менять тактику ИИ, каталог базового урона и формат активной сессии.

## Invariants

EngineRequirements.md § Тактический бой. Расчёт по открытым данным, без изменения RNG просмотром. Повтор команды не повторяет последствия.

## Tests

ResultsPhaseTests, ForecastTabTests, PhaseSalvoTests, PilotCardSalvoBlockTests, TabletopSalvoTests. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.

## Воспроизведение

P1. До первого попадания карточки и вкладка показывали ещё не достигнутые пропуски и выстрелы. Проверить задержку перед стартом, первый полёт, пропуск вследствие заклинивания, дальнейший выстрел и повтор.

## Исполнение

Планировщик хранит полный список полётов для отрисовки. Для текста и карточек доступны запущенные, для снимка и лога только завершённые события. До запуска показываем ожидание, прогресс по открытой очереди инициативы. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0005.

Проверка истории PASS на da1eac7e200f37410c98e70168848569507babc1 · [реестр](../../Tickets.md).
