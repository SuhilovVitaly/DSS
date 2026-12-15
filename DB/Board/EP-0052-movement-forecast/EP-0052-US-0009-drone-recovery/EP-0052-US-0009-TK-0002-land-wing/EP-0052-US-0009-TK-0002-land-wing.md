---
epic: EP-0052-movement-forecast
story: EP-0052-US-0009-drone-recovery
ticket: EP-0052-US-0009-TK-0002-land-wing
title: "Зафиксировать посадку, потери и приоритет исхода"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0052-US-0009-TK-0001-return-contract, EP-0052-US-0008-TK-0002-track-lifecycle]
files_touched: 6
serves: [AC-01, AC-04, AC-05, AC-06, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Зафиксировать посадку, потери и приоритет исхода

## Why

[История](../EP-0052-US-0009-drone-recovery.md) · Возвращение повреждённого дрона на носитель. Зафиксировать посадку, потери и приоритет исхода.

- AC-01 · D7, D11. Команда доступна собственному активному дрону при потере хотя бы одной единицы корпуса или брони, заклинивании оружия либо повреждении двигателя. Одного расхода боеприпасов или ловушек недостаточно. Проверить отказ для целого, чужого, выбывшего дрона и отсутствующего либо уничтоженного родного носителя.
- AC-04 · В конце залпа, включая автоматический без выстрелов, активный дрон при живом родном носителе принимается при расстоянии между центрами ≤30 тактических единиц. Проверить 29,99, 30 и 30,01. Уничтожение или отключение дрона до посадки исключает приём. Если носитель погиб раньше, посадки нет.
- AC-05 · Принятый дрон отсутствует среди активных, целей, угроз, стрелков и доступных для повторного запуска. При живом носителе он не потерян и не отключён. При последующей гибели родного носителя погибают и принятый дрон, и пилот, каждый учитывается один раз.
- AC-06 · D12. До подтверждения предупредить о поражении при посадке последнего активного дрона, в том числе при одновременном возврате нескольких. Если в очереди уже зафиксирован исход, он окончателен. Иначе после приёма всех подходящих дронов единожды проверить состав крыла до следующего хода. При нуле своих активных дронов — поражение, принятые при живом носителе сохранены. Проверить также потерю другого последнего бойца в ходе залпа.
- AC-07 · Сверить результат, постоянное крыло и загрузку после завершения собственного вылета. Сохранены ID, пилот, оборудование, остатки торпед и ловушек, корпус, броня, заклинивание и повреждения каждого двигателя. Повтор команды и открытие результата не дают ремонта, вторых потерь, опыта или наград. Поражение в обязательном бою следует сюжетному исходу.

## Decisions

- 2026-12-12T20:18:40Z · D7 · По условиям возврата выше — «После залпа, до посадки доступны только защитные действия. Остальное как предложено.»
- 2026-12-12T20:18:40Z · D11 · «Только игроку дать прицел, сопровождение и возврат. Тактику ИИ сохранить, новое правило кормы действует для обеих сторон. Рекомендую для первого выпуска.»
- 2026-12-12T20:18:40Z · D12 · «Сохранить уже зафиксированный исход. Посадка приводит к поражению, только если бой ещё продолжается. Рекомендую.»

## Assumptions

Применять правила экземпляра боя. Сценарии проверки строить с фиксированным начальным состоянием и воспроизводимой последовательностью команд.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleState.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleState.cs:9–10,37–80,113–122 — Поля и активность дрона, привязка к носителю | Признак возврата и статус Recovered |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattle.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattle.cs:30–98,135–139 — Фазы, проверка победы и итоговые потери | Единственный приём группы, победа и гибель носителя |
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:15–39,59–145 — Снимки единиц, список целей, угроз и правил | Проекция принятых и корректный счётчик потерь |
| src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs | src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs:17–72 — Перенос повреждений и пилотов в постоянное крыло | Сохранение состояния вылета и персональных потерь |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0009Tk0002Tests.cs | Новый тестовый файл | LandingBoundary, PersistentWing |
| tests/DeepSpaceSaga.Engine.Tests/Carrier/Ep0029Us0007Tk0002Tests.cs | стр. 1 | Переиспользовать штатную сборку крыла и загрузку сохранения для проверки расчёта вылета |

Расширение по §3. Переиспользовать штатную сборку крыла и загрузку сохранения для проверки расчёта вылета.

## Public API after the change

No API change. Внутренний переход в конце Firing до следующего планирования. Наружу передаются Returning и Recovered.

## Implementation steps

1. После обычного или пустого залпа при отсутствии результата собрать всех активных возвращающихся в пределах RecoveryRadius по конечным координатам живого родного носителя. Сравнить OriginCarrierId строго, без подмены ближайшим. Одновременно вывести группу из полёта и проверить поражение до следующего хода.
2. При уже зафиксированном исходе не вызывать повторное разрешение. При последующей гибели родного носителя перевести ранее принятых в реальные потери до обработки отключения уцелевших. Не затрагивать чужое крыло или логику самоуничтожения врага. В момент гибели родного носителя уже принятый дрон имеет нулевой корпус и статус уничтоженного, поэтому не получает опыта выжившего.
3. Исправить оба счётчика потерь. Сохранить принятому все фактические ресурсы и пилота без ремонта. Для погибших не дублировать потерю и опыт. Повторно проверить CommitSortieOutcome и стабильный результат после загрузки.

## Out of scope

Автопилот возврата, ремонт, повторный запуск, эвакуация противника или к другому носителю. Другие слои и файлы не входят в этот тикет.

## Invariants

Возврат разрешает защиту, посадка происходит после очереди только в продолжающемся бою. Успешный приём при живом носителе не является потерей. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattle.cs:47–98,135–138 проверяет победу и считает неактивных потерянными. src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs:17–72 переносит повреждения.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Engine.Tests. Именованные проверки запланированы.

- Ep0052Us0009Tk0002Tests.LandingBoundary — Применить к двум носителям, проверить 29,99/30/30,01, пролёт через зону, уничтожение до посадки, посадку группы и D12.
- Ep0052Us0009Tk0002Tests.PersistentWing — Сравнить снимок, потери, экипаж, опыт и ресурсы после вылета, повторной команды и загрузки при живом и погибшем носителе.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/9.2/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleState.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattle.cs src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs src/DeepSpaceSaga.Engine/SimulationEngine.SortieSettlement.cs
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0009Tk0002Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0009Tk0002Tests.LandingBoundary|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0009Tk0002Tests.PersistentWing' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 5 файлов таблицы. Выполнены проверки AC-01, AC-04, AC-05, AC-06, AC-07 в части этого слоя.
- Сравнить снимок, потери, экипаж, опыт и ресурсы после вылета, повторной команды и загрузки при живом и погибшем носителе. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0009-TK-0001-return-contract](../EP-0052-US-0009-TK-0001-return-contract/EP-0052-US-0009-TK-0001-return-contract.md), [EP-0052-US-0008-TK-0002-track-lifecycle](../../EP-0052-US-0008-target-tracking/EP-0052-US-0008-TK-0002-track-lifecycle/EP-0052-US-0008-TK-0002-track-lifecycle.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Приём группы после бесспорного завершения очереди, только без зафиксированного исхода. Отдельный признак потери для обоих счётчиков. Смерть на борту до расчёта опыта. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0009.

Проверка US-0009 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
