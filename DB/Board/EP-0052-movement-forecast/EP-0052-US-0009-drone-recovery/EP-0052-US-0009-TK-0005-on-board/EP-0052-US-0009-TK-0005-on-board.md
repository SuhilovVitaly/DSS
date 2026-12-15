---
epic: EP-0052-movement-forecast
story: EP-0052-US-0009-drone-recovery
ticket: EP-0052-US-0009-TK-0005-on-board
title: "Различить возвращающихся, принятых и потерянных на экране"
stage: implemented
approval_kind: workflow
layer: client
depends_on: [EP-0052-US-0009-TK-0004-return-control]
files_touched: 18
serves: [AC-02, AC-03, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Различить возвращающихся, принятых и потерянных на экране

## Why

[История](../EP-0052-US-0009-drone-recovery.md) · Возвращение повреждённого дрона на носитель. Различить возвращающихся, принятых и потерянных на экране.

- AC-02 · В фазе движения видны носитель, граница приёма и прогноз по конечной позиции. Можно изменить или отменить решение до отправки движения. Вне зоны дрон остаётся в бою, прохождение сквозь зону не считается посадкой. Чужой или другой дружественный носитель его не принимает.
- AC-03 · После подтверждения возврата в фазе огня доступны отсутствие огня, уклонение либо ловушка с обычной ценой и ограничениями. Обычный огонь, прицел и сопровождение недоступны. Дрон остаётся допустимой целью до конца залпа. Если есть только угроза ему, открыть выбор защиты. Собственная геометрическая возможность стрельбы у возвращающегося дрона сама по себе не открывает фазу огня.
- AC-04 · В конце залпа, включая автоматический без выстрелов, активный дрон при живом родном носителе принимается при расстоянии между центрами ≤30 тактических единиц. Проверить 29,99, 30 и 30,01. Уничтожение или отключение дрона до посадки исключает приём. Если носитель погиб раньше, посадки нет.
- AC-05 · Принятый дрон отсутствует среди активных, целей, угроз, стрелков и доступных для повторного запуска. При живом носителе он не потерян и не отключён. При последующей гибели родного носителя погибают и принятый дрон, и пилот, каждый учитывается один раз.
- AC-06 · D12. До подтверждения предупредить о поражении при посадке последнего активного дрона, в том числе при одновременном возврате нескольких. Если в очереди уже зафиксирован исход, он окончателен. Иначе после приёма всех подходящих дронов единожды проверить состав крыла до следующего хода. При нуле своих активных дронов — поражение, принятые при живом носителе сохранены. Проверить также потерю другого последнего бойца в ходе залпа.
- AC-07 · Сверить результат, постоянное крыло и загрузку после завершения собственного вылета. Сохранены ID, пилот, оборудование, остатки торпед и ловушек, корпус, броня, заклинивание и повреждения каждого двигателя. Повтор команды и открытие результата не дают ремонта, вторых потерь, опыта или наград. Поражение в обязательном бою следует сюжетному исходу.

## Decisions

- 2026-12-12T20:18:40Z · D7 · По условиям возврата выше — «После залпа, до посадки доступны только защитные действия. Остальное как предложено.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»
- 2026-12-12T20:18:40Z · D12 · «Сохранить уже зафиксированный исход. Посадка приводит к поражению, только если бой ещё продолжается. Рекомендую.»

## Assumptions

Проверять штатную проекцию экрана на подтверждённой ревизии. Для локальных проверок использовать headless-фикстуру без запуска окна.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Templates.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Templates.cs:13–70 — Слой траектории и области выбранного дрона | Зона посадки у родного носителя |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardModel.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardModel.cs:34–57,98 — Статус и выборка собственных пилотов | Статусы пилота и скрытие недоступных приказов |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.cs:40–64 — Видимые объекты и их доступность | Не рисовать принятых как летящие цели |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs | src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs:99–125 — Сводка результата и итоговых потерь | Отдельный итог принятых и потерь |
| tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0009Tk0005Tests.cs | Новый тестовый файл | RecoveryScene, RecoveredResults |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Fire.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.FireTemplates.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Hover.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BuildCardModel.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleCamera.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleMinimap.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleScreen.Overlay.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardFireBlock.Slim.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PhasePanel.Fire.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFireOrders.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |
| src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/TacticalBattleFirePanel.cs | стр. 1 | Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения |

Расширение по §3. Убрать принятого из карты, миникарты и наведения. Уточнить сводку огня с учётом защиты и сопровождения.

## Public API after the change

No API change.

## Implementation steps

1. Отобразить зону из RecoveryRadius вокруг правильного носителя. В Fire у возвращающегося оставить только штатные защитные решения по принятой проекции. Не разрешать повторный запуск.
2. Убирать принятых с поля после подтверждения посадки. Сохранить в итогах ID и отметку о возвращении, не засчитывать отключение или гибель. При последующей гибели носителя показать фактическую потерю.
3. Сверить штатную очередь анимации и стабильный результат после повторного открытия в обеих локалях.

## Out of scope

Автопилот возврата, ремонт, повторный запуск, эвакуация противника или к другому носителю. Другие слои и файлы не входят в этот тикет.

## Invariants

Возврат разрешает защиту, посадка происходит после очереди только в продолжающемся бою. Успешный приём при живом носителе не является потерей. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattle.cs:47–98,135–138 проверяет победу и считает неактивных потерянными. src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs:17–72 переносит повреждения.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Client.Tests. Именованные проверки запланированы.

- Ep0052Us0009Tk0005Tests.RecoveryScene — Проверить радиус, номер носителя, уязвимость до конца очереди, доступные защитные действия и отключение до посадки.
- Ep0052Us0009Tk0005Tests.RecoveredResults — Сравнить победу в ходе залпа, потерю последнего, выживших на борту и последующую гибель, включая повторное открытие итогов.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/9.5/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Client/DeepSpaceSaga.Client.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.Templates.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/PilotCardModel.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleMapRenderer.cs src/DeepSpaceSaga.Client/UI/Screens/TacticalBattle/BattleResultsScreen.cs
dotnet format whitespace tests/DeepSpaceSaga.Client.Tests/DeepSpaceSaga.Client.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Client.Tests/TacticalBattle/Ep0052Us0009Tk0005Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Client.Tests/release/DeepSpaceSaga.Client.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0009Tk0005Tests.RecoveryScene|FullyQualifiedName=DeepSpaceSaga.Client.Tests.TacticalBattle.Ep0052Us0009Tk0005Tests.RecoveredResults' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-02, AC-03, AC-04, AC-05, AC-06, AC-07 в части этого слоя.
- Сравнить победу в ходе залпа, потерю последнего, выживших на борту и последующую гибель, включая повторное открытие итогов. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0009-TK-0004-return-control](../EP-0052-US-0009-TK-0004-return-control/EP-0052-US-0009-TK-0004-return-control.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Зона посадки только для своего носителя. Принятые остаются в итоговой карточке и сводке. Защитная строка сохраняет ловушку и уклонение. Сводка огня исключает сопровождение. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0009.

Проверка US-0009 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
