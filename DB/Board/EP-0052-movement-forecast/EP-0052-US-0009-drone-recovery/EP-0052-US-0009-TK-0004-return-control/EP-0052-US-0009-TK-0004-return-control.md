---
epic: EP-0052-movement-forecast
story: EP-0052-US-0009-drone-recovery
ticket: EP-0052-US-0009-TK-0004-return-control
title: "Управлять возвратом в карточке и предупредить о поражении"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0009-TK-0003-return-orders, EP-0052-US-0008-TK-0004-track-replay]
files_touched: 11
serves: [AC-01, AC-02, AC-03, AC-04, AC-06]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Управлять возвратом в карточке и предупредить о поражении

## Why

[История](../EP-0052-US-0009-drone-recovery.md) · Возвращение повреждённого дрона на носитель. Управлять возвратом в карточке и предупредить о поражении.

- AC-01 · D7, D11. Команда доступна собственному активному дрону при потере хотя бы одной единицы корпуса или брони, заклинивании оружия либо повреждении двигателя. Одного расхода боеприпасов или ловушек недостаточно. Проверить отказ для целого, чужого, выбывшего дрона и отсутствующего либо уничтоженного родного носителя.
- AC-02 · В фазе движения видны носитель, граница приёма и прогноз по конечной позиции. Можно изменить или отменить решение до отправки движения. Вне зоны дрон остаётся в бою, прохождение сквозь зону не считается посадкой. Чужой или другой дружественный носитель его не принимает.
- AC-03 · После подтверждения возврата в фазе огня доступны отсутствие огня, уклонение либо ловушка с обычной ценой и ограничениями. Обычный огонь, прицел и сопровождение недоступны. Дрон остаётся допустимой целью до конца залпа. Если есть только угроза ему, открыть выбор защиты. Собственная геометрическая возможность стрельбы у возвращающегося дрона сама по себе не открывает фазу огня.
- AC-04 · В конце залпа, включая автоматический без выстрелов, активный дрон при живом родном носителе принимается при расстоянии между центрами ≤30 тактических единиц. Проверить 29,99, 30 и 30,01. Уничтожение или отключение дрона до посадки исключает приём. Если носитель погиб раньше, посадки нет.
- AC-06 · D12. До подтверждения предупредить о поражении при посадке последнего активного дрона, в том числе при одновременном возврате нескольких. Если в очереди уже зафиксирован исход, он окончателен. Иначе после приёма всех подходящих дронов единожды проверить состав крыла до следующего хода. При нуле своих активных дронов — поражение, принятые при живом носителе сохранены. Проверить также потерю другого последнего бойца в ходе залпа.

## Decisions

- 2026-12-12T20:18:40Z · D7 · По условиям возврата выше — «После залпа, до посадки доступны только защитные действия. Остальное как предложено.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»
- 2026-12-12T20:18:40Z · D12 · «Сохранить уже зафиксированный исход. Посадка приводит к поражению, только если бой ещё продолжается. Рекомендую.»

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleOrders.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleOrders.cs:43–67,93–120,154–168 — Черновики выбранного крыла и EditedOrders | Сохранение намерения и сериализация даже без изменения пути |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardMoveBlock.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardMoveBlock.cs:11–64 — Отрисовка управления движением | Кнопка, причина запрета, дистанция и предупреждение |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs:91–158 — Обработка команд карточки и перетаскивания | Выбор и отмена для своего дрона |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs:9–32 — Проверки запретов, конечная поза, доступность | Отключить прогноз собственного огня на пути назад |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0009Tk0004Tests.cs | Новый тестовый файл | ReturnDraft, LastWingWarning |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardColumn.cs | стр. 1 | Общая панель предупреждения, обработка отказа и снятие атаки во вкладке |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.cs | стр. 1 | Общая панель предупреждения, обработка отказа и снятие атаки во вкладке |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleForecastTab.cs | стр. 1 | Общая панель предупреждения, обработка отказа и снятие атаки во вкладке |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.cs | стр. 1 | Общая панель предупреждения, обработка отказа и снятие атаки во вкладке |
| src/DeepSpaceSaga.Client/Data/Locale/Russian.json | стр. 1 | Общая панель предупреждения, обработка отказа и снятие атаки во вкладке |
| src/DeepSpaceSaga.Client/Data/Locale/English.json | стр. 1 | Общая панель предупреждения, обработка отказа и снятие атаки во вкладке |

Расширение по §3. Общая панель предупреждения, обработка отказа и снятие атаки во вкладке.

## Public API after the change

No API change.

## Implementation steps

1. Явно выбирать и отменять возврат в Move. Для неповреждённого дрона и недоступного носителя показывать причину. Сохранить выбор при перетаскивании, включить изменённое намерение в EditedOrders даже при неизменной скорости.
2. Сравнить конец своего пути с точкой живого родного носителя. Вывести прогноз входа и предупредить перед подтверждением при возможном возврате последнего, включая группу одновременных посадок.
3. Снять собственные оценки атаки, прицела и сопровождения, сохранить предупреждения о входящих угрозах. Отмена восстанавливает обычный прогноз.

## Out of scope

Автопилот возврата, ремонт, повторный запуск, эвакуация противника или к другому носителю. Другие слои и файлы не входят в этот тикет.

## Invariants

Возврат разрешает защиту, посадка происходит после очереди только в продолжающемся бою. Успешный приём при живом носителе не является потерей. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattle.cs:47–98,135–138 проверяет победу и считает неактивных потерянными. src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs:17–72 переносит повреждения.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0009Tk0004Tests.ReturnDraft — Проверить изменение только флага, перенос при правках движения, отмену, сброс при отказе и блокировку по состоянию.
- Ep0052Us0009Tk0004Tests.LastWingWarning — Проверить одиночную и групповую посадку, пересечение зоны без посадки и видимость предупреждения до отправки.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/9.4/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleOrders.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardMoveBlock.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/MovementContacts.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0009Tk0004Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0009Tk0004Tests.ReturnDraft|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0009Tk0004Tests.LastWingWarning' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-06 в части этого слоя.
- Проверить одиночную и групповую посадку, пересечение зоны без посадки и видимость предупреждения до отправки. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0009-TK-0003-return-orders](../EP-0052-US-0009-TK-0003-return-orders/EP-0052-US-0009-TK-0003-return-orders.md), [EP-0052-US-0008-TK-0004-track-replay](../../EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0004-track-replay/EP-0052-US-0008-TK-0004-track-replay.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Подсказка использует конечную точку у родного носителя. При одновременной посадке всех предупреждение над подтверждением сохраняется даже без выделенного дрона. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0009.

Проверка US-0009 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
