---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0003-numbered-restore
title: "Прямой переход и возврат по номеру"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0051-US-0002-debug-continuation]
created: 2026-12-12T08:22:40Z
source_request: "Дать автору воспроизводимое начальное состояние любой заданной точки даже после последующих событий."
current_review: complete
revision: 2
---

# Прямой переход и возврат по номеру

## Входное техническое задание

Дать автору воспроизводимое начальное состояние любой заданной точки даже после последующих событий. [Решения и состояния](../Documentation.md).

## User story

Сценарист вводит `next N` и получает эталонное состояние этапа с заданными участниками и запасами. Он может вернуться назад или заново начать тот же этап. Переход на первую реплику возможен из разрешённого состояния, а внутри диалога переход закрыт.

## Grounding

Опорные участки текущего кода — `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:2366`. Идентичность сценария, режим ветки и новые операции задаются планом. Реализация на этой стадии не подтверждена.

## Acceptance criteria

- **AC-01.** Из разрешённого состояния переходы вперёд, назад и в тот же номер дают один эталон мира для номера. Совпадают персонажи, журнал, груз, часы, таймеры, результаты, RNG и доступные команды. Отсутствуют последствия более поздних этапов.
- **AC-02.** В новой сессии не действуют старые команды и ответы. Сравнение эталона исключает только техническую идентичность запуска, запроса и публикации. Повтор того же запроса безопасен, новый запрос на текущий номер восстанавливает исходное состояние.
- **AC-03.** Ноль, знак, дробь, переполнение, лишний аргумент, неизвестный номер и попытка смены этапа внутри диалога дают объяснение без изменений. Ошибка восстановления сохраняет предыдущий этап.

## Completion evidence

- `Ep0051Us0003Tk0001Tests.ReplayCanonicalPoint` — Из двух миров с разными расходами выполнить 1 → 3 → 1 → 1 на контрольной цепочке. Сравнить все игровые поля и следующий RNG, затем повторить с неизвестным номером и открытой репликой.
- `Ep0051Us0003Tk0002Tests.NumberSyntaxAndReturn` — Сравнить 2 → 1, 1 → 1 с разными commandId. Проверить `0`, `01`, `+1`, `-1`, `1.5`, `2147483648`, `list 1` и `1 2`. Неверный ввод сохраняет оба слота и не открывает другой экран.

## Non-goals

Без перемотки произвольных сохранений и редактирования исходной кампании.

## Dependencies

- EP-0051-US-0002-debug-continuation

## Invariants

Повторная доставка commandId не создаёт новое поколение. Явный повтор номера новой командой восстанавливает эталон.

## Approved ticket map

| Тикет | Результат | Слой | Зависимости | Критерии |
|---|---|---|---|---|
| [EP-0051-US-0003-TK-0001-replay-number](EP-0051-US-0003-TK-0001-replay-number/EP-0051-US-0003-TK-0001-replay-number.md) | Воспроизводимый исходный мир по номеру | engine | EP-0051-US-0002-TK-0004-next-console | AC-01, AC-02, AC-03 |
| [EP-0051-US-0003-TK-0002-number-command](EP-0051-US-0003-TK-0002-number-command/EP-0051-US-0003-TK-0002-number-command.md) | Строгий разбор номера и повторное открытие этапа | client | EP-0051-US-0003-TK-0001-replay-number | AC-01, AC-02, AC-03 |

## Decisions and review log

- «бой да диалог нет»
- «ты прав вопрос 2 ответ не 2 а 3 повреждения минимальные. Вопрос 3 - реализуй все варианты мне нравится»

Время записи UTC 2026-12-12T08:43:58Z. Запрос «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность планирования делегирована. Карта тикетов принята процессом epic-writer без отдельного утверждения человеком. Реализация и приёмка не проводились.

## Gaps and backlog

**A-01.** Эталон строится в изолированном мире из заданного зерна и последовательности разрешённых операций сценария. Первая реплика целевого этапа может оставаться открытой.

**G-01.** Доказательства выполнения появятся при реализации и проверке задачи. Без перемотки произвольных сохранений и редактирования исходной кампании.

## Проверка истории

AC-01…03. Проверены 1→2→1→1, полная сериализация одинаковых точек и отказ для неизвестного номера. Только ASCII без ведущих нулей, переполнения, знаков и лишних слов. Более длинный префикс проверяется на Aurora.

Проверено на `beb3c737a86f64ac487ad281d5942718776ba512` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us3-Engine — 62/62, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us3-Engine --logger trx;LogFileName=us3-Engine.trx`.
- us3-Client — 42/42, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us3-Client --logger trx;LogFileName=us3-Client.trx`.
- us3-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us3-Contracts --logger trx;LogFileName=us3-Contracts.trx`.
