---
epic: EP-0051-scenario-debug-points
story: EP-0051-US-0004-skip-ambush
title: "Пропуск боя с одним доступным пленным"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0051-US-0003-numbered-restore, EP-0049-US-0001-android-captive, EP-0049-US-0005-ambush-defeat]
created: 2026-12-12T08:22:40Z
source_request: "Из любого стабильного хода первой засады попасть в одинаковые результаты и продолжить без повторного боя."
current_review: complete
revision: 2
---

# Пропуск боя с одним доступным пленным

## Входное техническое задание

Из любого стабильного хода первой засады попасть в одинаковые результаты и продолжить без повторного боя. [Решения и состояния](../Documentation.md).

## User story

Во время засады `next` и `next 1` открывают результат заданной победы с небольшим повреждением носителя. При разных фактических потерях состав своего крыла одинаков. Все вражеские дроны уничтожены, один андроид доступен в капсуле для ареста.

## Grounding

Опорные участки текущего кода — `src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSession.cs:185`, `src/DeepSpaceSaga.Engine/SimulationEngine.BattleResults.cs:73`, `src/DeepSpaceSaga.Engine/SimulationEngine.BattleLoot.cs:74`, `src/DeepSpaceSaga.Engine.LocalClient/LocalGameSessionConnection.cs:21`, `src/DeepSpaceSaga.Client/UI/SkiaWindow.cs:953`. Идентичность сценария, режим ветки и новые операции задаются планом. Реализация на этой стадии не подтверждена.

## Acceptance criteria

- **AC-01.** В начале засады и после разных потерь команды next и next 1 дают одинаковый итог. Собственный корпус потерял 1 HP, без отказов. Четыре пилота и дрона сохранены, израсходована одна единица боезапаса каждого дрона. Других своих потерь нет.
- **AC-02.** Вражеские дроны уничтожены, доступен один живой андроид в капсуле. Он ещё не пленник, выход закрыт. Арест, закрытие результатов и загрузка сохраняют выбранную личность. Добыча, опыт и потери применяются единожды.
- **AC-03.** Переход из активного боя в точку 1 или прямо в разрешённую более позднюю точку не сериализует бой. Ошибка сохраняет активный ход, запоздалый старый исход ничего не меняет. Завершённое поражение и посторонний бой не превращаются в победу.

## Completion evidence

- `Ep0051Us0004Tk0001Tests.VictoryWithOnePod` — Сравнить начало и ход с потерями. Для стартового 400 HP и 12/12/6/6 получить 399 HP и 11/11/5/5, все свои живы, арест доступен только у капсулы. Пройти арест и повторную загрузку. Обычный исход не изменился.
- `Ep0051Us0004Tk0002Tests.JumpFromActiveEncounter` — В реальном локальном соединении из двух состояний активного боя открыть 1 и поздний этап. Смоделировать позднее завершение хода, повтор результата и отказ записи. Сверить старый ход при ошибке, один settlement и отсутствие записи в обычный слот.
- `Ep0051Us0004Tk0003Tests.BattleInputAndRecovery` — Проверить занятый ход и свободные фазы подготовки после старта хода, результат с арестом и первый кадр более поздней сцены. Убедиться, что при ошибке старый ход управляем и kill all не изменён.

## Non-goals

Без изменения kill all, обычной победы, наград и правил других сражений.

## Dependencies

- EP-0051-US-0003-numbered-restore
- EP-0049-US-0001-android-captive
- EP-0049-US-0005-ambush-defeat

## Invariants

Запрещено записывать активный тактический бой. Публикуются только стабильные результаты отдельной завершённой сессии.

## Approved ticket map

| Тикет | Результат | Слой | Зависимости | Критерии |
|---|---|---|---|---|
| [EP-0051-US-0004-TK-0001-fixed-victory](EP-0051-US-0004-TK-0001-fixed-victory/EP-0051-US-0004-TK-0001-fixed-victory.md) | Фиксированная победа в изолированной засаде | engine | EP-0051-US-0003-TK-0002-number-command, EP-0049-US-0001-TK-0003-captive-view, EP-0049-US-0005-TK-0004-loss-screen | AC-01, AC-02 |
| [EP-0051-US-0004-TK-0002-battle-transition](EP-0051-US-0004-TK-0002-battle-transition/EP-0051-US-0004-TK-0002-battle-transition.md) | Переход из боя без сохранения временной сессии | local-client | EP-0051-US-0004-TK-0001-fixed-victory | AC-01, AC-02, AC-03 |
| [EP-0051-US-0004-TK-0003-battle-console](EP-0051-US-0004-TK-0003-battle-console/EP-0051-US-0004-TK-0003-battle-console.md) | Вход в результаты из тактического экрана | client | EP-0051-US-0004-TK-0002-battle-transition | AC-01, AC-02, AC-03 |

## Decisions and review log

- «первый бой. я не хочу каждый раз его проходить. в сценарии должна быть команда некст для консоли которая доводит сценарий до новой точки. в нашем случае первый некст - все дроны врага уничтожены доступен 1 пленный. Эти точки сценария нужно продумать и хранить в сценарии»
- «ты прав вопрос 2 ответ не 2 а 3 повреждения минимальные. Вопрос 3 - реализуй все варианты мне нравится»
- «Любого одного из выживших. Все пилоты в этой засаде — андроиды, сцена учитывает выбор.»
- «Закончить прохождение с возможностью загрузки или новой игры.»

Время записи UTC 2026-12-12T08:43:58Z. Запрос «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Готовность планирования делегирована. Карта тикетов принята процессом epic-writer без отдельного утверждения человеком. Реализация и приёмка не проводились.

## Gaps and backlog

**A-01.** Сценарий задаёт урон и расход относительно стартового состава. При изменении состава валидация рецепта требует обновления эталона.

**G-01.** Доказательства выполнения появятся при реализации и проверке задачи. Без изменения kill all, обычной победы, наград и правил других сражений.

## Проверка истории

AC-01…03. Эталон 399 HP и 11/11/5/5, один незахваченный пилот из капсулы после загрузки. Неверная ревизия не записывает активный бой, проверены 16 комбинаций допуска. Переход из боя до позднего номера покрывается каталогом US5.

Проверено на `2df3e1a99d88f1ecc6435f72eef87a6d42e6c556` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us4-Engine — 64/64, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0050|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0048Us0003|FullyQualifiedName~DemoEp0043 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us4-Engine --logger trx;LogFileName=us4-Engine.trx`.
- us4-Client — 43/43, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~DebugCommandCatalog|FullyQualifiedName~DebugConsoleController|FullyQualifiedName~Ep0048Us0001 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us4-Client --logger trx;LogFileName=us4-Client.trx`.
- us4-Contracts — 5/5, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0051/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0051|FullyQualifiedName~Ep0049|FullyQualifiedName~Ep0050 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0051\20261212-01a2697f\us4-Contracts --logger trx;LogFileName=us4-Contracts.trx`.
