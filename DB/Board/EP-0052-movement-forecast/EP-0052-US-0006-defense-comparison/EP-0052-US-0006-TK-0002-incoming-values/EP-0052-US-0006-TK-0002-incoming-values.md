---
epic: EP-0052-movement-forecast
story: EP-0052-US-0006-defense-comparison
ticket: EP-0052-US-0006-TK-0002-incoming-values
title: "Рассчитать условные шансы для каждой входящей угрозы"
stage: implemented
approval_kind: workflow
layer: engine
depends_on: [EP-0052-US-0006-TK-0001-decoy-alternatives, EP-0052-US-0005-TK-0004-load-modifiers]
files_touched: 2
serves: [AC-01, AC-02, AC-03, AC-04, AC-05, AC-07]
created: 2026-12-12T20:34:17Z
revision: 1
---

# Рассчитать условные шансы для каждой входящей угрозы

## Why

[История](../EP-0052-US-0006-defense-comparison.md) · Сравнение риска при выборе защиты. Рассчитать условные шансы для каждой входящей угрозы.

- AC-01 · Для одной и двух входящих угроз показаны итоговые риски по каждому варианту с учётом очереди, брони, направления и теплового поглощения. При отсутствии возможных атак нет ложного риска.
- AC-02 · Ловушка влияет на первый фактический выстрел. Если первый стрелок пропустил очередь, эффект переходит к следующему. Заряд при подтверждении расходуется и при отсутствии выстрелов.
- AC-03 · Уклонение влияет на все атаки, исключает собственный огонь и ловушку. При сознании 9 и 10 различается доступность, при нуле зарядов видна причина недоступности ловушки.
- AC-04 · Если первый выстрел поглощён или промахнулся, эффект ловушки уже израсходован. Если первый стрелок выбыл или его оружие заклинило до слота, пересчитать эффект для следующего, даже если в первоначальном списке для него нет готовой оценки.
- AC-05 · При исходных 60% до поглощения и поглощении 20% сравнить первый выстрел без защиты (48%), с ловушкой (32%) и при уклонении (32%). На втором выстреле при тех же условиях ловушка даёт уже 48%, уклонение сохраняет 32%. При отсутствии модуля не предлагать пуск.
- AC-07 · Сравнение не меняет приказ и не списывает ресурсы. Возможные вражеские атаки отмечены как условие расчёта.

## Decisions

Отдельных решений по тикету нет. Основание — [выбранный объём эпика](../../Documentation.md).

## Assumptions

Применять правила экземпляра боя. Сценарии проверки строить с фиксированным начальным состоянием и воспроизводимой последовательностью команд.

## Code context

| File | Current state | Allowed change |
|---|---|---|
| src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs | src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:15–39,59–145 — Снимки единиц, список целей, угроз и правил | Дополнить Incoming без изменения плана ИИ |
| tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0006Tk0002Tests.cs | Новый тестовый файл | EachPotentialFirst, NoChargesOrCarrier |

## Public API after the change

No API change. Заполняется ChanceAsFirstWithDecoy для каждого потенциального стрелка по дрону с доступной ловушкой.

## Implementation steps

1. Для каждой показанной угрозы использовать текущий кандидат, не читать фактический замороженный план. Проверить наличие заряда у цели и взять коэффициент её модуля.
2. Применить WithDecoy к условному шансу, затем поглощение один раз. Сохранить исходный порядок, ChanceIfEvading и старый ChanceIfDecoy только у первой строки.
3. Сверить Capture до и после повторного запроса. Расход защиты возможен только при исполнении.

## Out of scope

Автовыбор защиты, угадывание реального приказа ИИ и пересмотр стоимости уклонения. Другие слои и файлы не входят в этот тикет.

## Invariants

Пропуск сохраняет эффект. Промах и поглощение расходуют его. Заряд списывается при принятии пуска. src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs:107–133 публикует эффект ловушки для первой строки. В src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSalvo.cs:153–186 его снимает фактический выстрел.

Прогноз не расходует RNG. Повтор команды не дублирует последствия. DB/Documentation/01-Requirements/EngineRequirements.md:44–51,132–148.

## Tests

Проект DeepSpaceSaga.Engine.Tests. Именованные проверки запланированы.

- Ep0052Us0006Tk0002Tests.EachPotentialFirst — При исходных 60% и 20% поглощения проверить 48/32/32, для второго стрелка также получить вариант 32%.
- Ep0052Us0006Tk0002Tests.NoChargesOrCarrier — Проверить null без модуля и заряда, носитель, невидимость решений ИИ, неизменность RNG и ресурсов.

Из корня DSS в отдельной сессии PowerShell. Лимит 300000 мс на дерево каждого процесса с остановкой по таймауту. При ошибке завершить проверку и записать причину.

~~~powershell
$run = "D:/DeepSpaceSaga/artifacts/validation/ep-0052/6.2/$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $run -Force | Out-Null
$env:DSS_VALIDATION_ROOT = $run
$env:TEMP = $run
$env:TMP = $run
dotnet build tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj -c Release -m:1 -nr:false --artifacts-path "$run/build"
dotnet format whitespace src/DeepSpaceSaga.Engine/DeepSpaceSaga.Engine.csproj --no-restore --verify-no-changes --include src/DeepSpaceSaga.Engine/TacticalBattle/TacticalBattleSnapshotBuilder.cs
dotnet format whitespace tests/DeepSpaceSaga.Engine.Tests/DeepSpaceSaga.Engine.Tests.csproj --no-restore --verify-no-changes --include tests/DeepSpaceSaga.Engine.Tests/TacticalBattle/Ep0052Us0006Tk0002Tests.cs
$dll = "$run/build/bin/DeepSpaceSaga.Engine.Tests/release/DeepSpaceSaga.Engine.Tests.dll"
dotnet test $dll --filter 'FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0006Tk0002Tests.EachPotentialFirst|FullyQualifiedName=DeepSpaceSaga.Engine.Tests.TacticalBattle.Ep0052Us0006Tk0002Tests.NoChargesOrCarrier' --results-directory "$run" --logger "trx;LogFileName=case-0.trx"
~~~

## Definition of Done

- Выполнены все шаги в пределах 2 файлов таблицы. Выполнены проверки AC-01, AC-02, AC-03, AC-04, AC-05, AC-07 в части этого слоя.
- Проверить null без модуля и заряда, носитель, невидимость решений ИИ, неизменность RNG и ресурсов. Результат воспроизводится именованным тестом.
- Сборка, форматирование и целевые тесты прошли либо исходное падение зафиксировано отдельно. Контракт, инварианты и ограничения проверены по diff.
- Все допущения записаны. Нет скрытых изменений, незакрытых блокирующих вопросов или неподтверждённых заявлений о приёмке.

## Self-containment check

Зависимости — [EP-0052-US-0006-TK-0001-decoy-alternatives](../EP-0052-US-0006-TK-0001-decoy-alternatives/EP-0052-US-0006-TK-0001-decoy-alternatives.md), [EP-0052-US-0005-TK-0004-load-modifiers](../../EP-0052-US-0005-salvo-outcomes/EP-0052-US-0005-TK-0004-load-modifiers/EP-0052-US-0005-TK-0004-load-modifiers.md). Входы, разрешённые изменения, наблюдаемые границы и способ проверки перечислены выше. Новые имена обозначают планируемый контракт.

## Исполнение

Входящие варианты вычисляются для одного и того же кандидата без фиксации приказов или расхода зарядов. Release build, scoped format и diff проверены. На момент публикации тесты NOT RUN до проверки US-0006.

Проверка US-0006 завершена. [Результаты по проектам, исправления и TRX](../../Tickets.md). Виза открыта.
