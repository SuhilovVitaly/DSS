---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0001-solo-flight
title: "Капитан управляет шаттлом один"
stage: implemented
approval_kind: delegated-planning
dependencies: []
created: 2026-12-12T08:10:55Z
source_request: "Сразу после взрыва. Капитан получает управление шаттлом и цель долететь до базы."
current_review: complete
revision: 2
---

# Капитан управляет шаттлом один

## Входное техническое задание

«Сразу после взрыва. Капитан получает управление шаттлом и цель долететь до базы.» Из [условий пролога](../Documentation.md). Время записи решения в этой редакции UTC 2026-12-12T08:41:28Z.

## User story

После потери носителя капитан управляет тесным двухместным кораблём без наёмного экипажа. На карте он узнаёт силуэт шаттла, задаёт курс, меняет его и сближается с выбранной станцией. Независимая проверка начинается на паузе из контрольного состояния.

## Grounding

`src/DeepSpaceSaga.Client/Data/Ships/ship-classes.json:3`, `src/DeepSpaceSaga.Client/Data/Modules/Engine/modules-engine.json:4`, `src/DeepSpaceSaga.Engine/SimulationEngine.cs:1732`, `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:1325`. Обоснование и ограничения каждого изменения приведены в таблицах Code context.

## Acceptance criteria

- **AC-01.** Класс ship.rescue-shuttle загружается с 60 очками корпуса и собственным двигателем без боевого оснащения. Штатный Тетрарх остаётся прежним.
- **AC-02.** Контрольный старт с капитаном без помощников даёт линейное движение к цели после снятия паузы. Вторая команда изменяет курс. Повреждённый профиль отвергается до смены мира.
- **AC-03.** Шаттл отличается от обычного маркера носителя видом сверху. Нос поворачивается вместе с курсом, масштаб и выбор цели остаются рабочими.

## Completion evidence

Сверить штатный каталог и копию в сборке. Для каждого нового ID ожидать ровно одно определение, для ship.tetrarch по-прежнему hullMax 400. В контрольном мире задать капитана с собственным CrewId, точку (0,0), 0°, 125 кг, станцию (0,−12000) и Speed0. После навигации и 1 с движения расстояние меньше на 1 км, ручной разворот меняет направление. Отклонить NaN, пустой ID, чужую роль, заправку <0 и >150. Сравнить растровые кадры при 0° и 90° на двух масштабах и при повторном открытии демо. Проверить разницу масок маркеров, ориентацию носа и сохранность рамки выбора.

## Non-goals

Сюжетная замена корабля и сохранение «После спасения» принадлежат EP-0049. Нового пункта старта нет.

## Invariants

Капитан и экипировка создаются до публикации мира. Один управляемый объект, капитан не дублируется, команды не требуют инженера.

## Dependencies

Нет.

## Approved ticket map

| ID | Результат | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0047-US-0001-TK-0001-hull](EP-0047-US-0001-TK-0001-hull/EP-0047-US-0001-TK-0001-hull.md) | Паспорт корпуса и двигателя | content-data | Нет | AC-01 |
| [EP-0047-US-0001-TK-0002-factory](EP-0047-US-0001-TK-0002-factory/EP-0047-US-0001-TK-0002-factory.md) | Сборка управляемого шаттла | engine | EP-0047-US-0001-TK-0001-hull | AC-02 |
| [EP-0047-US-0001-TK-0003-silhouette](EP-0047-US-0001-TK-0003-silhouette/EP-0047-US-0001-TK-0003-silhouette.md) | Силуэт шаттла на карте | client | EP-0047-US-0001-TK-0002-factory | AC-03 |
| [EP-0047-US-0001-TK-0004-marker-size](EP-0047-US-0001-TK-0004-marker-size/EP-0047-US-0001-TK-0004-marker-size.md) | Показать остекление на штатном маркере | client | EP-0047-US-0001-TK-0003-silhouette | AC-03 |
| [EP-0047-US-0001-TK-0005-speed-limit](EP-0047-US-0001-TK-0005-speed-limit/EP-0047-US-0001-TK-0005-speed-limit.md) | Ограничить скорость при загрузке | engine | EP-0047-US-0001-TK-0004-marker-size | AC-02 |

## Gaps and backlog

A-1. Профиль ship.rescue-shuttle, полный корпус 60, старт и предел 1000 м/с, поворот 12°/с, разгон 250 м/с². Настройка класса относится к балансу. Неподвижная цель строго впереди позволяет проверить Approach без разворота.

G-1. Детали рисунка сверх двух кресел и компактного силуэта не определяют игровые параметры. Внешний вид проверит владелец.

## Review log

2026-12-12T08:41:28Z · «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Карта тикетов принята автоматически в границах делегированного планирования. Человеческая приёмка и реализация не заявлены.

## Проверка истории

AC-01–03. Сверены паспорт, контрольный полёт к станции, отмена сближения ручным поворотом, отказ от повреждённой сборки и маски поворота с рамкой выбора. Соседние проверки Approach и масштабирования прошли. Нового старта нет. Движение и груз принадлежат движку, вид выбирается по подтверждённым ID.

Проверено на `72120e71883591633a4a08d7da39d03054376a28` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us1-Engine — 21/21, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us1-Engine --logger trx;LogFileName=us1-Engine.trx`.
- us1-Client — 19/19, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us1-Client --logger trx;LogFileName=us1-Client.trx`.

Исправление добавлено после d92a648d.

## Проверка истории

Повтор AC-01–03 после ревью. Обе тёмные панели, интервалы между ними, яркий двигатель и рамка проверены в пикселях при радиусе из реальной политики карты. Поворот проверен дополнительно при увеличенной отрисовке. Реальное окно не запускалось.

Проверено на `0e56b904595997f3b86ec0d192b3ecd03be4a198` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review1-Engine — 125/125, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests|FullyQualifiedName~Ep0029Us0005Tk0003Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1-Engine --logger trx;LogFileName=review1-Engine.trx`.
- review1-Client — 38/38, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests.|FullyQualifiedName~TacticalBattle.BattleKeyTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1-Client --logger trx;LogFileName=review1-Client.trx`.
- review1-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1-Contracts --logger trx;LogFileName=review1-Contracts.trx`.
- review1-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1-Motion --logger trx;LogFileName=review1-Motion.trx`.

Исправление добавлено после fa20e717.

## Проверка истории

После проверки границ профиля повторены все AC. Недопустимая скорость отбрасывается до публикации. Проверены и штатный маркер, и полёт с сохранением.

Проверено на `977037b9fe52d29c0acf12e205bebd26279a4691` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- review1b-Engine — 125/125, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests|FullyQualifiedName~Ep0029Us0005Tk0003Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1b-Engine --logger trx;LogFileName=review1b-Engine.trx`.
- review1b-Client — 38/38, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests.|FullyQualifiedName~TacticalBattle.BattleKeyTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1b-Client --logger trx;LogFileName=review1b-Client.trx`.
- review1b-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1b-Contracts --logger trx;LogFileName=review1b-Contracts.trx`.
- review1b-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\review1b-Motion --logger trx;LogFileName=review1b-Motion.trx`.
