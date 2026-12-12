---
epic: EP-0052-movement-forecast
story: EP-0052-US-0005-salvo-outcomes
ticket: EP-0052-US-0005-TK-0010-visible-launch-count
title: "Сохранить стабильный статус и проверить проценты каждого запуска"
stage: implemented
layer: client
depends_on: [EP-0052-US-0005-TK-0009-playback-visibility]
files_touched: 7
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T21:40:31Z
revision: 1
---

# Сохранить стабильный статус и проверить проценты каждого запуска

## Why

Как командир, я сравниваю вероятность того, что цель останется в строю, будет отключена с уцелевшим корпусом или уничтожена. Я вижу, как меняется прогноз при добавлении и снятии стрелков. Это помогает решить, насколько важны трофеи и сохранение цели.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0005-salvo-outcomes.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.Salvo.cs | стр. 8 · internal sealed partial class PhasePanel | Сохранить стабильный статус и проверить проценты каждого запуска |
| src/DeepSpaceSaga.Client/Data/Locale/Russian.json | стр. 140 · "TacticalBattle.Panel.FlightTitle": "ОГОНЬ", | Сохранить стабильный статус и проверить проценты каждого запуска |
| src/DeepSpaceSaga.Client/Data/Locale/English.json | стр. 140 · "TacticalBattle.Panel.FlightTitle": "FIRE", | Сохранить стабильный статус и проверить проценты каждого запуска |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PhaseSalvoTests.cs | стр. 11 · public sealed class PhaseSalvoTests | Сохранить стабильный статус и проверить проценты каждого запуска |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/ResultsPhaseTests.Anomalies.cs | стр. 9 · public sealed partial class ResultsPhaseTests | Сохранить стабильный статус и проверить проценты каждого запуска |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/ResultsPhaseTests.Decoys.cs | стр. 11 · public sealed partial class ResultsPhaseTests | Сохранить стабильный статус и проверить проценты каждого запуска |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/View/Ep0019Acceptance.cs | стр. 9 · public sealed partial class Ep0019ViewTests | Сохранить стабильный статус и проверить проценты каждого запуска |

## Public API after the change

Сохранить стабильный статус и проверить проценты каждого запуска. Внешние изменения ограничены перечисленными контрактами.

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

PhaseSalvoTests, ResultsPhaseTests. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.

## Воспроизведение

R/review5Client.trx. Новый знаменатель по числу участников меняет область действий. Старый знаменатель по числу фактических выстрелов и будущие проценты раскрывали ещё не достигнутые решения. Оставить номер текущего выстрела и проверять каждый шанс по часам воспроизведения.

## Исполнение

Счётчик показывает только текущий выстрел. Пиксельная проверка области действий не менялась. Добавлены проверки ловушки до и после запуска. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0005.

Проверка истории PASS на da1eac7e200f37410c98e70168848569507babc1 · [реестр](../../Tickets.md).
