---
epic: EP-0049-aurora-sabotage
story: EP-0049-US-0004-captain-survives
title: "Капитан остаётся один на шаттле"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0049-US-0003-sabotage-scene, EP-0047-US-0002-shuttle-capacity, EP-0047-US-0005-shuttle-controls, EP-0048-US-0003-shuttle-approach]
created: 2026-12-12T08:10:55Z
source_request: "После подтверждения последней реплики передать управление шаттлом в районе катастрофы без ложного поражения."
current_review: complete
revision: 2
---

# Капитан остаётся один на шаттле

## Входное техническое задание

После подтверждения последней реплики передать управление шаттлом в районе катастрофы без ложного поражения. [Решения и основания](../Documentation.md).

## User story

Капитан остаётся единственным выжившим, старый корабль, экипаж, пленный, груз, вся добыча и оснащение потеряны. Игрок на карте видит свой шаттл на паузе и цель долететь до станции. Координаты аванпоста и история произошедшего сохранены.

## Acceptance criteria

- **AC-01** После escape ровно один новый корабль под управлением игрока в точке события, старый недоступен. Нет экрана поражения или нового доклада. Переносится прежний капитан, деньги равны нулю, остальные потери зарегистрированы однократно.
- **AC-02** Одно свободное кресло, два пустых контейнера по 500 кг, 12 отдельных пайков, 125 кг топлива. Камера и первый приказ относятся к шаттлу. Старые команды не затрагивают его. Маркер станции остаётся единственной основной целью.
- **AC-03** Загрузка перед финальным выбором, после него и повтор команды не дублируют потери, запасы или корабль. Обычная гибель носителя не открывает спасение. В штатном контрольном полёте первый вход в зону наступает за 40 с на 100×, при отклонении носителя сохраняется достижимость.

## Completion evidence

Сопоставить два сохранения по сторонам последнего выбора и первую принятую команду. Проверить невозможность управления потерянным кораблём, пройти контрольный путь из реальной точки.

- `Ep0049Us0004Tk0001Tests.AtomicSwap` · AC-01, AC-02 · Потерять одного пилота до спасения и перенести только живого капитана. Сверить уникальные потери, состав судна, журнал, ноль токенов. Сбой построения сохраняет escape, повтор не удваивает потери.
- `Ep0049Us0004Tk0002Tests.LoadAfterTransfer` · AC-01, AC-02, AC-03 · Загрузить на первом и последнем кадре, сразу после передачи и в полёте с расходом. Повтор команды не перезаполняет бак. Несовместимый объект, второй капитан или незакрытая добыча отклоняются до замены.
- `Ep0049Us0004Tk0003Tests.OneExit` · AC-01, AC-03 · Валидировать один выход после escape в rescued. Повторное событие не создаёт новый узел, из поражения переход отсутствует.
- `Ep0049Us0004Tk0004Tests.FirstOrder` · AC-01, AC-02, AC-03 · Применить поздний снимок носителя после смены ID. На карте сохраняется шаттл, пауза, доступен первый приказ к базе. Смена курса и загрузка не вызывают повторного перехода.

## Non-goals

Экономика после прибытия, назначение следующего экипажа, распространение спасения на прочие бои.

## Invariants

Движок собирает кандидат целиком до единственной публикации. События боя и катастрофы имеют разные ключи. Новое судно имеет другой ObjectId, начальный курс и скорость определяются EP-0048. Отложенная цель остаётся в журнале. Прежние сессии Demo и публичная сборка сохраняют свои правила. Повторная доставка команды или загрузка не дублирует последствий.

## Dependencies

- EP-0049-US-0003-sabotage-scene — Десять секунд движения и диверсия.
- EP-0047-US-0002-shuttle-capacity — состав и управление шаттлом.
- EP-0047-US-0005-shuttle-controls — состав и управление шаттлом.
- EP-0048-US-0003-shuttle-approach — отдельный мир и профиль полёта.

## Approved ticket map

| ID | Title | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0049-US-0004-TK-0001-swap-ship](EP-0049-US-0004-TK-0001-swap-ship/EP-0049-US-0004-TK-0001-swap-ship.md) | Подготовить смену корабля и потери | engine | EP-0049-US-0003-TK-0005-scene-view, EP-0047-US-0002-TK-0004-summary, EP-0047-US-0005-TK-0003-shuttle-check, EP-0048-US-0003-TK-0004-measure | AC-01, AC-02 |
| [EP-0049-US-0004-TK-0002-rescue-load](EP-0049-US-0004-TK-0002-rescue-load/EP-0049-US-0004-TK-0002-rescue-load.md) | Восстановить состояние без живого пленника | engine | EP-0049-US-0004-TK-0001-swap-ship | AC-01, AC-02, AC-03 |
| [EP-0049-US-0004-TK-0003-rescue-node](EP-0049-US-0004-TK-0003-rescue-node/EP-0049-US-0004-TK-0003-rescue-node.md) | Активировать штатную передачу после сцены | content-data | EP-0049-US-0004-TK-0002-rescue-load | AC-01, AC-03 |
| [EP-0049-US-0004-TK-0004-camera-reset](EP-0049-US-0004-TK-0004-camera-reset/EP-0049-US-0004-TK-0004-camera-reset.md) | Передать камеру и ввод шаттлу | client | EP-0049-US-0004-TK-0003-rescue-node | AC-01, AC-02, AC-03 |
| [EP-0049-US-0004-TK-0005-map-order](EP-0049-US-0004-TK-0005-map-order/EP-0049-US-0004-TK-0005-map-order.md) | Устранить привязку приказов к прежнему двигателю | client | EP-0049-US-0004-TK-0004-camera-reset | AC-02 |

## Gaps and backlog

A-4 · Движок собирает кандидат целиком до единственной публикации. События боя и катастрофы имеют разные ключи. Новое судно имеет другой ObjectId, начальный курс и скорость определяются EP-0048. Отложенная цель остаётся в журнале.

G-4 · Проверки из Completion evidence ожидают реализации. За границами истории остаются следующие темы. Экономика после прибытия, назначение следующего экипажа, распространение спасения на прочие бои.

## Review log

Поручение от владельца, время записи UTC 2026-12-12T08:43:25Z — «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность плана определена по делегированному поручению. Отдельного согласования карточек, реализации и приёмки не было.

- D-3 · «12 пайков в отдельном аварийном запасе. Оба грузовых контейнера полностью свободны, потребуется новое правило хранения.»
- D-12 · «Сразу после взрыва. Капитан получает управление шаттлом и цель долететь до базы.»

## Проверка истории

Проверены однократная смена корабля и мемориал, расход после передачи и отказ повреждённому сохранению, поздний снимок, доступность первого приказа и достижение радиуса через 40 секунд на 100×. Нативная смена окон остаётся оператору.

Проверено на `06da23501f7627ecfa6487c2fadb14e693b3daa0` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4-Engine — 46/46, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4-Engine --logger trx;LogFileName=us4-Engine.trx`.
- us4-Client — 44/44, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4-Client --logger trx;LogFileName=us4-Client.trx`.
- us4-Contracts — 3/3, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4-Contracts --logger trx;LogFileName=us4-Contracts.trx`.

Исправление добавлено после 1aaa1bca.

## Проверка истории

Повтор после ревью. Проверены первый приказ реальному двигателю шаттла, поздний снимок носителя и оба направления к станции. При незавершённой записи новые приказы недоступны, Esc оставляет путь к повтору.

Проверено на `ec9d2baffd7265c09d28a108bef0544e8bcc9ba1` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4b-Engine — 51/51, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043|FullyQualifiedName~Ep0047|FullyQualifiedName~Ep0050Us0006 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4b-Engine --logger trx;LogFileName=us4b-Engine.trx`.
- us4b-Client — 49/49, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4b-Client --logger trx;LogFileName=us4b-Client.trx`.
- us4b-Contracts — 4/4, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0049/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0049\20261212-01a2697f\us4b-Contracts --logger trx;LogFileName=us4b-Contracts.trx`.
