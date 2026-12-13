---
epic: EP-0047-rescue-shuttle
story: EP-0047-US-0005-shuttle-controls
title: "Управление без команд носителя и проверка полного полёта"
stage: implemented
approval_kind: delegated-planning
dependencies: [EP-0047-US-0004-flight-fuel]
created: 2026-12-12T08:41:28Z
source_request: "Достаточно внешнего вида на карте и характеристик в интерфейсе корабля."
current_review: complete
revision: 1
---

# Управление без команд носителя и проверка полного полёта

## Входное техническое задание

«Достаточно внешнего вида на карте и характеристик в интерфейсе корабля.» Из [условий пролога](../Documentation.md). Время записи решения в этой редакции UTC 2026-12-12T08:41:28Z.

## User story

На карте и в окне корабля капитану доступны штатные действия шаттла. Запустить вылет с этого корабля нельзя. После сохранения на маршруте капитан продолжает тот же полёт с оставшимися запасами.

## Grounding

`src/DeepSpaceSaga.Engine/SimulationEngine.TacticalBattle.cs:83`, `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.MapView.cs:18`, `src/DeepSpaceSaga.Client/UI/Screens/GameSession/GameSessionScreen.cs:650`, `src/DeepSpaceSaga.Client/UI/Screens/Ship/ShipScreen.cs:63`. Обоснование и ограничения каждого изменения приведены в таблицах Code context.

## Acceptance criteria

- **AC-01.** Прямая команда на собственный вылет шаттла отвергается без создания боя. На носителе эта же проверка сохраняет обычные условия.
- **AC-02.** После пересадки нет кнопки и подсказки боевого вылета, F8 не открывает бой, экран корабля не предлагает управление крылом, оператором или найм. Для обычного носителя действия остаются.
- **AC-03.** В контрольном мире за 1 000 000 мс движения на 100× капитан преодолевает 1000 км. При старте календаря с нуля после полёта в баке 25 кг, в укладке 6 пайков, оба трюма пусты, второе кресло свободно. Продолжение из файла даёт тот же результат.

## Completion evidence

С валидными идентификаторами шаттла и ревизией ожидать CarrierNotReady, отсутствие боя и неизменный мир. Повторить на носителе с крылом и проверить прежний запуск. В headless-проверке подменить подтверждённый снимок носителя на шаттл и обратно. Сравнить действия мыши и клавиатуры, число отправленных боевых запросов на шаттле ноль. Через настоящую локальную сессию и файлы слотов сравнить непрерывный полёт и паузу с перезагрузкой через 502 500 физических мс. Остаток на границе 74,75 кг. Использовать управляемое время и точку на 1200 км строго впереди, контроль на расстоянии 200 км. При касании порога нет стыковки и платы. Отрезки продвигать детерминированно в Engine, в точках проверки передавать поставленный на паузу Engine в LocalGameSessionConnection, сверять реальные файлы и снимки, не измерять время через Sleep.

## Non-goals

Реальная география и замер от аварии принадлежат EP-0048 и EP-0049. Без стыковки и выдачи заказа.

## Invariants

Смена корпуса не выдаёт крыло, снаряжение, деньги или людей. Старый носитель в собственном сценарии сохраняет свои возможности.

## Dependencies

[EP-0047-US-0004-flight-fuel](../EP-0047-US-0004-flight-fuel/EP-0047-US-0004-flight-fuel.md) — Расход топлива в свободном полёте и потеря тяги.

## Approved ticket map

| ID | Результат | Layer | Dependencies | Served criteria |
|---|---|---|---|---|
| [EP-0047-US-0005-TK-0001-guard](EP-0047-US-0005-TK-0001-guard/EP-0047-US-0005-TK-0001-guard.md) | Отказ в запуске вылета шаттла | engine | EP-0047-US-0004-TK-0004-fuel-ui | AC-01 |
| [EP-0047-US-0005-TK-0002-commands](EP-0047-US-0005-TK-0002-commands/EP-0047-US-0005-TK-0002-commands.md) | Скрытие команд старого корабля | client | EP-0047-US-0005-TK-0001-guard | AC-02 |
| [EP-0047-US-0005-TK-0003-shuttle-check](EP-0047-US-0005-TK-0003-shuttle-check/EP-0047-US-0005-TK-0003-shuttle-check.md) | Контрольный перелёт через локальную сессию | local-client | EP-0047-US-0005-TK-0002-commands | AC-03 |

## Gaps and backlog

A-5. Контрольный полёт начинается на паузе с 125 кг топлива, 12 пайками и капитаном. Цель на севере в 1200 км, курс 0°, скорость 1 км/с, первый вход в радиус 200 км. Для проверки самого корабля не нужна сборка сценария «Аврора».

G-5. Проверка окна и ввода владельцем отделена от автоматических проверок.

## Review log

2026-12-12T08:41:28Z · «сделай все что считаешь правильным по результатам своего анализа - я хочу чтобы эпики были готовы к работе». Карта тикетов принята автоматически в границах делегированного планирования. Человеческая приёмка и реализация не заявлены.

## Проверка истории

AC-01–03. Сверены окончательный diff и границы подключения. Кнопка и F8 не открывают вылет, прямой запрос отклонён. Соседние вылеты и клавиши проверены в памяти. Через остановленную локальную сессию и файл обе траектории до первого входа в радиус 200 км дали 25 кг, 6 пайков и 1000 кг свободно. В середине 74,75 кг, автоплаты нет.

Проверено на `b184fc46d96aec96d79f5ffa9e01a33229aa108d` в Debug. Игра NOT RUN, оператор. Команды и TRX сохранены в каталогах прогонов.

- us5-Engine — 125/125, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Engine.Tests/debug/DeepSpaceSaga.Engine.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~Engine.Tests.ApproachCommandTests.|FullyQualifiedName~DemoEp0034Us0001|FullyQualifiedName~VoyageFuelAccountingTests|FullyQualifiedName~SpeedHoldEngineTests|FullyQualifiedName~QuotedTradeExecutionTests|FullyQualifiedName~Ep0029Us0005Tk0003Tests --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us5-Engine --logger trx;LogFileName=us5-Engine.trx`.
- us5-Client — 38/38, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Client.Tests/debug/DeepSpaceSaga.Client.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~LocalMapScalePolicyTests|FullyQualifiedName~Client.Tests.ShipScreenTests.|FullyQualifiedName~TacticalBattle.BattleKeyTests. --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us5-Client --logger trx;LogFileName=us5-Client.trx`.
- us5-Contracts — 1/1, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Contracts.Tests/debug/DeepSpaceSaga.Contracts.Tests.dll --filter FullyQualifiedName~Ep0047 --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us5-Contracts --logger trx;LogFileName=us5-Contracts.trx`.
- us5-Motion — 11/11, ошибок и пропусков 0. `dotnet test D:/DeepSpaceSaga/artifacts/validation/ep-0047/20261212-01a2697f/clean8/bin/DeepSpaceSaga.Motion.Tests/debug/DeepSpaceSaga.Motion.Tests.dll --filter FullyQualifiedName~Ep0047|FullyQualifiedName~HoldMotion --results-directory D:\DeepSpaceSaga\artifacts\validation\ep-0047\20261212-01a2697f\us5-Motion --logger trx;LogFileName=us5-Motion.trx`.
