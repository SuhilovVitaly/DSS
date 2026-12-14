---
epic: EP-0052-movement-forecast
story: EP-0052-US-0005-salvo-outcomes
ticket: EP-0052-US-0005-TK-0008-three-targets
title: "Сверить три строки целей из seed1"
stage: implemented
layer: client
depends_on: [EP-0052-US-0005-TK-0005-outcome-card]
files_touched: 1
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T20:48:30Z
revision: 1
---

# Сверить три строки целей из seed1

## Why

Как командир, я сравниваю вероятность того, что цель останется в строю, будет отключена с уцелевшим корпусом или уничтожена. Я вижу, как меняется прогноз при добавлении и снятии стрелков. Это помогает решить, насколько важны трофеи и сохранение цели.

## Decisions

[Условия и дословные решения D1–D12](../../Documentation.md#review-log). План автоматический по поручению исполнения эпика.

## Assumptions

Расширение перечня по §3 EpicExecutionPrompt для согласованного изменения поведения, обеих локалей и проверки в одном рабочем пути при необходимости. Допущения взяты из [истории](../EP-0052-US-0005-salvo-outcomes.md).

## Code context

| File | Current state | Allowed change |
|---|---|---|
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/PilotCardFireBlockTests.cs | стр. 10 · public sealed class PilotCardFireBlockTests | Сверить три строки целей из seed1 |

## Public API after the change

Сверить три строки целей из seed1. Внешние изменения ограничены перечисленными контрактами.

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

PilotCardFireBlockTests. Команды, лимит и пути в [реестре](../../Tickets.md). NOT RUN до публикации истории.

## Definition of Done

Проверены AC, состав diff и применимые build/format, есть отдельная публикация, проверка и ревью истории.

## Self-containment check

Входы описаны в Code context, наблюдаемые границы приведены выше. Ручной осмотр выполняет оператор.

## Воспроизведение

R/us5fixClient.trx · 20/21. На d33b15b82 после исправления ID проверка высоты выявила третью цель Таг-3 перед Таг-5 и Таг-6 (исходный battle-data-seed1.txt, Turn 4, DRN-PLAYER-02). Сдвиг ещё 20 единиц и 30 пикселей.

## Исполнение

Зафиксированы все три цели с точными координатами и количеством команд. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0005.

Проверка US-0005 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
